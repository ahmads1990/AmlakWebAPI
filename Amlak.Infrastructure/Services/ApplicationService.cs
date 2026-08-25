using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;
using Amlak.Application;
using Amlak.Application.DTOs.Applications;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class ApplicationService : IApplicationService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<ApplicationService> _logger;

    public ApplicationService(
        AppDbContext context,
        ICurrentUserService currentUserService,
        ILogger<ApplicationService> logger)
    {
        _context = context;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<(IEnumerable<RentalApplicationDto> Data, int TotalCount)> GetApplicationsAsync(
        ListApplicationsDto dto,
        CancellationToken cancellationToken = default)
    {
        var query = _context.RentalApplications
            .AsNoTracking()
            .Include(a => a.Property)
            .Include(a => a.Unit)
            .AsQueryable();

        if (dto.PropertyId.HasValue)
        {
            query = query.Where(a => a.PropertyId == dto.PropertyId.Value);
        }

        if (dto.UnitId.HasValue)
        {
            query = query.Where(a => a.UnitId == dto.UnitId.Value);
        }

        if (dto.Status.HasValue)
        {
            query = query.Where(a => a.Status == dto.Status.Value);
        }

        if (dto.StartDate.HasValue)
        {
            query = query.Where(a => a.CreatedDate >= dto.StartDate.Value);
        }

        if (dto.EndDate.HasValue)
        {
            query = query.Where(a => a.CreatedDate <= dto.EndDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var search = dto.SearchTerm.Trim().ToLower();
            query = query.Where(a =>
                a.ApplicantFirstName.ToLower().Contains(search) ||
                a.ApplicantLastName.ToLower().Contains(search) ||
                a.Email.ToLower().Contains(search) ||
                a.PhoneNumber.ToLower().Contains(search) ||
                a.NationalId.ToLower().Contains(search) ||
                a.Unit.UnitNumber.ToLower().Contains(search) ||
                a.Property.Name.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = dto.OrderBy?.ToLower() switch
        {
            "applicantname" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(a => a.ApplicantLastName).ThenByDescending(a => a.ApplicantFirstName)
                : query.OrderBy(a => a.ApplicantLastName).ThenBy(a => a.ApplicantFirstName),
            "status" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(a => a.Status)
                : query.OrderBy(a => a.Status),
            "annualincome" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(a => a.AnnualIncome)
                : query.OrderBy(a => a.AnnualIncome),
            "preferredmoveindate" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(a => a.PreferredMoveInDate)
                : query.OrderBy(a => a.PreferredMoveInDate),
            _ => dto.SortDirection == SortingDirection.Ascending
                ? query.OrderBy(a => a.CreatedDate)
                : query.OrderByDescending(a => a.CreatedDate)
        };

        var items = await query
            .Skip((dto.PageIndex - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ProjectToType<RentalApplicationDto>()
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(RentalApplicationOperationResult Result, RentalApplicationDto? Data)> GetApplicationByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var app = await _context.RentalApplications
            .AsNoTracking()
            .Include(a => a.Property)
            .Include(a => a.Unit)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (app == null)
        {
            return (RentalApplicationOperationResult.NotFound, null);
        }

        return (RentalApplicationOperationResult.Success, app.Adapt<RentalApplicationDto>());
    }

    public async Task<(RentalApplicationOperationResult Result, int ApplicationId)> SubmitApplicationAsync(
        SubmitApplicationDto dto,
        CancellationToken cancellationToken = default)
    {
        var propertyExists = await _context.Properties
            .AnyAsync(p => p.Id == dto.PropertyId, cancellationToken);

        if (!propertyExists)
        {
            return (RentalApplicationOperationResult.PropertyNotFound, 0);
        }

        var unit = await _context.Units
            .FirstOrDefaultAsync(u => u.Id == dto.UnitId && u.PropertyId == dto.PropertyId, cancellationToken);

        if (unit == null)
        {
            return (RentalApplicationOperationResult.UnitNotFound, 0);
        }

        if (unit.Status != UnitStatus.Available && unit.Status != UnitStatus.Turnover)
        {
            return (RentalApplicationOperationResult.UnitNotAvailable, 0);
        }

        var application = dto.Adapt<RentalApplication>();
        application.Status = ApplicationStatus.Pending;
        application.CreatedDate = DateTime.UtcNow;

        await _context.RentalApplications.AddAsync(application, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("New rental application #{ApplicationId} submitted for Unit {UnitNumber} by {ApplicantName}",
            application.Id, unit.UnitNumber, application.ApplicantFirstName + " " + application.ApplicantLastName);

        return (RentalApplicationOperationResult.Success, application.Id);
    }

    public async Task<RentalApplicationOperationResult> UpdateApplicationStatusAsync(
        int id,
        UpdateApplicationStatusDto dto,
        CancellationToken cancellationToken = default)
    {
        var application = await _context.RentalApplications
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (application == null)
        {
            return RentalApplicationOperationResult.NotFound;
        }

        if (application.Status == ApplicationStatus.Approved || application.Status == ApplicationStatus.Rejected)
        {
            return RentalApplicationOperationResult.InvalidStatusTransition;
        }

        application.Status = dto.Status;
        if (!string.IsNullOrEmpty(dto.ReviewNotes))
        {
            application.ReviewNotes = dto.ReviewNotes;
        }
        application.ReviewedDate = DateTime.UtcNow;
        application.ReviewedByUserId = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated application #{ApplicationId} status to {Status}", id, dto.Status);

        return RentalApplicationOperationResult.Success;
    }

    public async Task<(RentalApplicationOperationResult Result, int LeaseId)> ApproveApplicationAsync(
        int id,
        ApproveApplicationDto dto,
        CancellationToken cancellationToken = default)
    {
        var application = await _context.RentalApplications
            .Include(a => a.Unit)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (application == null)
        {
            return (RentalApplicationOperationResult.NotFound, 0);
        }

        if (application.Status == ApplicationStatus.Approved)
        {
            return (RentalApplicationOperationResult.ApplicationAlreadyProcessed, application.GeneratedLeaseId ?? 0);
        }

        var unit = application.Unit;
        if (unit.Status == UnitStatus.Occupied)
        {
            return (RentalApplicationOperationResult.UnitNotAvailable, 0);
        }

        // 1. Resolve or Create Tenant
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.Email.ToLower() == application.Email.ToLower() ||
                                      t.NationalId.ToLower() == application.NationalId.ToLower(), cancellationToken);

        if (tenant == null)
        {
            tenant = new Tenant
            {
                FirstName = application.ApplicantFirstName,
                LastName = application.ApplicantLastName,
                Email = application.Email,
                PhoneNumber = application.PhoneNumber,
                NationalId = application.NationalId,
                Status = TenantStatus.Active,
                Notes = $"Auto-created from approved Rental Application #{application.Id}. Employer: {application.EmployerName ?? "N/A"}"
            };

            await _context.Tenants.AddAsync(tenant, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // 2. Generate Lease Agreement
        var startDate = dto.StartDate ?? application.PreferredMoveInDate;
        var endDate = dto.EndDate ?? startDate.AddMonths(application.LeaseTermMonths).AddDays(-1);
        var monthlyRent = dto.MonthlyRent ?? unit.AskingRent;
        var deposit = dto.SecurityDeposit ?? monthlyRent;

        var lease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = startDate,
            EndDate = endDate,
            MonthlyRent = monthlyRent,
            SecurityDeposit = deposit,
            PaymentDueDay = dto.PaymentDueDay,
            Status = LeaseStatus.Active,
            Terms = dto.Terms ?? $"Residential lease agreement auto-generated from Rental Application #{application.Id}"
        };

        await _context.Leases.AddAsync(lease, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // 3. Generate Rent Payment Schedule
        var payments = new List<RentPayment>();
        var cur = new DateTime(lease.StartDate.Year, lease.StartDate.Month, 1);
        var endLimit = new DateTime(lease.EndDate.Year, lease.EndDate.Month, 1);

        while (cur <= endLimit)
        {
            var pStart = cur == new DateTime(lease.StartDate.Year, lease.StartDate.Month, 1)
                ? lease.StartDate
                : cur;

            var daysInMo = DateTime.DaysInMonth(cur.Year, cur.Month);
            var endOfMo = new DateTime(cur.Year, cur.Month, daysInMo);
            var pEnd = endOfMo > lease.EndDate ? lease.EndDate : endOfMo;
            var dueDate = new DateTime(cur.Year, cur.Month, Math.Min(lease.PaymentDueDay, daysInMo));

            payments.Add(new RentPayment
            {
                LeaseId = lease.Id,
                BillingPeriodStart = pStart,
                BillingPeriodEnd = pEnd,
                DueDate = dueDate,
                ExpectedAmount = lease.MonthlyRent,
                PaidAmount = 0m,
                Balance = lease.MonthlyRent,
                Status = RentPaymentStatus.Pending
            });

            cur = cur.AddMonths(1);
        }

        await _context.RentPayments.AddRangeAsync(payments, cancellationToken);

        // 4. Update Unit Status to Occupied
        unit.Status = UnitStatus.Occupied;

        // 5. Update Application Status to Approved
        application.Status = ApplicationStatus.Approved;
        if (!string.IsNullOrEmpty(dto.ReviewNotes))
        {
            application.ReviewNotes = dto.ReviewNotes;
        }
        application.ReviewedDate = DateTime.UtcNow;
        application.ReviewedByUserId = _currentUserService.UserId;
        application.GeneratedTenantId = tenant.Id;
        application.GeneratedLeaseId = lease.Id;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Approved rental application #{AppId}: Tenant #{TenantId}, Lease #{LeaseId}, Unit #{UnitId} set to Occupied",
            application.Id, tenant.Id, lease.Id, unit.Id);

        return (RentalApplicationOperationResult.Success, lease.Id);
    }

    public async Task<RentalApplicationOperationResult> RejectApplicationAsync(
        int id,
        RejectApplicationDto dto,
        CancellationToken cancellationToken = default)
    {
        var application = await _context.RentalApplications
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (application == null)
        {
            return RentalApplicationOperationResult.NotFound;
        }

        if (application.Status == ApplicationStatus.Approved)
        {
            return RentalApplicationOperationResult.ApplicationAlreadyProcessed;
        }

        application.Status = ApplicationStatus.Rejected;
        application.RejectionReason = dto.RejectionReason;
        if (!string.IsNullOrEmpty(dto.ReviewNotes))
        {
            application.ReviewNotes = dto.ReviewNotes;
        }
        application.ReviewedDate = DateTime.UtcNow;
        application.ReviewedByUserId = _currentUserService.UserId;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Rejected rental application #{AppId}. Reason: {Reason}", id, dto.RejectionReason);

        return RentalApplicationOperationResult.Success;
    }
}
