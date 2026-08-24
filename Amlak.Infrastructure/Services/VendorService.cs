using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;
using Amlak.Application;
using Amlak.Application.DTOs.Vendors;
using Amlak.Application.Interfaces;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class VendorService : IVendorService
{
    private readonly AppDbContext _context;
    private readonly ILogger<VendorService> _logger;

    public VendorService(AppDbContext context, ILogger<VendorService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(IEnumerable<VendorDto> Data, int TotalCount)> GetVendorsAsync(
        ListVendorsDto dto,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Vendors.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var search = dto.SearchTerm.Trim().ToLower();
            query = query.Where(v =>
                v.CompanyName.ToLower().Contains(search) ||
                v.ContactPerson.ToLower().Contains(search) ||
                v.Email.ToLower().Contains(search) ||
                v.PhoneNumber.Contains(search));
        }

        if (dto.Specialty.HasValue)
        {
            query = query.Where(v => v.Specialty == dto.Specialty.Value);
        }

        if (dto.IsActive.HasValue)
        {
            query = query.Where(v => v.IsActive == dto.IsActive.Value);
        }

        if (dto.MinRating.HasValue)
        {
            query = query.Where(v => v.Rating >= dto.MinRating.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = dto.OrderBy?.ToLower() switch
        {
            "rating" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(v => v.Rating)
                : query.OrderBy(v => v.Rating),
            "specialty" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(v => v.Specialty)
                : query.OrderBy(v => v.Specialty),
            "createddate" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(v => v.CreatedDate)
                : query.OrderBy(v => v.CreatedDate),
            _ => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(v => v.CompanyName)
                : query.OrderBy(v => v.CompanyName)
        };

        var items = await query
            .Skip((dto.PageIndex - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ProjectToType<VendorDto>()
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(VendorOperationResult Result, VendorDto? Data)> GetVendorByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var vendor = await _context.Vendors
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

        if (vendor == null)
        {
            return (VendorOperationResult.NotFound, null);
        }

        return (VendorOperationResult.Success, vendor.Adapt<VendorDto>());
    }

    public async Task<(VendorOperationResult Result, int Id)> CreateVendorAsync(
        CreateVendorDto dto,
        CancellationToken cancellationToken = default)
    {
        var emailExists = await _context.Vendors
            .AnyAsync(v => v.Email.ToLower() == dto.Email.Trim().ToLower(), cancellationToken);

        if (emailExists)
        {
            return (VendorOperationResult.DuplicateEmail, 0);
        }

        var vendor = dto.Adapt<Vendor>();
        vendor.Email = dto.Email.Trim().ToLower();

        await _context.Vendors.AddAsync(vendor, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created new vendor {CompanyName} with ID {VendorId}", vendor.CompanyName, vendor.Id);

        return (VendorOperationResult.Success, vendor.Id);
    }

    public async Task<VendorOperationResult> UpdateVendorAsync(
        int id,
        UpdateVendorDto dto,
        CancellationToken cancellationToken = default)
    {
        var vendor = await _context.Vendors
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

        if (vendor == null)
        {
            return VendorOperationResult.NotFound;
        }

        var emailExists = await _context.Vendors
            .AnyAsync(v => v.Id != id && v.Email.ToLower() == dto.Email.Trim().ToLower(), cancellationToken);

        if (emailExists)
        {
            return VendorOperationResult.DuplicateEmail;
        }

        dto.Adapt(vendor);
        vendor.Email = dto.Email.Trim().ToLower();

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated vendor {CompanyName} with ID {VendorId}", vendor.CompanyName, vendor.Id);

        return VendorOperationResult.Success;
    }

    public async Task<VendorOperationResult> DeleteVendorAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var vendor = await _context.Vendors
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

        if (vendor == null)
        {
            return VendorOperationResult.NotFound;
        }

        _context.Vendors.Remove(vendor);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted vendor with ID {VendorId}", id);

        return VendorOperationResult.Success;
    }
}
