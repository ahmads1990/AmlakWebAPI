using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Application;
using Amlak.Application.DTOs.Tenants;
using Amlak.Application.Interfaces;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class TenantService : ITenantService
{
    #region Fields

    private readonly AppDbContext _context;
    private readonly ILogger<TenantService> _logger;

    #endregion

    #region Constructors

    public TenantService(AppDbContext context, ILogger<TenantService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #endregion

    #region Public Methods

    public async Task<(IEnumerable<TenantDto> Data, int TotalCount)> GetTenantsAsync(
        ListTenantsDto dto,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tenants
            .AsNoTracking();

        query = ApplyFilters(query, dto);

        var totalCount = await query.CountAsync(cancellationToken);

        query = ApplySorting(query, dto.OrderBy, dto.SortDirection);

        var items = await query
            .Skip((dto.PageIndex - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync(cancellationToken);

        return (items.Adapt<IEnumerable<TenantDto>>(), totalCount);
    }

    public async Task<(TenantOperationResult Result, TenantDto? Data)> GetTenantByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return (TenantOperationResult.ValidationFailed, null);
        }

        var tenant = await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (tenant is null)
        {
            _logger.LogWarning("Tenant {TenantId} not found", id);
            return (TenantOperationResult.NotFound, null);
        }

        return (TenantOperationResult.Success, tenant.Adapt<TenantDto>());
    }

    public async Task<(TenantOperationResult Result, int Id)> CreateTenantAsync(
        CreateTenantDto dto,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var emailExists = await _context.Tenants
            .AnyAsync(t => t.Email.ToLower() == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            _logger.LogWarning("Tenant creation failed: Email {Email} already exists", dto.Email);
            return (TenantOperationResult.DuplicateEmail, 0);
        }

        var normalizedNationalId = dto.NationalId.Trim().ToUpperInvariant();
        var nationalIdExists = await _context.Tenants
            .AnyAsync(t => t.NationalId.ToUpper() == normalizedNationalId, cancellationToken);

        if (nationalIdExists)
        {
            _logger.LogWarning("Tenant creation failed: National ID {NationalId} already exists", dto.NationalId);
            return (TenantOperationResult.DuplicateNationalId, 0);
        }

        var tenant = dto.Adapt<Tenant>();
        tenant.FirstName = dto.FirstName.Trim();
        tenant.LastName = dto.LastName.Trim();
        tenant.Email = normalizedEmail;
        tenant.PhoneNumber = dto.PhoneNumber.Trim();
        tenant.NationalId = normalizedNationalId;
        tenant.EmergencyContactName = dto.EmergencyContactName?.Trim();
        tenant.EmergencyContactPhone = dto.EmergencyContactPhone?.Trim();
        tenant.Notes = dto.Notes?.Trim();

        await _context.Tenants.AddAsync(tenant, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Tenant created successfully: {TenantId} ({TenantName})", tenant.Id, tenant.FirstName + " " + tenant.LastName);

        return (TenantOperationResult.Success, tenant.Id);
    }

    public async Task<TenantOperationResult> UpdateTenantAsync(
        int id,
        UpdateTenantDto dto,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return TenantOperationResult.ValidationFailed;
        }

        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (tenant is null)
        {
            _logger.LogWarning("Tenant update failed: {TenantId} not found", id);
            return TenantOperationResult.NotFound;
        }

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var emailExists = await _context.Tenants
            .AnyAsync(t => t.Email.ToLower() == normalizedEmail && t.Id != id, cancellationToken);

        if (emailExists)
        {
            _logger.LogWarning("Tenant update failed: Email {Email} already taken by another tenant", dto.Email);
            return TenantOperationResult.DuplicateEmail;
        }

        var normalizedNationalId = dto.NationalId.Trim().ToUpperInvariant();
        var nationalIdExists = await _context.Tenants
            .AnyAsync(t => t.NationalId.ToUpper() == normalizedNationalId && t.Id != id, cancellationToken);

        if (nationalIdExists)
        {
            _logger.LogWarning("Tenant update failed: National ID {NationalId} already taken by another tenant", dto.NationalId);
            return TenantOperationResult.DuplicateNationalId;
        }

        tenant.FirstName = dto.FirstName.Trim();
        tenant.LastName = dto.LastName.Trim();
        tenant.Email = normalizedEmail;
        tenant.PhoneNumber = dto.PhoneNumber.Trim();
        tenant.NationalId = normalizedNationalId;
        tenant.DateOfBirth = dto.DateOfBirth;
        tenant.EmergencyContactName = dto.EmergencyContactName?.Trim();
        tenant.EmergencyContactPhone = dto.EmergencyContactPhone?.Trim();
        tenant.Status = dto.Status;
        tenant.Notes = dto.Notes?.Trim();

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Tenant updated successfully: {TenantId}", tenant.Id);

        return TenantOperationResult.Success;
    }

    public async Task<TenantOperationResult> DeleteTenantAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return TenantOperationResult.ValidationFailed;
        }

        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (tenant is null)
        {
            _logger.LogWarning("Tenant deletion failed: {TenantId} not found", id);
            return TenantOperationResult.NotFound;
        }

        tenant.Deleted = true;
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Tenant soft-deleted successfully: {TenantId}", id);
        return TenantOperationResult.Success;
    }

    #endregion

    #region Private Methods

    private static IQueryable<Tenant> ApplyFilters(IQueryable<Tenant> query, ListTenantsDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var search = dto.SearchTerm.Trim().ToLower();
            query = query.Where(t =>
                t.FirstName.ToLower().Contains(search) ||
                t.LastName.ToLower().Contains(search) ||
                (t.FirstName + " " + t.LastName).ToLower().Contains(search) ||
                t.Email.ToLower().Contains(search) ||
                t.PhoneNumber.ToLower().Contains(search) ||
                t.NationalId.ToLower().Contains(search));
        }

        if (dto.Status.HasValue)
        {
            query = query.Where(t => t.Status == dto.Status.Value);
        }

        return query;
    }

    private static IQueryable<Tenant> ApplySorting(
        IQueryable<Tenant> query,
        string? orderBy,
        SortingDirection sortDirection)
    {
        var isAsc = sortDirection == SortingDirection.Ascending;

        return (orderBy?.ToLower()) switch
        {
            "firstname" or "first_name" => isAsc ? query.OrderBy(t => t.FirstName) : query.OrderByDescending(t => t.FirstName),
            "lastname" or "last_name" => isAsc ? query.OrderBy(t => t.LastName) : query.OrderByDescending(t => t.LastName),
            "name" or "fullname" => isAsc ? query.OrderBy(t => t.FirstName).ThenBy(t => t.LastName) : query.OrderByDescending(t => t.FirstName).ThenByDescending(t => t.LastName),
            "email" => isAsc ? query.OrderBy(t => t.Email) : query.OrderByDescending(t => t.Email),
            "phone" or "phonenumber" => isAsc ? query.OrderBy(t => t.PhoneNumber) : query.OrderByDescending(t => t.PhoneNumber),
            "nationalid" or "national_id" => isAsc ? query.OrderBy(t => t.NationalId) : query.OrderByDescending(t => t.NationalId),
            "status" => isAsc ? query.OrderBy(t => t.Status) : query.OrderByDescending(t => t.Status),
            "createddate" => isAsc ? query.OrderBy(t => t.CreatedDate) : query.OrderByDescending(t => t.CreatedDate),
            _ => isAsc ? query.OrderBy(t => t.Id) : query.OrderByDescending(t => t.Id)
        };
    }

    #endregion
}
