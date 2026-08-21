using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Properties;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class PropertyServiceTests
{
    private readonly ILogger<PropertyService> _logger = Substitute.For<ILogger<PropertyService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public PropertyServiceTests()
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
    public async Task CreateProperty_ValidData_ShouldReturnSuccessWithId()
    {
        using var context = CreateDbContext();
        var service = new PropertyService(context, _logger);

        var dto = new CreatePropertyDto
        {
            Name = "Sunset Heights",
            Code = "SUNSET-01",
            Type = PropertyType.ResidentialApartments,
            NativeCurrency = "AED",
            Address = "Dubai Marina 123",
            City = "Dubai",
            Country = "United Arab Emirates"
        };

        var (result, id) = await service.CreatePropertyAsync(dto);

        result.Should().Be(PropertyOperationResult.Success);
        id.Should().BeGreaterThan(0);

        var created = await context.Properties.FindAsync(id);
        created.Should().NotBeNull();
        created!.Name.Should().Be("Sunset Heights");
        created.Code.Should().Be("SUNSET-01");
    }

    [Fact]
    public async Task CreateProperty_DuplicateCode_ShouldReturnDuplicateCode()
    {
        using var context = CreateDbContext();
        context.Properties.Add(new Property
        {
            Name = "Existing",
            Code = "DUPLICATE-01",
            Address = "Addr",
            City = "City",
            Country = "Country"
        });
        await context.SaveChangesAsync();

        var service = new PropertyService(context, _logger);

        var dto = new CreatePropertyDto
        {
            Name = "New Property",
            Code = "duplicate-01",
            Address = "Addr2",
            City = "City2",
            Country = "Country2"
        };

        var (result, id) = await service.CreatePropertyAsync(dto);

        result.Should().Be(PropertyOperationResult.DuplicateCode);
        id.Should().Be(0);
    }

    [Fact]
    public async Task GetPropertyById_ExistingId_ShouldReturnProperty()
    {
        using var context = CreateDbContext();
        var prop = new Property
        {
            Name = "Mayfair Court",
            Code = "MAYFAIR-01",
            Type = PropertyType.ResidentialApartments,
            Address = "10 London Rd",
            City = "London",
            Country = "United Kingdom",
            NativeCurrency = "GBP"
        };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var service = new PropertyService(context, _logger);

        var (result, data) = await service.GetPropertyByIdAsync(prop.Id);

        result.Should().Be(PropertyOperationResult.Success);
        data.Should().NotBeNull();
        data!.Name.Should().Be("Mayfair Court");
        data.Code.Should().Be("MAYFAIR-01");
    }

    [Fact]
    public async Task GetPropertyById_NonExistingId_ShouldReturnNotFound()
    {
        using var context = CreateDbContext();
        var service = new PropertyService(context, _logger);

        var (result, data) = await service.GetPropertyByIdAsync(999);

        result.Should().Be(PropertyOperationResult.NotFound);
        data.Should().BeNull();
    }

    [Fact]
    public async Task UpdateProperty_ValidData_ShouldUpdateAndReturnSuccess()
    {
        using var context = CreateDbContext();
        var prop = new Property
        {
            Name = "Old Name",
            Code = "CODE-OLD",
            Address = "Old Address",
            City = "Old City",
            Country = "Old Country"
        };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var service = new PropertyService(context, _logger);

        var updateDto = new UpdatePropertyDto
        {
            Id = prop.Id,
            Name = "Updated Name",
            Code = "CODE-NEW",
            Type = PropertyType.CommercialRetail,
            Address = "New Address",
            City = "New City",
            Country = "New Country",
            NativeCurrency = "USD"
        };

        var result = await service.UpdatePropertyAsync(updateDto);

        result.Should().Be(PropertyOperationResult.Success);

        var updated = await context.Properties.FindAsync(prop.Id);
        updated!.Name.Should().Be("Updated Name");
        updated.Code.Should().Be("CODE-NEW");
        updated.Type.Should().Be(PropertyType.CommercialRetail);
    }

    [Fact]
    public async Task DeleteProperty_ExistingId_ShouldSoftDelete()
    {
        using var context = CreateDbContext();
        var prop = new Property
        {
            Name = "To Delete",
            Code = "DEL-01",
            Address = "Addr",
            City = "City",
            Country = "Country"
        };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var service = new PropertyService(context, _logger);

        var result = await service.DeletePropertyAsync(prop.Id);

        result.Should().Be(PropertyOperationResult.Success);

        // Global query filter should exclude soft deleted
        var active = await context.Properties.FirstOrDefaultAsync(p => p.Id == prop.Id);
        active.Should().BeNull();

        // Direct check without query filter
        var deleted = await context.Properties.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == prop.Id);
        deleted.Should().NotBeNull();
        deleted!.Deleted.Should().BeTrue();
    }

    [Fact]
    public async Task GetProperties_WithFilterAndPagination_ShouldReturnCorrectData()
    {
        using var context = CreateDbContext();
        context.Properties.AddRange(
            new Property { Name = "Alpha Villa", Code = "ALPHA", City = "Dubai", Country = "UAE", Address = "A1" },
            new Property { Name = "Beta Plaza", Code = "BETA", City = "London", Country = "UK", Address = "B1" },
            new Property { Name = "Gamma Court", Code = "GAMMA", City = "Dubai", Country = "UAE", Address = "G1" }
        );
        await context.SaveChangesAsync();

        var service = new PropertyService(context, _logger);

        var dto = new ListPropertiesDto
        {
            City = "Dubai",
            PageIndex = 1,
            PageSize = 10
        };

        var (data, totalCount) = await service.GetPropertiesAsync(dto);

        totalCount.Should().Be(2);
        data.Should().HaveCount(2);
        data.Should().OnlyContain(p => p.City == "Dubai");
    }
}
