using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application.Common.Config;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class DashboardServiceTests
{
    private readonly ILogger<DashboardService> _logger = Substitute.For<ILogger<DashboardService>>();
    private readonly ILogger<CurrencyService> _currencyLogger = Substitute.For<ILogger<CurrencyService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public DashboardServiceTests()
    {
        MappingConfig.ConfigureMappings();
        _currentUserService.UserId.Returns(1);
    }

    private AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options, _currentUserService);
    }

    [Fact]
    public async Task GetActionRadar_ShouldDetectOverduePaymentsExpiringLeasesAndEmergencyTickets()
    {
        using var context = CreateDbContext();
        var currencyService = new CurrencyService(context, _currencyLogger);
        var dashboardService = new DashboardService(context, currencyService, _logger);

        var now = DateTime.UtcNow;

        var prop = new Property
        {
            Name = "Sunset Heights",
            Code = "SUNSET-DXB",
            NativeCurrency = "AED"
        };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit1 = new Unit { PropertyId = prop.Id, UnitNumber = "101", Status = UnitStatus.Occupied, AskingRent = 5500m };
        var unit2 = new Unit { PropertyId = prop.Id, UnitNumber = "102", Status = UnitStatus.Available, AskingRent = 6000m, VacantSince = now.AddDays(-10) };
        var unit3 = new Unit { PropertyId = prop.Id, UnitNumber = "103", Status = UnitStatus.Turnover, AskingRent = 6500m };
        context.Units.AddRange(unit1, unit2, unit3);

        var tenant = new Tenant { FirstName = "Ali", LastName = "Khan", Email = "ali@example.com" };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        // 1. Expiring Lease in 20 days
        var lease = new Lease
        {
            UnitId = unit1.Id,
            TenantId = tenant.Id,
            StartDate = now.AddMonths(-11),
            EndDate = now.AddDays(20),
            MonthlyRent = 5500m,
            Status = LeaseStatus.Active
        };
        context.Leases.Add(lease);
        await context.SaveChangesAsync();

        // 2. Overdue Rent Payment
        context.RentPayments.Add(new RentPayment
        {
            LeaseId = lease.Id,
            BillingPeriodStart = now.AddDays(-30),
            BillingPeriodEnd = now.AddDays(-1),
            DueDate = now.AddDays(-10),
            ExpectedAmount = 5500m,
            PaidAmount = 0m,
            Balance = 5500m,
            Status = RentPaymentStatus.Overdue
        });

        // 3. Emergency unassigned maintenance ticket
        context.MaintenanceTickets.Add(new MaintenanceTicket
        {
            PropertyId = prop.Id,
            UnitId = unit1.Id,
            Title = "Major Water Leakage",
            Category = MaintenanceCategory.Plumbing,
            Priority = MaintenancePriority.Emergency,
            Status = MaintenanceStatus.Reported,
            CreatedDate = now
        });

        await context.SaveChangesAsync();

        var radar = await dashboardService.GetActionRadarAsync();

        radar.OverduePaymentsCount.Should().Be(1);
        radar.OverduePaymentsTotalUSD.Should().BeGreaterThan(0);
        radar.ExpiringLeases30DaysCount.Should().Be(1);
        radar.EmergencyTicketsCount.Should().Be(1);
        radar.UnassignedTicketsCount.Should().Be(1);
        radar.VacantUnitsCount.Should().Be(1);
        radar.TurnoverUnitsCount.Should().Be(1);
    }

    [Fact]
    public async Task GetCashFlow_ShouldNormalizeMultiCurrencyRentAndExpensesToUSD()
    {
        using var context = CreateDbContext();
        var currencyService = new CurrencyService(context, _currencyLogger);
        var dashboardService = new DashboardService(context, currencyService, _logger);

        // Dubai property (AED: rate 0.2723)
        var dxbProp = new Property { Name = "Dubai Marina Tower", Code = "DXB-01", NativeCurrency = "AED" };
        // London property (GBP: rate 1.28)
        var ldnProp = new Property { Name = "London Luxury Flats", Code = "LDN-01", NativeCurrency = "GBP" };
        context.Properties.AddRange(dxbProp, ldnProp);
        await context.SaveChangesAsync();

        var dxbUnit = new Unit { PropertyId = dxbProp.Id, UnitNumber = "D101", Status = UnitStatus.Occupied, AskingRent = 10000m };
        var ldnUnit = new Unit { PropertyId = ldnProp.Id, UnitNumber = "L101", Status = UnitStatus.Occupied, AskingRent = 2000m };
        context.Units.AddRange(dxbUnit, ldnUnit);

        var tenant = new Tenant { FirstName = "John", LastName = "Doe", Email = "john@example.com" };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var dxbLease = new Lease { UnitId = dxbUnit.Id, TenantId = tenant.Id, StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 12, 31), MonthlyRent = 10000m, Status = LeaseStatus.Active };
        var ldnLease = new Lease { UnitId = ldnUnit.Id, TenantId = tenant.Id, StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 12, 31), MonthlyRent = 2000m, Status = LeaseStatus.Active };
        context.Leases.AddRange(dxbLease, ldnLease);
        await context.SaveChangesAsync();

        // Rent payments: 10,000 AED ($2,723 USD) + 2,000 GBP ($2,560 USD) = $5,283 USD
        context.RentPayments.AddRange(
            new RentPayment
            {
                LeaseId = dxbLease.Id,
                BillingPeriodStart = new DateTime(2026, 8, 1),
                BillingPeriodEnd = new DateTime(2026, 8, 31),
                DueDate = new DateTime(2026, 8, 1),
                ExpectedAmount = 10000m,
                PaidAmount = 10000m,
                Status = RentPaymentStatus.Paid
            },
            new RentPayment
            {
                LeaseId = ldnLease.Id,
                BillingPeriodStart = new DateTime(2026, 8, 1),
                BillingPeriodEnd = new DateTime(2026, 8, 31),
                DueDate = new DateTime(2026, 8, 1),
                ExpectedAmount = 2000m,
                PaidAmount = 2000m,
                Status = RentPaymentStatus.Paid
            }
        );

        // Expenses: 2,000 AED ($544.60 USD) + 500 GBP ($640.00 USD) = $1,184.60 USD
        context.Expenses.AddRange(
            new PropertyExpense { PropertyId = dxbProp.Id, Title = "Cleaning", Amount = 2000m, ExpenseDate = new DateTime(2026, 8, 15) },
            new PropertyExpense { PropertyId = ldnProp.Id, Title = "Repairs", Amount = 500m, ExpenseDate = new DateTime(2026, 8, 15) }
        );
        await context.SaveChangesAsync();

        var cashFlow = await dashboardService.GetCashFlowAsync(2026, 8);

        cashFlow.TotalCollectedRentUSD.Should().Be(5283.00m);
        cashFlow.TotalOperatingExpensesUSD.Should().Be(1184.60m);
        cashFlow.NetOperatingIncomeUSD.Should().Be(4098.40m); // 5283 - 1184.60
        cashFlow.CollectionRatePercent.Should().Be(100.0m);
    }

    [Fact]
    public async Task GetVacancyLoss_ShouldCalculateDaysAndEstimatedLossUSDAccurately()
    {
        using var context = CreateDbContext();
        var currencyService = new CurrencyService(context, _currencyLogger);
        var dashboardService = new DashboardService(context, currencyService, _logger);

        var now = DateTime.UtcNow;

        var prop = new Property { Name = "Nile Plaza", Code = "NILE-01", NativeCurrency = "USD" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var vacantUnit = new Unit
        {
            PropertyId = prop.Id,
            UnitNumber = "Suite 301",
            Type = UnitType.TwoBedroom,
            Status = UnitStatus.Available,
            AskingRent = 3000m, // $100/day
            VacantSince = now.AddDays(-15) // 15 days vacant => $1,500 loss
        };
        context.Units.Add(vacantUnit);
        await context.SaveChangesAsync();

        var loss = await dashboardService.GetVacancyLossAsync();

        loss.TotalVacantUnits.Should().Be(1);
        loss.CumulativeDaysVacant.Should().Be(15);
        loss.TotalEstimatedLossUSD.Should().Be(1500.00m);
    }

    [Fact]
    public async Task GetPropertyScorecards_ShouldComputeAccurateGradesAndScores()
    {
        using var context = CreateDbContext();
        var currencyService = new CurrencyService(context, _currencyLogger);
        var dashboardService = new DashboardService(context, currencyService, _logger);

        var prop = new Property { Name = "Top Tier Residences", Code = "TOP-01", NativeCurrency = "USD" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit { PropertyId = prop.Id, UnitNumber = "101", Status = UnitStatus.Occupied, AskingRent = 5000m };
        context.Units.Add(unit);

        var tenant = new Tenant { FirstName = "Super", LastName = "Tenant", Email = "super@example.com" };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var lease = new Lease { UnitId = unit.Id, TenantId = tenant.Id, StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 12, 31), MonthlyRent = 5000m, Status = LeaseStatus.Active };
        context.Leases.Add(lease);

        context.RentPayments.Add(new RentPayment
        {
            LeaseId = lease.Id,
            DueDate = new DateTime(2026, 8, 1),
            ExpectedAmount = 5000m,
            PaidAmount = 5000m,
            Status = RentPaymentStatus.Paid
        });
        await context.SaveChangesAsync();

        var scorecards = (await dashboardService.GetPropertyScorecardsAsync()).ToList();

        scorecards.Should().HaveCount(1);
        var card = scorecards.First();
        card.OccupancyRatePercent.Should().Be(100.0m);
        card.CollectionRatePercent.Should().Be(100.0m);
        card.HealthGrade.Should().Be("A");
        card.HealthScore.Should().BeGreaterThanOrEqualTo(85);
    }
}
