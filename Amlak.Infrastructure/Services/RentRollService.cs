using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Application;
using Amlak.Application.DTOs.RentRoll;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class RentRollService : IRentRollService
{
    #region Fields

    private readonly AppDbContext _context;
    private readonly ILogger<RentRollService> _logger;

    #endregion

    #region Constructors

    public RentRollService(AppDbContext context, ILogger<RentRollService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #endregion

    #region Public Methods

    public async Task<(IEnumerable<RentPaymentDto> Data, int TotalCount)> GetRentRollAsync(
        ListRentRollDto dto,
        CancellationToken cancellationToken = default)
    {
        var query = _context.RentPayments
            .AsNoTracking()
            .Include(r => r.Lease)
                .ThenInclude(l => l.Unit)
                    .ThenInclude(u => u.Property)
            .Include(r => r.Lease)
                .ThenInclude(l => l.Tenant)
            .AsQueryable();

        query = ApplyFilters(query, dto);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(r => r.DueDate)
            .Skip((dto.PageIndex - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync(cancellationToken);

        return (items.Adapt<IEnumerable<RentPaymentDto>>(), totalCount);
    }

    public async Task<IEnumerable<RentPaymentDto>> GetLeaseRentScheduleAsync(
        int leaseId,
        CancellationToken cancellationToken = default)
    {
        if (leaseId <= 0)
        {
            return Enumerable.Empty<RentPaymentDto>();
        }

        var items = await _context.RentPayments
            .AsNoTracking()
            .Include(r => r.Lease)
                .ThenInclude(l => l.Unit)
                    .ThenInclude(u => u.Property)
            .Include(r => r.Lease)
                .ThenInclude(l => l.Tenant)
            .Where(r => r.LeaseId == leaseId)
            .OrderBy(r => r.DueDate)
            .ToListAsync(cancellationToken);

        return items.Adapt<IEnumerable<RentPaymentDto>>();
    }

    public async Task<(RentRollOperationResult Result, RentPaymentDto? Data)> GetPaymentByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return (RentRollOperationResult.ValidationFailed, null);
        }

        var payment = await _context.RentPayments
            .AsNoTracking()
            .Include(r => r.Lease)
                .ThenInclude(l => l.Unit)
                    .ThenInclude(u => u.Property)
            .Include(r => r.Lease)
                .ThenInclude(l => l.Tenant)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (payment is null)
        {
            _logger.LogWarning("Rent payment {PaymentId} not found", id);
            return (RentRollOperationResult.NotFound, null);
        }

        return (RentRollOperationResult.Success, payment.Adapt<RentPaymentDto>());
    }

    public async Task<RentRollOperationResult> RecordPaymentAsync(
        RecordPaymentDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto.RentPaymentId <= 0 || dto.PaymentAmount <= 0)
        {
            return RentRollOperationResult.ValidationFailed;
        }

        var payment = await _context.RentPayments
            .Include(r => r.Lease)
            .FirstOrDefaultAsync(r => r.Id == dto.RentPaymentId, cancellationToken);

        if (payment is null)
        {
            _logger.LogWarning("Record payment failed: RentPayment {PaymentId} not found", dto.RentPaymentId);
            return RentRollOperationResult.NotFound;
        }

        if (payment.Balance <= 0 || payment.Status == RentPaymentStatus.Paid)
        {
            _logger.LogWarning("Record payment failed: RentPayment {PaymentId} is already settled in full", dto.RentPaymentId);
            return RentRollOperationResult.PaymentAlreadySettled;
        }

        if (dto.PaymentAmount > payment.Balance)
        {
            _logger.LogWarning("Record payment failed: Payment amount {Amount} exceeds outstanding balance {Balance}",
                dto.PaymentAmount, payment.Balance);
            return RentRollOperationResult.InvalidPaymentAmount;
        }

        payment.PaidAmount += dto.PaymentAmount;
        payment.Balance = payment.ExpectedAmount - payment.PaidAmount;
        payment.PaymentDate = dto.PaymentDate;
        payment.PaymentMethod = dto.PaymentMethod;
        payment.TransactionReference = dto.TransactionReference?.Trim();
        payment.ReceiptNumber = string.IsNullOrWhiteSpace(dto.ReceiptNumber)
            ? $"REC-{payment.Id:D6}-{DateTime.UtcNow:yyyyMMdd}"
            : dto.ReceiptNumber.Trim();

        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            payment.Notes = string.IsNullOrWhiteSpace(payment.Notes)
                ? dto.Notes.Trim()
                : $"{payment.Notes} | {dto.Notes.Trim()}";
        }

        payment.Status = payment.Balance == 0
            ? RentPaymentStatus.Paid
            : RentPaymentStatus.PartiallyPaid;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Recorded payment of {Amount} for RentPayment {PaymentId}. Status: {Status}, Remaining balance: {Balance}",
            dto.PaymentAmount, payment.Id, payment.Status, payment.Balance);

        return RentRollOperationResult.Success;
    }

    public async Task<RentRollSummaryDto> GetRentRollSummaryAsync(
        int? propertyId,
        int? year,
        int? month,
        CancellationToken cancellationToken = default)
    {
        var query = _context.RentPayments
            .AsNoTracking()
            .Include(r => r.Lease)
                .ThenInclude(l => l.Unit)
                    .ThenInclude(u => u.Property)
            .AsQueryable();

        if (propertyId.HasValue)
        {
            query = query.Where(r => r.Lease.Unit.PropertyId == propertyId.Value);
        }

        if (year.HasValue)
        {
            query = query.Where(r => r.DueDate.Year == year.Value);
        }

        if (month.HasValue)
        {
            query = query.Where(r => r.DueDate.Month == month.Value);
        }

        var payments = await query.ToListAsync(cancellationToken);

        var totalExpected = payments.Sum(p => p.ExpectedAmount);
        var totalCollected = payments.Sum(p => p.PaidAmount);
        var totalOutstanding = payments.Sum(p => p.Balance);
        var totalOverdue = payments.Where(p => p.Status == RentPaymentStatus.Overdue).Sum(p => p.Balance);
        var collectionRate = totalExpected > 0
            ? Math.Round((totalCollected / totalExpected) * 100m, 2)
            : 0m;

        string propertyName = string.Empty;
        string currency = "USD";

        if (propertyId.HasValue)
        {
            var prop = await _context.Properties.FindAsync([propertyId.Value], cancellationToken);
            if (prop is not null)
            {
                propertyName = prop.Name;
                currency = prop.NativeCurrency;
            }
        }

        return new RentRollSummaryDto
        {
            PropertyId = propertyId,
            PropertyName = propertyName,
            NativeCurrency = currency,
            TotalExpected = totalExpected,
            TotalCollected = totalCollected,
            TotalOutstanding = totalOutstanding,
            TotalOverdue = totalOverdue,
            CollectionRatePercentage = collectionRate,
            TotalPaymentsCount = payments.Count,
            PaidCount = payments.Count(p => p.Status == RentPaymentStatus.Paid),
            PartiallyPaidCount = payments.Count(p => p.Status == RentPaymentStatus.PartiallyPaid),
            OverdueCount = payments.Count(p => p.Status == RentPaymentStatus.Overdue),
            PendingCount = payments.Count(p => p.Status == RentPaymentStatus.Pending)
        };
    }

    public async Task<int> MarkOverduePaymentsAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;

        var overduePayments = await _context.RentPayments
            .Where(r => (r.Status == RentPaymentStatus.Pending || r.Status == RentPaymentStatus.PartiallyPaid) &&
                        r.DueDate < today)
            .ToListAsync(cancellationToken);

        foreach (var payment in overduePayments)
        {
            payment.Status = RentPaymentStatus.Overdue;
        }

        if (overduePayments.Count > 0)
        {
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Marked {Count} overdue rent payments", overduePayments.Count);
        }

        return overduePayments.Count;
    }

    public async Task GenerateScheduleForLeaseAsync(
        int leaseId,
        CancellationToken cancellationToken = default)
    {
        var lease = await _context.Leases
            .FirstOrDefaultAsync(l => l.Id == leaseId, cancellationToken);

        if (lease is null)
        {
            _logger.LogWarning("Cannot generate schedule: Lease {LeaseId} not found", leaseId);
            return;
        }

        var currentDate = new DateTime(lease.StartDate.Year, lease.StartDate.Month, 1);
        var endDateLimit = new DateTime(lease.EndDate.Year, lease.EndDate.Month, 1);

        var payments = new List<RentPayment>();

        while (currentDate <= endDateLimit)
        {
            var periodStart = currentDate == new DateTime(lease.StartDate.Year, lease.StartDate.Month, 1)
                ? lease.StartDate
                : currentDate;

            var daysInMonth = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);
            var endOfMonth = new DateTime(currentDate.Year, currentDate.Month, daysInMonth);
            var periodEnd = endOfMonth > lease.EndDate ? lease.EndDate : endOfMonth;

            var dueDayClamped = Math.Min(lease.PaymentDueDay, daysInMonth);
            var dueDate = new DateTime(currentDate.Year, currentDate.Month, dueDayClamped);

            var alreadyExists = await _context.RentPayments.AnyAsync(r =>
                r.LeaseId == lease.Id &&
                r.BillingPeriodStart.Year == periodStart.Year &&
                r.BillingPeriodStart.Month == periodStart.Month,
                cancellationToken);

            if (!alreadyExists)
            {
                var isPastDue = dueDate < DateTime.UtcNow.Date;
                payments.Add(new RentPayment
                {
                    LeaseId = lease.Id,
                    BillingPeriodStart = periodStart,
                    BillingPeriodEnd = periodEnd,
                    DueDate = dueDate,
                    ExpectedAmount = lease.MonthlyRent,
                    PaidAmount = 0m,
                    Balance = lease.MonthlyRent,
                    Status = isPastDue ? RentPaymentStatus.Overdue : RentPaymentStatus.Pending
                });
            }

            currentDate = currentDate.AddMonths(1);
        }

        if (payments.Count > 0)
        {
            await _context.RentPayments.AddRangeAsync(payments, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Generated {Count} monthly payment schedule records for Lease {LeaseId}", payments.Count, leaseId);
        }
    }

    #endregion

    #region Private Methods

    private static IQueryable<RentPayment> ApplyFilters(IQueryable<RentPayment> query, ListRentRollDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var search = dto.SearchTerm.Trim().ToLower();
            query = query.Where(r =>
                r.Lease.Unit.UnitNumber.ToLower().Contains(search) ||
                r.Lease.Unit.Property.Name.ToLower().Contains(search) ||
                r.Lease.Unit.Property.Code.ToLower().Contains(search) ||
                r.Lease.Tenant.FirstName.ToLower().Contains(search) ||
                r.Lease.Tenant.LastName.ToLower().Contains(search) ||
                (r.Lease.Tenant.FirstName + " " + r.Lease.Tenant.LastName).ToLower().Contains(search) ||
                (r.ReceiptNumber != null && r.ReceiptNumber.ToLower().Contains(search)) ||
                (r.TransactionReference != null && r.TransactionReference.ToLower().Contains(search)));
        }

        if (dto.PropertyId.HasValue)
        {
            query = query.Where(r => r.Lease.Unit.PropertyId == dto.PropertyId.Value);
        }

        if (dto.UnitId.HasValue)
        {
            query = query.Where(r => r.Lease.UnitId == dto.UnitId.Value);
        }

        if (dto.TenantId.HasValue)
        {
            query = query.Where(r => r.Lease.TenantId == dto.TenantId.Value);
        }

        if (dto.LeaseId.HasValue)
        {
            query = query.Where(r => r.LeaseId == dto.LeaseId.Value);
        }

        if (dto.Status.HasValue)
        {
            query = query.Where(r => r.Status == dto.Status.Value);
        }

        if (dto.DueDateFrom.HasValue)
        {
            query = query.Where(r => r.DueDate >= dto.DueDateFrom.Value);
        }

        if (dto.DueDateTo.HasValue)
        {
            query = query.Where(r => r.DueDate <= dto.DueDateTo.Value);
        }

        if (dto.Year.HasValue)
        {
            query = query.Where(r => r.DueDate.Year == dto.Year.Value);
        }

        if (dto.Month.HasValue)
        {
            query = query.Where(r => r.DueDate.Month == dto.Month.Value);
        }

        return query;
    }

    #endregion
}
