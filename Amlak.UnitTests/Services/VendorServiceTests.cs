using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Vendors;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class VendorServiceTests
{
    private readonly ILogger<VendorService> _logger = Substitute.For<ILogger<VendorService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public VendorServiceTests()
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
    public async Task CreateVendor_ValidData_ShouldCreateVendorSuccessfully()
    {
        using var context = CreateDbContext();
        var service = new VendorService(context, _logger);

        var dto = new CreateVendorDto
        {
            CompanyName = "Apex Plumbing Services",
            ContactPerson = "John Miller",
            Email = "john@apexplumbing.com",
            PhoneNumber = "+1-555-0199",
            Specialty = VendorSpecialty.Plumbing,
            Rating = 4.8m,
            IsActive = true,
            Address = "100 Industrial Way, Dubai",
            TaxNumber = "TRN-998877",
            Notes = "Emergency response contractor"
        };

        var (result, vendorId) = await service.CreateVendorAsync(dto);

        result.Should().Be(VendorOperationResult.Success);
        vendorId.Should().BeGreaterThan(0);

        var created = await context.Vendors.FindAsync(vendorId);
        created.Should().NotBeNull();
        created!.CompanyName.Should().Be("Apex Plumbing Services");
        created.Specialty.Should().Be(VendorSpecialty.Plumbing);
        created.Rating.Should().Be(4.8m);
    }

    [Fact]
    public async Task CreateVendor_DuplicateEmail_ShouldReturnDuplicateEmail()
    {
        using var context = CreateDbContext();
        var service = new VendorService(context, _logger);

        context.Vendors.Add(new Vendor
        {
            CompanyName = "Apex Plumbing Services",
            ContactPerson = "John Miller",
            Email = "john@apexplumbing.com",
            PhoneNumber = "+1-555-0199",
            Specialty = VendorSpecialty.Plumbing
        });
        await context.SaveChangesAsync();

        var dto = new CreateVendorDto
        {
            CompanyName = "Another Apex",
            ContactPerson = "Jack Miller",
            Email = "JOHN@apexplumbing.com",
            PhoneNumber = "+1-555-0200",
            Specialty = VendorSpecialty.Plumbing
        };

        var (result, vendorId) = await service.CreateVendorAsync(dto);

        result.Should().Be(VendorOperationResult.DuplicateEmail);
        vendorId.Should().Be(0);
    }

    [Fact]
    public async Task GetVendors_WithFilters_ShouldReturnFilteredResults()
    {
        using var context = CreateDbContext();
        var service = new VendorService(context, _logger);

        context.Vendors.AddRange(
            new Vendor
            {
                CompanyName = "Apex Plumbing",
                ContactPerson = "John Miller",
                Email = "john@apex.com",
                PhoneNumber = "+1-111",
                Specialty = VendorSpecialty.Plumbing,
                Rating = 4.8m,
                IsActive = true
            },
            new Vendor
            {
                CompanyName = "Volt Masters",
                ContactPerson = "David Sparks",
                Email = "david@volt.com",
                PhoneNumber = "+1-222",
                Specialty = VendorSpecialty.Electrical,
                Rating = 4.9m,
                IsActive = true
            },
            new Vendor
            {
                CompanyName = "Inactive Painter",
                ContactPerson = "Bob Ross",
                Email = "bob@paint.com",
                PhoneNumber = "+1-333",
                Specialty = VendorSpecialty.Painting,
                Rating = 3.5m,
                IsActive = false
            }
        );
        await context.SaveChangesAsync();

        // Filter by Specialty
        var (plumbingList, count1) = await service.GetVendorsAsync(new ListVendorsDto
        {
            PageIndex = 1,
            PageSize = 10,
            Specialty = VendorSpecialty.Plumbing
        });
        count1.Should().Be(1);
        plumbingList.First().CompanyName.Should().Be("Apex Plumbing");

        // Filter by IsActive = true and MinRating = 4.5
        var (highRatedActive, count2) = await service.GetVendorsAsync(new ListVendorsDto
        {
            PageIndex = 1,
            PageSize = 10,
            IsActive = true,
            MinRating = 4.5m
        });
        count2.Should().Be(2);

        // Search query
        var (searchResults, count3) = await service.GetVendorsAsync(new ListVendorsDto
        {
            PageIndex = 1,
            PageSize = 10,
            SearchTerm = "sparks"
        });
        count3.Should().Be(1);
        searchResults.First().CompanyName.Should().Be("Volt Masters");
    }

    [Fact]
    public async Task GetVendorById_ExistingId_ShouldReturnSuccessWithDto()
    {
        using var context = CreateDbContext();
        var service = new VendorService(context, _logger);

        var vendor = new Vendor
        {
            CompanyName = "Arctic Air Solutions",
            ContactPerson = "Sarah Freeze",
            Email = "sarah@arcticair.com",
            PhoneNumber = "+1-444",
            Specialty = VendorSpecialty.HVAC,
            Rating = 4.7m,
            IsActive = true
        };
        context.Vendors.Add(vendor);
        await context.SaveChangesAsync();

        var (result, data) = await service.GetVendorByIdAsync(vendor.Id);

        result.Should().Be(VendorOperationResult.Success);
        data.Should().NotBeNull();
        data!.CompanyName.Should().Be("Arctic Air Solutions");
        data.SpecialtyName.Should().Be("HVAC");
    }

    [Fact]
    public async Task GetVendorById_NonExistingId_ShouldReturnNotFound()
    {
        using var context = CreateDbContext();
        var service = new VendorService(context, _logger);

        var (result, data) = await service.GetVendorByIdAsync(999);

        result.Should().Be(VendorOperationResult.NotFound);
        data.Should().BeNull();
    }

    [Fact]
    public async Task UpdateVendor_ValidData_ShouldUpdateSuccessfully()
    {
        using var context = CreateDbContext();
        var service = new VendorService(context, _logger);

        var vendor = new Vendor
        {
            CompanyName = "Apex Plumbing",
            ContactPerson = "John Miller",
            Email = "john@apex.com",
            PhoneNumber = "+1-111",
            Specialty = VendorSpecialty.Plumbing,
            Rating = 4.5m
        };
        context.Vendors.Add(vendor);
        await context.SaveChangesAsync();

        var updateDto = new UpdateVendorDto
        {
            CompanyName = "Apex Plumbing Group",
            ContactPerson = "John Miller",
            Email = "john.miller@apexgroup.com",
            PhoneNumber = "+1-111-9999",
            Specialty = VendorSpecialty.Plumbing,
            Rating = 4.9m,
            IsActive = true
        };

        var result = await service.UpdateVendorAsync(vendor.Id, updateDto);

        result.Should().Be(VendorOperationResult.Success);

        var updated = await context.Vendors.FindAsync(vendor.Id);
        updated!.CompanyName.Should().Be("Apex Plumbing Group");
        updated.Email.Should().Be("john.miller@apexgroup.com");
        updated.Rating.Should().Be(4.9m);
    }

    [Fact]
    public async Task DeleteVendor_ExistingId_ShouldSoftDelete()
    {
        using var context = CreateDbContext();
        var service = new VendorService(context, _logger);

        var vendor = new Vendor
        {
            CompanyName = "To Delete Vendor",
            ContactPerson = "Dan",
            Email = "dan@delete.com",
            PhoneNumber = "+123",
            Specialty = VendorSpecialty.Cleaning
        };
        context.Vendors.Add(vendor);
        await context.SaveChangesAsync();

        var result = await service.DeleteVendorAsync(vendor.Id);

        result.Should().Be(VendorOperationResult.Success);

        // Soft deleted entity should not appear in default query
        var fromDb = await context.Vendors.FirstOrDefaultAsync(v => v.Id == vendor.Id);
        fromDb.Should().BeNull();

        // But exists when ignoring query filters
        var rawFromDb = await context.Vendors.IgnoreQueryFilters().FirstOrDefaultAsync(v => v.Id == vendor.Id);
        rawFromDb.Should().NotBeNull();
        rawFromDb!.Deleted.Should().BeTrue();
    }
}
