using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Application;
using Amlak.Application.DTOs.Units;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class UnitService : IUnitService
{
    #region Fields

    private readonly AppDbContext _context;
    private readonly ILogger<UnitService> _logger;

    #endregion

    #region Constructors

    public UnitService(AppDbContext context, ILogger<UnitService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #endregion

    #region Public Methods

    public async Task<(IEnumerable<UnitDto> Data, int TotalCount)> GetUnitsAsync(
        ListUnitsDto dto,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Units
            .Include(u => u.Property)
            .AsNoTracking();

        query = ApplyFilters(query, dto);

        var totalCount = await query.CountAsync(cancellationToken);

        query = ApplySorting(query, dto.OrderBy, dto.SortDirection);

        var items = await query
            .Skip((dto.PageIndex - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync(cancellationToken);

        return (items.Adapt<IEnumerable<UnitDto>>(), totalCount);
    }

    public async Task<(UnitOperationResult Result, UnitDto? Data)> GetUnitByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return (UnitOperationResult.ValidationFailed, null);
        }

        var unit = await _context.Units
            .Include(u => u.Property)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (unit is null)
        {
            _logger.LogWarning("Unit {UnitId} not found", id);
            return (UnitOperationResult.NotFound, null);
        }

        return (UnitOperationResult.Success, unit.Adapt<UnitDto>());
    }

    public async Task<(UnitOperationResult Result, int Id)> CreateUnitAsync(
        CreateUnitDto dto,
        CancellationToken cancellationToken = default)
    {
        var property = await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == dto.PropertyId, cancellationToken);

        if (property is null)
        {
            _logger.LogWarning("Unit creation failed: Property {PropertyId} does not exist", dto.PropertyId);
            return (UnitOperationResult.PropertyNotFound, 0);
        }

        var normalizedNumber = dto.UnitNumber.Trim();
        var numberExists = await _context.Units
            .AnyAsync(u => u.PropertyId == dto.PropertyId && u.UnitNumber.ToLower() == normalizedNumber.ToLower(), cancellationToken);

        if (numberExists)
        {
            _logger.LogWarning("Unit creation failed: Unit number {UnitNumber} already exists in Property {PropertyId}", dto.UnitNumber, dto.PropertyId);
            return (UnitOperationResult.DuplicateUnitNumber, 0);
        }

        var unit = dto.Adapt<Unit>();
        unit.UnitNumber = normalizedNumber;
        unit.VacantSince = (dto.Status == UnitStatus.Available || dto.Status == UnitStatus.Turnover)
            ? DateTime.UtcNow
            : null;

        await _context.Units.AddAsync(unit, cancellationToken);

        // Update Property TotalUnitsCount
        property.TotalUnitsCount++;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Unit created successfully: {UnitId} ({UnitNumber}) in Property {PropertyId}", unit.Id, unit.UnitNumber, property.Id);

        return (UnitOperationResult.Success, unit.Id);
    }

    public async Task<UnitOperationResult> UpdateUnitAsync(
        UpdateUnitDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto.Id <= 0 || dto.PropertyId <= 0)
        {
            return UnitOperationResult.ValidationFailed;
        }

        var unit = await _context.Units
            .FirstOrDefaultAsync(u => u.Id == dto.Id, cancellationToken);

        if (unit is null)
        {
            _logger.LogWarning("Unit update failed: {UnitId} not found", dto.Id);
            return UnitOperationResult.NotFound;
        }

        var normalizedNumber = dto.UnitNumber.Trim();
        var numberExists = await _context.Units
            .AnyAsync(u => u.PropertyId == dto.PropertyId && u.UnitNumber.ToLower() == normalizedNumber.ToLower() && u.Id != dto.Id, cancellationToken);

        if (numberExists)
        {
            _logger.LogWarning("Unit update failed: Unit number {UnitNumber} already taken in Property {PropertyId}", dto.UnitNumber, dto.PropertyId);
            return UnitOperationResult.DuplicateUnitNumber;
        }

        var oldStatus = unit.Status;

        unit.UnitNumber = normalizedNumber;
        unit.Type = dto.Type;
        unit.Status = dto.Status;
        unit.Floor = dto.Floor;
        unit.SizeSqFt = dto.SizeSqFt;
        unit.Bedrooms = dto.Bedrooms;
        unit.Bathrooms = dto.Bathrooms;
        unit.AskingRent = dto.AskingRent;
        unit.Description = dto.Description?.Trim();
        unit.Amenities = dto.Amenities?.Trim();
        unit.ImageUrl = dto.ImageUrl?.Trim();

        // Adjust VacantSince on status change
        if (oldStatus != dto.Status)
        {
            if (dto.Status == UnitStatus.Available || dto.Status == UnitStatus.Turnover)
            {
                unit.VacantSince ??= DateTime.UtcNow;
            }
            else
            {
                unit.VacantSince = null;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Unit updated successfully: {UnitId}", unit.Id);

        return UnitOperationResult.Success;
    }

    public async Task<UnitOperationResult> DeleteUnitAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return UnitOperationResult.ValidationFailed;
        }

        var unit = await _context.Units
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (unit is null)
        {
            _logger.LogWarning("Unit deletion failed: {UnitId} not found", id);
            return UnitOperationResult.NotFound;
        }

        if (unit.Status == UnitStatus.Occupied)
        {
            _logger.LogWarning("Unit deletion failed: Unit {UnitId} is currently Occupied", id);
            return UnitOperationResult.HasActiveLease;
        }

        unit.Deleted = true;

        var property = await _context.Properties.FirstOrDefaultAsync(p => p.Id == unit.PropertyId, cancellationToken);
        if (property is not null && property.TotalUnitsCount > 0)
        {
            property.TotalUnitsCount--;
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Unit soft-deleted successfully: {UnitId}", id);

        return UnitOperationResult.Success;
    }

    public async Task<UnitOperationResult> UpdateUnitStatusAsync(
        UnitStatusUpdateDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto.UnitId <= 0)
        {
            return UnitOperationResult.ValidationFailed;
        }

        var unit = await _context.Units
            .FirstOrDefaultAsync(u => u.Id == dto.UnitId, cancellationToken);

        if (unit is null)
        {
            _logger.LogWarning("Unit status update failed: {UnitId} not found", dto.UnitId);
            return UnitOperationResult.NotFound;
        }

        if (unit.Status == dto.NewStatus)
        {
            return UnitOperationResult.Success;
        }

        unit.Status = dto.NewStatus;

        if (dto.NewStatus == UnitStatus.Available || dto.NewStatus == UnitStatus.Turnover)
        {
            unit.VacantSince ??= DateTime.UtcNow;
        }
        else
        {
            unit.VacantSince = null;
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Unit status updated: {UnitId} -> {Status}", unit.Id, dto.NewStatus);

        return UnitOperationResult.Success;
    }

    public async Task<(UnitOperationResult Result, UnitDrawerSummaryDto? Data)> GetUnitDrawerSummaryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return (UnitOperationResult.ValidationFailed, null);
        }

        var unit = await _context.Units
            .Include(u => u.Property)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (unit is null)
        {
            _logger.LogWarning("Unit drawer query failed: {UnitId} not found", id);
            return (UnitOperationResult.NotFound, null);
        }

        var daysVacant = (unit.Status == UnitStatus.Available || unit.Status == UnitStatus.Turnover) && unit.VacantSince.HasValue
            ? Math.Max(0, (int)(DateTime.UtcNow - unit.VacantSince.Value).TotalDays)
            : 0;

        var vacancyLoss = daysVacant > 0
            ? Math.Round(daysVacant * (unit.AskingRent / 30.0m), 2)
            : 0m;

        var drawer = new UnitDrawerSummaryDto
        {
            Id = unit.Id,
            PropertyId = unit.PropertyId,
            PropertyName = unit.Property?.Name ?? string.Empty,
            PropertyCode = unit.Property?.Code ?? string.Empty,
            NativeCurrency = unit.Property?.NativeCurrency ?? "USD",
            PropertyAddress = unit.Property?.Address ?? string.Empty,

            UnitNumber = unit.UnitNumber,
            Type = unit.Type,
            Status = unit.Status,
            Floor = unit.Floor,
            SizeSqFt = unit.SizeSqFt,
            Bedrooms = unit.Bedrooms,
            Bathrooms = unit.Bathrooms,
            AskingRent = unit.AskingRent,

            VacantSince = unit.VacantSince,
            DaysVacant = daysVacant,
            CumulativeVacancyLoss = vacancyLoss,

            Description = unit.Description,
            Amenities = unit.Amenities,
            ImageUrl = unit.ImageUrl,

            ActiveLeaseId = null,
            ActiveTenantName = null,
            ActiveLeaseRent = null,
            ActiveLeaseEndDate = null
        };

        return (UnitOperationResult.Success, drawer);
    }

    #endregion

    #region Private Methods

    private static IQueryable<Unit> ApplyFilters(IQueryable<Unit> query, ListUnitsDto dto)
    {
        if (dto.PropertyId.HasValue)
        {
            query = query.Where(u => u.PropertyId == dto.PropertyId.Value);
        }

        if (dto.Status.HasValue)
        {
            query = query.Where(u => u.Status == dto.Status.Value);
        }

        if (dto.Type.HasValue)
        {
            query = query.Where(u => u.Type == dto.Type.Value);
        }

        if (dto.Bedrooms.HasValue)
        {
            query = query.Where(u => u.Bedrooms == dto.Bedrooms.Value);
        }

        if (dto.MinRent.HasValue)
        {
            query = query.Where(u => u.AskingRent >= dto.MinRent.Value);
        }

        if (dto.MaxRent.HasValue)
        {
            query = query.Where(u => u.AskingRent <= dto.MaxRent.Value);
        }

        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var search = dto.SearchTerm.Trim().ToLower();
            query = query.Where(u =>
                u.UnitNumber.ToLower().Contains(search) ||
                (u.Amenities != null && u.Amenities.ToLower().Contains(search)) ||
                (u.Description != null && u.Description.ToLower().Contains(search)));
        }

        return query;
    }

    private static IQueryable<Unit> ApplySorting(
        IQueryable<Unit> query,
        string? orderBy,
        SortingDirection sortDirection)
    {
        var isAsc = sortDirection == SortingDirection.Ascending;

        return (orderBy?.ToLower()) switch
        {
            "unitnumber" => isAsc ? query.OrderBy(u => u.UnitNumber) : query.OrderByDescending(u => u.UnitNumber),
            "rent" or "askingrent" => isAsc ? query.OrderBy(u => u.AskingRent) : query.OrderByDescending(u => u.AskingRent),
            "floor" => isAsc ? query.OrderBy(u => u.Floor) : query.OrderByDescending(u => u.Floor),
            "size" or "sizesqft" => isAsc ? query.OrderBy(u => u.SizeSqFt) : query.OrderByDescending(u => u.SizeSqFt),
            "bedrooms" => isAsc ? query.OrderBy(u => u.Bedrooms) : query.OrderByDescending(u => u.Bedrooms),
            "status" => isAsc ? query.OrderBy(u => u.Status) : query.OrderByDescending(u => u.Status),
            "type" => isAsc ? query.OrderBy(u => u.Type) : query.OrderByDescending(u => u.Type),
            _ => isAsc ? query.OrderBy(u => u.Id) : query.OrderByDescending(u => u.Id)
        };
    }

    #endregion
}
