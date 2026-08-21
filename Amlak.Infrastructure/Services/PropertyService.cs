using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Application;
using Amlak.Application.DTOs.Properties;
using Amlak.Application.Interfaces;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class PropertyService : IPropertyService
{
    #region Fields

    private readonly AppDbContext _context;
    private readonly ILogger<PropertyService> _logger;

    #endregion

    #region Constructors

    public PropertyService(AppDbContext context, ILogger<PropertyService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #endregion

    #region Public Methods

    public async Task<(IEnumerable<PropertyDto> Data, int TotalCount)> GetPropertiesAsync(
        ListPropertiesDto dto,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Properties
            .AsNoTracking();

        query = ApplyFilters(query, dto);

        var totalCount = await query.CountAsync(cancellationToken);

        query = ApplySorting(query, dto.OrderBy, dto.SortDirection);

        var items = await query
            .Skip((dto.PageIndex - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync(cancellationToken);

        return (items.Adapt<IEnumerable<PropertyDto>>(), totalCount);
    }

    public async Task<(PropertyOperationResult Result, PropertyDto? Data)> GetPropertyByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return (PropertyOperationResult.ValidationFailed, null);
        }

        var property = await _context.Properties
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (property is null)
        {
            _logger.LogWarning("Property {PropertyId} not found", id);
            return (PropertyOperationResult.NotFound, null);
        }

        return (PropertyOperationResult.Success, property.Adapt<PropertyDto>());
    }

    public async Task<(PropertyOperationResult Result, int Id)> CreatePropertyAsync(
        CreatePropertyDto dto,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = dto.Code.Trim().ToUpperInvariant();
        var codeExists = await _context.Properties
            .AnyAsync(p => p.Code.ToUpper() == normalizedCode, cancellationToken);

        if (codeExists)
        {
            _logger.LogWarning("Property creation failed: Code {PropertyCode} already exists", dto.Code);
            return (PropertyOperationResult.DuplicateCode, 0);
        }

        var property = dto.Adapt<Property>();
        property.Code = normalizedCode;
        property.Name = dto.Name.Trim();
        property.Address = dto.Address.Trim();
        property.City = dto.City.Trim();
        property.Country = dto.Country.Trim();
        property.NativeCurrency = dto.NativeCurrency.Trim().ToUpperInvariant();
        property.TotalUnitsCount = 0;

        await _context.Properties.AddAsync(property, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Property created successfully: {PropertyId} ({PropertyName})", property.Id, property.Name);

        return (PropertyOperationResult.Success, property.Id);
    }

    public async Task<PropertyOperationResult> UpdatePropertyAsync(
        UpdatePropertyDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto.Id <= 0)
        {
            return PropertyOperationResult.ValidationFailed;
        }

        var property = await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == dto.Id, cancellationToken);

        if (property is null)
        {
            _logger.LogWarning("Property update failed: {PropertyId} not found", dto.Id);
            return PropertyOperationResult.NotFound;
        }

        var normalizedCode = dto.Code.Trim().ToUpperInvariant();
        var codeExists = await _context.Properties
            .AnyAsync(p => p.Code.ToUpper() == normalizedCode && p.Id != dto.Id, cancellationToken);

        if (codeExists)
        {
            _logger.LogWarning("Property update failed: Code {PropertyCode} already taken by another property", dto.Code);
            return PropertyOperationResult.DuplicateCode;
        }

        property.Name = dto.Name.Trim();
        property.Code = normalizedCode;
        property.Type = dto.Type;
        property.NativeCurrency = dto.NativeCurrency.Trim().ToUpperInvariant();
        property.Address = dto.Address.Trim();
        property.City = dto.City.Trim();
        property.Country = dto.Country.Trim();
        property.PostalCode = dto.PostalCode?.Trim();
        property.Description = dto.Description?.Trim();
        property.ImageUrl = dto.ImageUrl?.Trim();

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Property updated successfully: {PropertyId}", property.Id);

        return PropertyOperationResult.Success;
    }

    public async Task<PropertyOperationResult> DeletePropertyAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return PropertyOperationResult.ValidationFailed;
        }

        var property = await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (property is null)
        {
            _logger.LogWarning("Property deletion failed: {PropertyId} not found", id);
            return PropertyOperationResult.NotFound;
        }

        property.Deleted = true;
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Property soft-deleted successfully: {PropertyId}", id);
        return PropertyOperationResult.Success;
    }

    public async Task<(PropertyOperationResult Result, PropertySummaryDto? Data)> GetPropertySummaryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return (PropertyOperationResult.ValidationFailed, null);
        }

        var property = await _context.Properties
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (property is null)
        {
            _logger.LogWarning("Property summary query failed: {PropertyId} not found", id);
            return (PropertyOperationResult.NotFound, null);
        }

        var summary = new PropertySummaryDto
        {
            Id = property.Id,
            Name = property.Name,
            Code = property.Code,
            Type = property.Type,
            NativeCurrency = property.NativeCurrency,
            Address = property.Address,
            City = property.City,
            Country = property.Country,
            TotalUnits = property.TotalUnitsCount,
            OccupiedUnits = 0,
            VacantUnits = property.TotalUnitsCount,
            TurnoverUnits = 0,
            OccupancyRate = 0.0,
            TotalAskingRent = 0m,
            ActiveLeasesCount = 0
        };

        return (PropertyOperationResult.Success, summary);
    }

    #endregion

    #region Private Methods

    private static IQueryable<Property> ApplyFilters(IQueryable<Property> query, ListPropertiesDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var search = dto.SearchTerm.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(search) ||
                p.Code.ToLower().Contains(search) ||
                p.City.ToLower().Contains(search) ||
                p.Address.ToLower().Contains(search));
        }

        if (dto.Type.HasValue)
        {
            query = query.Where(p => p.Type == dto.Type.Value);
        }

        if (!string.IsNullOrWhiteSpace(dto.City))
        {
            var city = dto.City.Trim().ToLower();
            query = query.Where(p => p.City.ToLower() == city);
        }

        if (!string.IsNullOrWhiteSpace(dto.Country))
        {
            var country = dto.Country.Trim().ToLower();
            query = query.Where(p => p.Country.ToLower() == country);
        }

        return query;
    }

    private static IQueryable<Property> ApplySorting(
        IQueryable<Property> query,
        string? orderBy,
        SortingDirection sortDirection)
    {
        var isAsc = sortDirection == SortingDirection.Ascending;

        return (orderBy?.ToLower()) switch
        {
            "name" => isAsc ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
            "code" => isAsc ? query.OrderBy(p => p.Code) : query.OrderByDescending(p => p.Code),
            "city" => isAsc ? query.OrderBy(p => p.City) : query.OrderByDescending(p => p.City),
            "country" => isAsc ? query.OrderBy(p => p.Country) : query.OrderByDescending(p => p.Country),
            "type" => isAsc ? query.OrderBy(p => p.Type) : query.OrderByDescending(p => p.Type),
            "units" or "totalunits" => isAsc ? query.OrderBy(p => p.TotalUnitsCount) : query.OrderByDescending(p => p.TotalUnitsCount),
            _ => isAsc ? query.OrderBy(p => p.Id) : query.OrderByDescending(p => p.Id)
        };
    }

    #endregion
}
