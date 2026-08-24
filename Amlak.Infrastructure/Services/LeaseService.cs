using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Application;
using Amlak.Application.DTOs.Leases;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class LeaseService : ILeaseService
{
    #region Fields

    private readonly AppDbContext _context;
    private readonly ILogger<LeaseService> _logger;

    #endregion

    #region Constructors

    public LeaseService(AppDbContext context, ILogger<LeaseService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #endregion

    #region Public Methods

    public async Task<(IEnumerable<LeaseDto> Data, int TotalCount)> GetLeasesAsync(
        ListLeasesDto dto,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Leases
            .AsNoTracking()
            .Include(l => l.Unit)
                .ThenInclude(u => u.Property)
            .Include(l => l.Tenant)
            .AsQueryable();

        query = ApplyFilters(query, dto);

        var totalCount = await query.CountAsync(cancellationToken);

        query = ApplySorting(query, dto.OrderBy, dto.SortDirection);

        var items = await query
            .Skip((dto.PageIndex - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync(cancellationToken);

        return (items.Adapt<IEnumerable<LeaseDto>>(), totalCount);
    }

    public async Task<(LeaseOperationResult Result, LeaseDto? Data)> GetLeaseByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return (LeaseOperationResult.ValidationFailed, null);
        }

        var lease = await _context.Leases
            .AsNoTracking()
            .Include(l => l.Unit)
                .ThenInclude(u => u.Property)
            .Include(l => l.Tenant)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (lease is null)
        {
            _logger.LogWarning("Lease {LeaseId} not found", id);
            return (LeaseOperationResult.NotFound, null);
        }

        return (LeaseOperationResult.Success, lease.Adapt<LeaseDto>());
    }

    public async Task<(LeaseOperationResult Result, int Id)> CreateLeaseAsync(
        CreateLeaseDto dto,
        CancellationToken cancellationToken = default)
    {
        var unit = await _context.Units
            .FirstOrDefaultAsync(u => u.Id == dto.UnitId, cancellationToken);

        if (unit is null)
        {
            _logger.LogWarning("Lease creation failed: Unit {UnitId} not found", dto.UnitId);
            return (LeaseOperationResult.UnitNotFound, 0);
        }

        var tenantExists = await _context.Tenants
            .AnyAsync(t => t.Id == dto.TenantId, cancellationToken);

        if (!tenantExists)
        {
            _logger.LogWarning("Lease creation failed: Tenant {TenantId} not found", dto.TenantId);
            return (LeaseOperationResult.TenantNotFound, 0);
        }

        // Invariant Guard: Prevent overlapping active leases for the same unit
        if (dto.Status == LeaseStatus.Active)
        {
            var hasOverlap = await _context.Leases.AnyAsync(l =>
                l.UnitId == dto.UnitId &&
                l.Status == LeaseStatus.Active &&
                l.StartDate < dto.EndDate &&
                dto.StartDate < l.EndDate,
                cancellationToken);

            if (hasOverlap)
            {
                _logger.LogWarning("Lease creation failed: Overlapping active lease exists for Unit {UnitId} in date range {StartDate} - {EndDate}",
                    dto.UnitId, dto.StartDate, dto.EndDate);
                return (LeaseOperationResult.OverlappingLease, 0);
            }

            // Activating a lease automatically transitions unit to Occupied
            unit.Status = UnitStatus.Occupied;
            unit.VacantSince = null;
        }

        var lease = dto.Adapt<Lease>();
        lease.Terms = dto.Terms?.Trim();
        lease.DocumentUrl = dto.DocumentUrl?.Trim();
        lease.Notes = dto.Notes?.Trim();

        await _context.Leases.AddAsync(lease, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Lease created successfully: {LeaseId} for Unit {UnitId}, Tenant {TenantId}", lease.Id, dto.UnitId, dto.TenantId);

        return (LeaseOperationResult.Success, lease.Id);
    }

    public async Task<LeaseOperationResult> UpdateLeaseAsync(
        int id,
        UpdateLeaseDto dto,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return LeaseOperationResult.ValidationFailed;
        }

        var lease = await _context.Leases
            .Include(l => l.Unit)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (lease is null)
        {
            _logger.LogWarning("Lease update failed: {LeaseId} not found", id);
            return LeaseOperationResult.NotFound;
        }

        if (dto.Status == LeaseStatus.Active)
        {
            var hasOverlap = await _context.Leases.AnyAsync(l =>
                l.UnitId == lease.UnitId &&
                l.Id != id &&
                l.Status == LeaseStatus.Active &&
                l.StartDate < dto.EndDate &&
                dto.StartDate < l.EndDate,
                cancellationToken);

            if (hasOverlap)
            {
                _logger.LogWarning("Lease update failed: Overlapping active lease exists for Unit {UnitId}", lease.UnitId);
                return LeaseOperationResult.OverlappingLease;
            }

            lease.Unit.Status = UnitStatus.Occupied;
            lease.Unit.VacantSince = null;
        }

        lease.StartDate = dto.StartDate;
        lease.EndDate = dto.EndDate;
        lease.MonthlyRent = dto.MonthlyRent;
        lease.SecurityDeposit = dto.SecurityDeposit;
        lease.PaymentDueDay = dto.PaymentDueDay;
        lease.Status = dto.Status;
        lease.Terms = dto.Terms?.Trim();
        lease.DocumentUrl = dto.DocumentUrl?.Trim();
        lease.Notes = dto.Notes?.Trim();

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Lease updated successfully: {LeaseId}", lease.Id);

        return LeaseOperationResult.Success;
    }

    public async Task<LeaseOperationResult> TerminateLeaseAsync(
        int id,
        TerminateLeaseDto dto,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return LeaseOperationResult.ValidationFailed;
        }

        var lease = await _context.Leases
            .Include(l => l.Unit)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (lease is null)
        {
            _logger.LogWarning("Lease termination failed: {LeaseId} not found", id);
            return LeaseOperationResult.NotFound;
        }

        if (lease.Status == LeaseStatus.Terminated)
        {
            _logger.LogWarning("Lease {LeaseId} is already terminated", id);
            return LeaseOperationResult.InvalidStatusTransition;
        }

        lease.Status = LeaseStatus.Terminated;
        var terminationNote = $"Terminated on {dto.TerminationDate:yyyy-MM-dd}. Reason: {dto.Reason ?? "Not specified"}";
        lease.Notes = string.IsNullOrWhiteSpace(lease.Notes)
            ? terminationNote
            : $"{lease.Notes} | {terminationNote}";

        // Transition unit status upon lease termination
        lease.Unit.Status = dto.ResultingUnitStatus;
        lease.Unit.VacantSince = dto.TerminationDate;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Lease {LeaseId} terminated successfully. Unit {UnitId} transitioned to {UnitStatus}",
            id, lease.UnitId, dto.ResultingUnitStatus);

        return LeaseOperationResult.Success;
    }

    public async Task<(LeaseOperationResult Result, int NewLeaseId)> RenewLeaseAsync(
        int leaseId,
        RenewLeaseDto dto,
        CancellationToken cancellationToken = default)
    {
        if (leaseId <= 0)
        {
            return (LeaseOperationResult.ValidationFailed, 0);
        }

        var existingLease = await _context.Leases
            .Include(l => l.Unit)
            .Include(l => l.Tenant)
            .FirstOrDefaultAsync(l => l.Id == leaseId, cancellationToken);

        if (existingLease is null)
        {
            _logger.LogWarning("Lease renewal failed: Existing lease {LeaseId} not found", leaseId);
            return (LeaseOperationResult.NotFound, 0);
        }

        if (existingLease.Status != LeaseStatus.Active && existingLease.Status != LeaseStatus.Expired)
        {
            _logger.LogWarning("Lease renewal failed: Lease {LeaseId} is in {Status} status and cannot be renewed", leaseId, existingLease.Status);
            return (LeaseOperationResult.InvalidStatusTransition, 0);
        }

        // Calculate new rent based on explicit value or escalation percentage preset
        decimal newRent;
        if (dto.NewMonthlyRent.HasValue && dto.NewMonthlyRent.Value > 0)
        {
            newRent = dto.NewMonthlyRent.Value;
        }
        else if (dto.EscalationPercentage.HasValue)
        {
            newRent = Math.Round(existingLease.MonthlyRent * (1m + (dto.EscalationPercentage.Value / 100m)), 2);
        }
        else
        {
            newRent = existingLease.MonthlyRent;
        }

        // Invariant Guard: Check overlapping active leases (excluding current lease being renewed)
        var hasOverlap = await _context.Leases.AnyAsync(l =>
            l.UnitId == existingLease.UnitId &&
            l.Id != leaseId &&
            l.Status == LeaseStatus.Active &&
            l.StartDate < dto.EndDate &&
            dto.StartDate < l.EndDate,
            cancellationToken);

        if (hasOverlap)
        {
            _logger.LogWarning("Lease renewal failed: Overlapping active lease exists for Unit {UnitId} in renewal range {StartDate} - {EndDate}",
                existingLease.UnitId, dto.StartDate, dto.EndDate);
            return (LeaseOperationResult.OverlappingLease, 0);
        }

        // Mark existing lease as Renewed
        existingLease.Status = LeaseStatus.Renewed;

        // Create new consecutive active lease
        var newLease = new Lease
        {
            UnitId = existingLease.UnitId,
            TenantId = existingLease.TenantId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            MonthlyRent = newRent,
            SecurityDeposit = dto.SecurityDeposit ?? existingLease.SecurityDeposit,
            PaymentDueDay = dto.PaymentDueDay ?? existingLease.PaymentDueDay,
            Status = LeaseStatus.Active,
            Terms = dto.Terms?.Trim() ?? existingLease.Terms,
            DocumentUrl = dto.DocumentUrl?.Trim(),
            Notes = dto.Notes?.Trim() ?? $"Renewed from Lease #{existingLease.Id}"
        };

        // Ensure unit is active and marked occupied
        existingLease.Unit.Status = UnitStatus.Occupied;
        existingLease.Unit.VacantSince = null;

        await _context.Leases.AddAsync(newLease, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Lease {OldLeaseId} successfully renewed into Lease {NewLeaseId} for Unit {UnitId} at rent {NewRent}",
            leaseId, newLease.Id, newLease.UnitId, newRent);

        return (LeaseOperationResult.Success, newLease.Id);
    }

    #endregion

    #region Private Methods

    private static IQueryable<Lease> ApplyFilters(IQueryable<Lease> query, ListLeasesDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var search = dto.SearchTerm.Trim().ToLower();
            query = query.Where(l =>
                l.Unit.UnitNumber.ToLower().Contains(search) ||
                l.Unit.Property.Name.ToLower().Contains(search) ||
                l.Unit.Property.Code.ToLower().Contains(search) ||
                l.Tenant.FirstName.ToLower().Contains(search) ||
                l.Tenant.LastName.ToLower().Contains(search) ||
                (l.Tenant.FirstName + " " + l.Tenant.LastName).ToLower().Contains(search) ||
                l.Tenant.Email.ToLower().Contains(search) ||
                l.Tenant.PhoneNumber.ToLower().Contains(search));
        }

        if (dto.PropertyId.HasValue)
        {
            query = query.Where(l => l.Unit.PropertyId == dto.PropertyId.Value);
        }

        if (dto.UnitId.HasValue)
        {
            query = query.Where(l => l.UnitId == dto.UnitId.Value);
        }

        if (dto.TenantId.HasValue)
        {
            query = query.Where(l => l.TenantId == dto.TenantId.Value);
        }

        if (dto.Status.HasValue)
        {
            query = query.Where(l => l.Status == dto.Status.Value);
        }

        if (dto.ExpiringBefore.HasValue)
        {
            query = query.Where(l => l.Status == LeaseStatus.Active && l.EndDate <= dto.ExpiringBefore.Value);
        }

        return query;
    }

    private static IQueryable<Lease> ApplySorting(
        IQueryable<Lease> query,
        string? orderBy,
        SortingDirection sortDirection)
    {
        var isAsc = sortDirection == SortingDirection.Ascending;

        return (orderBy?.ToLower()) switch
        {
            "startdate" => isAsc ? query.OrderBy(l => l.StartDate) : query.OrderByDescending(l => l.StartDate),
            "enddate" => isAsc ? query.OrderBy(l => l.EndDate) : query.OrderByDescending(l => l.EndDate),
            "rent" or "monthlyrent" => isAsc ? query.OrderBy(l => l.MonthlyRent) : query.OrderByDescending(l => l.MonthlyRent),
            "status" => isAsc ? query.OrderBy(l => l.Status) : query.OrderByDescending(l => l.Status),
            "unit" or "unitnumber" => isAsc ? query.OrderBy(l => l.Unit.UnitNumber) : query.OrderByDescending(l => l.Unit.UnitNumber),
            "tenant" or "tenantname" => isAsc ? query.OrderBy(l => l.Tenant.FirstName).ThenBy(l => l.Tenant.LastName) : query.OrderByDescending(l => l.Tenant.FirstName).ThenByDescending(l => l.Tenant.LastName),
            "createddate" => isAsc ? query.OrderBy(l => l.CreatedDate) : query.OrderByDescending(l => l.CreatedDate),
            _ => isAsc ? query.OrderBy(l => l.Id) : query.OrderByDescending(l => l.Id)
        };
    }

    #endregion
}
