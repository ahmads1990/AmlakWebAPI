using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Application.DTOs.Dashboard;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;
    private readonly ICurrencyService _currencyService;
    private readonly ILogger<DashboardService> _logger;

    public DashboardService(
        AppDbContext context,
        ICurrencyService currencyService,
        ILogger<DashboardService> logger)
    {
        _context = context;
        _currencyService = currencyService;
        _logger = logger;
    }

    public async Task<ExecutiveDashboardOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default)
    {
        var properties = await _context.Properties
            .AsNoTracking()
            .Include(p => p.Units)
            .ToListAsync(cancellationToken);

        var totalProperties = properties.Count;
        var totalUnits = properties.Sum(p => p.Units.Count);
        var totalOccupiedUnits = properties.Sum(p => p.Units.Count(u => u.Status == UnitStatus.Occupied));

        var actionRadar = await GetActionRadarAsync(cancellationToken);
        var cashFlow = await GetCashFlowAsync(null, null, cancellationToken);
        var vacancyLoss = await GetVacancyLossAsync(cancellationToken);
        var scorecards = (await GetPropertyScorecardsAsync(cancellationToken)).ToList();

        return new ExecutiveDashboardOverviewDto
        {
            CalculatedAt = DateTime.UtcNow,
            BaseCurrency = "USD",
            TotalProperties = totalProperties,
            TotalUnits = totalUnits,
            TotalOccupiedUnits = totalOccupiedUnits,
            ActionRadar = actionRadar,
            CashFlow = cashFlow,
            VacancyLoss = vacancyLoss,
            Scorecards = scorecards
        };
    }

    public async Task<ActionRadarDto> GetActionRadarAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        // 1. Overdue Payments
        var overduePaymentsRaw = await _context.RentPayments
            .AsNoTracking()
            .Include(p => p.Lease)
                .ThenInclude(l => l.Unit)
                    .ThenInclude(u => u.Property)
            .Include(p => p.Lease)
                .ThenInclude(l => l.Tenant)
            .Where(p => p.Status == RentPaymentStatus.Overdue ||
                        (p.Status == RentPaymentStatus.Pending && p.DueDate < now.Date) ||
                        (p.Status == RentPaymentStatus.PartiallyPaid && p.DueDate < now.Date && p.Balance > 0))
            .OrderBy(p => p.DueDate)
            .ToListAsync(cancellationToken);

        var overdueItems = new List<OverduePaymentRadarItemDto>();
        decimal totalOverdueUSD = 0m;

        foreach (var p in overduePaymentsRaw)
        {
            var currency = p.Lease.Unit.Property.NativeCurrency;
            var balanceUSD = await _currencyService.NormalizeToUSDAsync(p.Balance, currency, cancellationToken);
            totalOverdueUSD += balanceUSD;

            overdueItems.Add(new OverduePaymentRadarItemDto
            {
                PaymentId = p.Id,
                LeaseId = p.LeaseId,
                PropertyName = p.Lease.Unit.Property.Name,
                UnitNumber = p.Lease.Unit.UnitNumber,
                TenantName = $"{p.Lease.Tenant.FirstName} {p.Lease.Tenant.LastName}".Trim(),
                DueDate = p.DueDate,
                DaysOverdue = Math.Max(0, (now.Date - p.DueDate.Date).Days),
                BalanceNative = p.Balance,
                NativeCurrency = currency,
                BalanceUSD = balanceUSD
            });
        }

        // 2. Expiring Leases (30 and 60 days horizon)
        var horizon60 = now.Date.AddDays(60);
        var expiringLeasesRaw = await _context.Leases
            .AsNoTracking()
            .Include(l => l.Unit)
                .ThenInclude(u => u.Property)
            .Include(l => l.Tenant)
            .Where(l => l.Status == LeaseStatus.Active && l.EndDate >= now.Date && l.EndDate <= horizon60)
            .OrderBy(l => l.EndDate)
            .ToListAsync(cancellationToken);

        var expiringItems = expiringLeasesRaw.Select(l => new ExpiringLeaseRadarItemDto
        {
            LeaseId = l.Id,
            PropertyName = l.Unit.Property.Name,
            UnitNumber = l.Unit.UnitNumber,
            TenantName = $"{l.Tenant.FirstName} {l.Tenant.LastName}".Trim(),
            EndDate = l.EndDate,
            DaysRemaining = Math.Max(0, (l.EndDate.Date - now.Date).Days),
            MonthlyRentNative = l.MonthlyRent,
            NativeCurrency = l.Unit.Property.NativeCurrency
        }).ToList();

        var expiring30Count = expiringItems.Count(i => i.DaysRemaining <= 30);
        var expiring60Count = expiringItems.Count;

        // 3. Urgent & Unassigned Maintenance Tickets
        var urgentTicketsRaw = await _context.MaintenanceTickets
            .AsNoTracking()
            .Include(t => t.Property)
            .Include(t => t.Unit)
            .Include(t => t.AssignedVendor)
            .Where(t => t.Status != MaintenanceStatus.Resolved &&
                        t.Status != MaintenanceStatus.Closed &&
                        t.Status != MaintenanceStatus.Cancelled)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedDate)
            .ToListAsync(cancellationToken);

        var urgentItems = urgentTicketsRaw.Select(t => new UrgentTicketRadarItemDto
        {
            TicketId = t.Id,
            PropertyName = t.Property.Name,
            UnitNumber = t.Unit != null ? t.Unit.UnitNumber : null,
            Title = t.Title,
            Category = t.Category.ToString(),
            Priority = t.Priority.ToString(),
            Status = t.Status.ToString(),
            AssignedVendorName = t.AssignedVendor != null ? t.AssignedVendor.CompanyName : null,
            CreatedDate = t.CreatedDate
        }).ToList();

        var emergencyCount = urgentItems.Count(i => i.Priority == MaintenancePriority.Emergency.ToString());
        var unassignedCount = urgentItems.Count(i => i.IsUnassigned);

        // 4. Turnover & Vacant Units
        var turnoverCount = await _context.Units
            .CountAsync(u => u.Status == UnitStatus.Turnover, cancellationToken);

        var vacantCount = await _context.Units
            .CountAsync(u => u.Status == UnitStatus.Available, cancellationToken);

        return new ActionRadarDto
        {
            OverduePaymentsCount = overdueItems.Count,
            OverduePaymentsTotalUSD = Math.Round(totalOverdueUSD, 2),
            OverduePayments = overdueItems,
            ExpiringLeases30DaysCount = expiring30Count,
            ExpiringLeases60DaysCount = expiring60Count,
            ExpiringLeases = expiringItems,
            EmergencyTicketsCount = emergencyCount,
            UnassignedTicketsCount = unassignedCount,
            UrgentTickets = urgentItems,
            TurnoverUnitsCount = turnoverCount,
            VacantUnitsCount = vacantCount
        };
    }

    public async Task<PortfolioCashFlowDto> GetCashFlowAsync(
        int? year = null,
        int? month = null,
        CancellationToken cancellationToken = default)
    {
        // 1. Fetch Rent Payments
        var paymentsQuery = _context.RentPayments
            .AsNoTracking()
            .Include(p => p.Lease)
                .ThenInclude(l => l.Unit)
                    .ThenInclude(u => u.Property)
            .AsQueryable();

        if (year.HasValue)
        {
            paymentsQuery = paymentsQuery.Where(p => p.DueDate.Year == year.Value);
        }
        if (month.HasValue)
        {
            paymentsQuery = paymentsQuery.Where(p => p.DueDate.Month == month.Value);
        }

        var payments = await paymentsQuery.ToListAsync(cancellationToken);

        decimal totalExpectedUSD = 0m;
        decimal totalCollectedUSD = 0m;

        foreach (var p in payments)
        {
            var currency = p.Lease.Unit.Property.NativeCurrency;
            totalExpectedUSD += await _currencyService.NormalizeToUSDAsync(p.ExpectedAmount, currency, cancellationToken);
            totalCollectedUSD += await _currencyService.NormalizeToUSDAsync(p.PaidAmount, currency, cancellationToken);
        }

        // 2. Fetch Operating Expenses
        var expensesQuery = _context.Expenses
            .AsNoTracking()
            .Include(e => e.Property)
            .AsQueryable();

        if (year.HasValue)
        {
            expensesQuery = expensesQuery.Where(e => e.ExpenseDate.Year == year.Value);
        }
        if (month.HasValue)
        {
            expensesQuery = expensesQuery.Where(e => e.ExpenseDate.Month == month.Value);
        }

        var expenses = await expensesQuery.ToListAsync(cancellationToken);

        decimal totalExpensesUSD = 0m;
        foreach (var e in expenses)
        {
            var currency = e.Property.NativeCurrency;
            totalExpensesUSD += await _currencyService.NormalizeToUSDAsync(e.Amount, currency, cancellationToken);
        }

        // 3. Monthly Trends (group by YYYY-MM)
        var allPayments = await _context.RentPayments
            .AsNoTracking()
            .Include(p => p.Lease)
                .ThenInclude(l => l.Unit)
                    .ThenInclude(u => u.Property)
            .ToListAsync(cancellationToken);

        var allExpenses = await _context.Expenses
            .AsNoTracking()
            .Include(e => e.Property)
            .ToListAsync(cancellationToken);

        var paymentMonths = allPayments.Select(p => p.DueDate.ToString("yyyy-MM"));
        var expenseMonths = allExpenses.Select(e => e.ExpenseDate.ToString("yyyy-MM"));
        var uniqueMonths = paymentMonths.Concat(expenseMonths).Distinct().OrderBy(m => m).TakeLast(12).ToList();

        var monthlyTrends = new List<MonthlyCashFlowTrendDto>();

        foreach (var m in uniqueMonths)
        {
            var moPayments = allPayments.Where(p => p.DueDate.ToString("yyyy-MM") == m);
            var moExpenses = allExpenses.Where(e => e.ExpenseDate.ToString("yyyy-MM") == m);

            decimal moExpUSD = 0m;
            decimal moCollUSD = 0m;
            decimal moExpsUSD = 0m;

            foreach (var p in moPayments)
            {
                var cur = p.Lease.Unit.Property.NativeCurrency;
                moExpUSD += await _currencyService.NormalizeToUSDAsync(p.ExpectedAmount, cur, cancellationToken);
                moCollUSD += await _currencyService.NormalizeToUSDAsync(p.PaidAmount, cur, cancellationToken);
            }

            foreach (var e in moExpenses)
            {
                var cur = e.Property.NativeCurrency;
                moExpsUSD += await _currencyService.NormalizeToUSDAsync(e.Amount, cur, cancellationToken);
            }

            monthlyTrends.Add(new MonthlyCashFlowTrendDto
            {
                Month = m,
                ExpectedRentUSD = Math.Round(moExpUSD, 2),
                CollectedRentUSD = Math.Round(moCollUSD, 2),
                OperatingExpensesUSD = Math.Round(moExpsUSD, 2)
            });
        }

        var periodLabel = (year.HasValue, month.HasValue) switch
        {
            (true, true) => $"{year:D4}-{month:D2}",
            (true, false) => $"{year:D4} Annual",
            _ => "All-Time"
        };

        return new PortfolioCashFlowDto
        {
            Period = periodLabel,
            BaseCurrency = "USD",
            TotalExpectedRentUSD = Math.Round(totalExpectedUSD, 2),
            TotalCollectedRentUSD = Math.Round(totalCollectedUSD, 2),
            TotalOperatingExpensesUSD = Math.Round(totalExpensesUSD, 2),
            MonthlyTrends = monthlyTrends
        };
    }

    public async Task<VacancyLossDto> GetVacancyLossAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var vacantUnits = await _context.Units
            .AsNoTracking()
            .Include(u => u.Property)
            .Where(u => u.Status == UnitStatus.Available || u.Status == UnitStatus.Turnover)
            .ToListAsync(cancellationToken);

        var lossItems = new List<VacantUnitLossItemDto>();
        decimal totalLossUSD = 0m;
        int cumulativeDays = 0;

        foreach (var u in vacantUnits)
        {
            var currency = u.Property.NativeCurrency;
            var daysVacant = u.VacantSince.HasValue
                ? Math.Max(1, (now.Date - u.VacantSince.Value.Date).Days)
                : 14; // Default assumption if not recorded

            cumulativeDays += daysVacant;

            var dailyAskingRentNative = u.AskingRent / 30m;
            var dailyLossUSD = await _currencyService.NormalizeToUSDAsync(dailyAskingRentNative, currency, cancellationToken);
            var estimatedLossUSD = Math.Round(dailyLossUSD * daysVacant, 2);
            totalLossUSD += estimatedLossUSD;

            lossItems.Add(new VacantUnitLossItemDto
            {
                PropertyId = u.PropertyId,
                PropertyName = u.Property.Name,
                PropertyCode = u.Property.Code,
                UnitId = u.Id,
                UnitNumber = u.UnitNumber,
                UnitType = u.Type.ToString(),
                AskingRentNative = u.AskingRent,
                NativeCurrency = currency,
                VacantSince = u.VacantSince,
                DaysVacant = daysVacant,
                DailyLossUSD = dailyLossUSD,
                EstimatedLossUSD = estimatedLossUSD
            });
        }

        return new VacancyLossDto
        {
            TotalVacantUnits = vacantUnits.Count,
            CumulativeDaysVacant = cumulativeDays,
            TotalEstimatedLossUSD = Math.Round(totalLossUSD, 2),
            VacantUnits = lossItems
        };
    }

    public async Task<IEnumerable<PropertyHealthScorecardDto>> GetPropertyScorecardsAsync(CancellationToken cancellationToken = default)
    {
        var properties = await _context.Properties
            .AsNoTracking()
            .Include(p => p.Units)
            .ToListAsync(cancellationToken);

        var scorecards = new List<PropertyHealthScorecardDto>();

        foreach (var prop in properties)
        {
            var currency = prop.NativeCurrency;
            var totalUnits = prop.Units.Count;
            var occupiedUnits = prop.Units.Count(u => u.Status == UnitStatus.Occupied);
            var occupancyRate = totalUnits > 0
                ? Math.Round(((decimal)occupiedUnits / totalUnits) * 100, 2)
                : 0m;

            // Rent Payments for this property
            var payments = await _context.RentPayments
                .AsNoTracking()
                .Include(p => p.Lease)
                    .ThenInclude(l => l.Unit)
                .Where(p => p.Lease.Unit.PropertyId == prop.Id)
                .ToListAsync(cancellationToken);

            var totalExpectedNative = payments.Sum(p => p.ExpectedAmount);
            var totalRevenueNative = payments.Sum(p => p.PaidAmount);

            var totalExpensesNative = await _context.Expenses
                .AsNoTracking()
                .Where(e => e.PropertyId == prop.Id)
                .SumAsync(e => e.Amount, cancellationToken);

            var noiNative = totalRevenueNative - totalExpensesNative;

            var collectionRate = totalExpectedNative > 0
                ? Math.Round((totalRevenueNative / totalExpectedNative) * 100, 2)
                : 100m;

            // Normalized to USD
            var revenueUSD = await _currencyService.NormalizeToUSDAsync(totalRevenueNative, currency, cancellationToken);
            var expensesUSD = await _currencyService.NormalizeToUSDAsync(totalExpensesNative, currency, cancellationToken);
            var noiUSD = revenueUSD - expensesUSD;

            // Maintenance Tickets
            var tickets = await _context.MaintenanceTickets
                .AsNoTracking()
                .Where(t => t.PropertyId == prop.Id &&
                            t.Status != MaintenanceStatus.Resolved &&
                            t.Status != MaintenanceStatus.Closed &&
                            t.Status != MaintenanceStatus.Cancelled)
                .ToListAsync(cancellationToken);

            var openTicketsCount = tickets.Count;
            var emergencyTicketsCount = tickets.Count(t => t.Priority == MaintenancePriority.Emergency);

            // Algorithmic Health Score (0-100)
            // 1. Occupancy: 40 points
            var occupancyPoints = (occupancyRate / 100m) * 40m;

            // 2. Collection Rate: 30 points
            var collectionPoints = (collectionRate / 100m) * 30m;

            // 3. Profitability margin: 20 points
            var profitPoints = totalRevenueNative > 0
                ? Math.Max(0m, Math.Min(1m, noiNative / totalRevenueNative)) * 20m
                : 10m;

            // 4. Maintenance Health: 10 points
            var maintenanceDeductions = (openTicketsCount * 2) + (emergencyTicketsCount * 5);
            var maintenancePoints = Math.Max(0m, 10m - maintenanceDeductions);

            var totalScore = (int)Math.Round(occupancyPoints + collectionPoints + profitPoints + maintenancePoints);
            totalScore = Math.Clamp(totalScore, 0, 100);

            var (grade, notes) = totalScore switch
            {
                >= 85 => ("A", "Prime Asset Performance — high occupancy, strong collection rate, and healthy cash flow margins."),
                >= 70 => ("B", "Good Asset Performance — stable income stream with minor vacancy or maintenance action items."),
                >= 50 => ("C", "Attention Required — elevated vacancy or maintenance issues impacting net operating income."),
                _ => ("F", "Critical Underperformance — severe vacancy, collection arrears, or critical emergency repairs required.")
            };

            scorecards.Add(new PropertyHealthScorecardDto
            {
                PropertyId = prop.Id,
                PropertyName = prop.Name,
                PropertyCode = prop.Code,
                City = prop.City,
                Country = prop.Country,
                NativeCurrency = currency,
                TotalUnits = totalUnits,
                OccupiedUnits = occupiedUnits,
                OccupancyRatePercent = occupancyRate,
                TotalRevenueNative = totalRevenueNative,
                TotalExpensesNative = totalExpensesNative,
                NOINative = noiNative,
                TotalRevenueUSD = revenueUSD,
                TotalExpensesUSD = expensesUSD,
                NOIUSD = noiUSD,
                CollectionRatePercent = collectionRate,
                OpenTicketsCount = openTicketsCount,
                EmergencyTicketsCount = emergencyTicketsCount,
                HealthScore = totalScore,
                HealthGrade = grade,
                SummaryNotes = notes
            });
        }

        return scorecards;
    }
}
