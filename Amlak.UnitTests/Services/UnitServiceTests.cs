using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Units;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class UnitServiceTests
{
    private readonly ILogger<UnitService> _logger = Substitute.For<ILogger<UnitService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public UnitServiceTests()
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
    public async Task CreateUnit_ValidData_ShouldCreateUnitAndIncrementPropertyUnitCount()
    {
        using var context = CreateDbContext();
        var property = new Property
        {
            Name = "Sunset Heights",
            Code = "SUNSET-01",
            TotalUnitsCount = 0,
            Address = "Dubai",
            City = "Dubai",
            Country = "UAE"
        };
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var service = new UnitService(context, _logger);

        var dto = new CreateUnitDto
        {
            PropertyId = property.Id,
            UnitNumber = "101",
            Type = UnitType.TwoBedroom,
            Status = UnitStatus.Available,
            AskingRent = 1500m
        };

        var (result, unitId) = await service.CreateUnitAsync(dto);

        result.Should().Be(UnitOperationResult.Success);
        unitId.Should().BeGreaterThan(0);

        var created = await context.Units.FindAsync(unitId);
        created.Should().NotBeNull();
        created!.UnitNumber.Should().Be("101");
        created.VacantSince.Should().NotBeNull();

        var updatedProperty = await context.Properties.FindAsync(property.Id);
        updatedProperty!.TotalUnitsCount.Should().Be(1);
    }

    [Fact]
    public async Task CreateUnit_DuplicateUnitNumberInSameProperty_ShouldReturnDuplicateUnitNumber()
    {
        using var context = CreateDbContext();
        var property = new Property { Name = "Prop", Code = "PROP", Address = "A", City = "C", Country = "CT" };
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        context.Units.Add(new Unit
        {
            PropertyId = property.Id,
            UnitNumber = "101",
            AskingRent = 1000m
        });
        await context.SaveChangesAsync();

        var service = new UnitService(context, _logger);

        var dto = new CreateUnitDto
        {
            PropertyId = property.Id,
            UnitNumber = "101",
            AskingRent = 1200m
        };

        var (result, id) = await service.CreateUnitAsync(dto);

        result.Should().Be(UnitOperationResult.DuplicateUnitNumber);
        id.Should().Be(0);
    }

    [Fact]
    public async Task GetUnitById_ExistingId_ShouldReturnUnitWithCalculatedFields()
    {
        using var context = CreateDbContext();
        var property = new Property { Name = "Prop", Code = "PROP", Address = "A", City = "C", Country = "CT", NativeCurrency = "AED" };
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var unit = new Unit
        {
            PropertyId = property.Id,
            UnitNumber = "204",
            Type = UnitType.OneBedroom,
            Status = UnitStatus.Available,
            AskingRent = 900m,
            VacantSince = DateTime.UtcNow.AddDays(-10)
        };
        context.Units.Add(unit);
        await context.SaveChangesAsync();

        var service = new UnitService(context, _logger);

        var (result, data) = await service.GetUnitByIdAsync(unit.Id);

        result.Should().Be(UnitOperationResult.Success);
        data.Should().NotBeNull();
        data!.UnitNumber.Should().Be("204");
        data.PropertyName.Should().Be("Prop");
        data.NativeCurrency.Should().Be("AED");
        data.DaysVacant.Should().BeGreaterThanOrEqualTo(9);
        data.CumulativeVacancyLoss.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task UpdateUnitStatus_ToOccupied_ShouldClearVacantSince()
    {
        using var context = CreateDbContext();
        var property = new Property { Name = "Prop", Code = "PROP", Address = "A", City = "C", Country = "CT" };
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var unit = new Unit
        {
            PropertyId = property.Id,
            UnitNumber = "301",
            Status = UnitStatus.Available,
            AskingRent = 1200m,
            VacantSince = DateTime.UtcNow.AddDays(-15)
        };
        context.Units.Add(unit);
        await context.SaveChangesAsync();

        var service = new UnitService(context, _logger);

        var updateDto = new UnitStatusUpdateDto
        {
            UnitId = unit.Id,
            NewStatus = UnitStatus.Occupied
        };

        var result = await service.UpdateUnitStatusAsync(updateDto);

        result.Should().Be(UnitOperationResult.Success);

        var updated = await context.Units.FindAsync(unit.Id);
        updated!.Status.Should().Be(UnitStatus.Occupied);
        updated.VacantSince.Should().BeNull();
    }

    [Fact]
    public async Task DeleteUnit_OccupiedUnit_ShouldReturnHasActiveLease()
    {
        using var context = CreateDbContext();
        var property = new Property { Name = "Prop", Code = "PROP", Address = "A", City = "C", Country = "CT" };
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var unit = new Unit
        {
            PropertyId = property.Id,
            UnitNumber = "401",
            Status = UnitStatus.Occupied,
            AskingRent = 1500m
        };
        context.Units.Add(unit);
        await context.SaveChangesAsync();

        var service = new UnitService(context, _logger);

        var result = await service.DeleteUnitAsync(unit.Id);

        result.Should().Be(UnitOperationResult.HasActiveLease);
    }

    [Fact]
    public async Task DeleteUnit_AvailableUnit_ShouldSoftDeleteAndDecrementCount()
    {
        using var context = CreateDbContext();
        var property = new Property { Name = "Prop", Code = "PROP", TotalUnitsCount = 5, Address = "A", City = "C", Country = "CT" };
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var unit = new Unit
        {
            PropertyId = property.Id,
            UnitNumber = "501",
            Status = UnitStatus.Available,
            AskingRent = 1500m
        };
        context.Units.Add(unit);
        await context.SaveChangesAsync();

        var service = new UnitService(context, _logger);

        var result = await service.DeleteUnitAsync(unit.Id);

        result.Should().Be(UnitOperationResult.Success);

        var active = await context.Units.FirstOrDefaultAsync(u => u.Id == unit.Id);
        active.Should().BeNull();

        var updatedProp = await context.Properties.FindAsync(property.Id);
        updatedProp!.TotalUnitsCount.Should().Be(4);
    }
}
