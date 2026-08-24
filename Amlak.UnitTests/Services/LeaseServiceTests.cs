using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Leases;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class LeaseServiceTests
{
    private readonly ILogger<LeaseService> _logger = Substitute.For<ILogger<LeaseService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public LeaseServiceTests()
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

    private async Task<(Property property, Unit unit, Tenant tenant)> SeedBaseEntitiesAsync(AppDbContext context)
    {
        var property = new Property
        {
            Name = "Marina Heights",
            Code = "MH01",
            Address = "Dubai Marina",
            City = "Dubai",
            Country = "UAE",
            NativeCurrency = "AED",
            TotalUnitsCount = 1
        };
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var unit = new Unit
        {
            PropertyId = property.Id,
            UnitNumber = "101",
            Status = UnitStatus.Available,
            AskingRent = 5000,
            VacantSince = DateTime.UtcNow.AddDays(-30)
        };
        context.Units.Add(unit);

        var tenant = new Tenant
        {
            FirstName = "Omar",
            LastName = "Khalil",
            Email = "omar@example.com",
            PhoneNumber = "+971500000000",
            NationalId = "784-1990-1111111-1"
        };
        context.Tenants.Add(tenant);

        await context.SaveChangesAsync();
        return (property, unit, tenant);
    }

    [Fact]
    public async Task CreateLease_ValidData_ShouldCreateLeaseAndSetUnitToOccupied()
    {
        using var context = CreateDbContext();
        var (_, unit, tenant) = await SeedBaseEntitiesAsync(context);
        var service = new LeaseService(context, _logger);

        var dto = new CreateLeaseDto
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            MonthlyRent = 5000,
            SecurityDeposit = 5000,
            PaymentDueDay = 1,
            Status = LeaseStatus.Active
        };

        var (result, leaseId) = await service.CreateLeaseAsync(dto);

        result.Should().Be(LeaseOperationResult.Success);
        leaseId.Should().BeGreaterThan(0);

        var createdLease = await context.Leases.FindAsync(leaseId);
        createdLease.Should().NotBeNull();
        createdLease!.MonthlyRent.Should().Be(5000);

        var updatedUnit = await context.Units.FindAsync(unit.Id);
        updatedUnit!.Status.Should().Be(UnitStatus.Occupied);
        updatedUnit.VacantSince.Should().BeNull();
    }

    [Fact]
    public async Task CreateLease_NonExistentUnit_ShouldReturnUnitNotFound()
    {
        using var context = CreateDbContext();
        var (_, _, tenant) = await SeedBaseEntitiesAsync(context);
        var service = new LeaseService(context, _logger);

        var dto = new CreateLeaseDto
        {
            UnitId = 9999,
            TenantId = tenant.Id,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddYears(1),
            MonthlyRent = 5000
        };

        var (result, leaseId) = await service.CreateLeaseAsync(dto);

        result.Should().Be(LeaseOperationResult.UnitNotFound);
        leaseId.Should().Be(0);
    }

    [Fact]
    public async Task CreateLease_NonExistentTenant_ShouldReturnTenantNotFound()
    {
        using var context = CreateDbContext();
        var (_, unit, _) = await SeedBaseEntitiesAsync(context);
        var service = new LeaseService(context, _logger);

        var dto = new CreateLeaseDto
        {
            UnitId = unit.Id,
            TenantId = 9999,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddYears(1),
            MonthlyRent = 5000
        };

        var (result, leaseId) = await service.CreateLeaseAsync(dto);

        result.Should().Be(LeaseOperationResult.TenantNotFound);
        leaseId.Should().Be(0);
    }

    [Fact]
    public async Task CreateLease_OverlappingActiveLease_ShouldReturnOverlappingLease()
    {
        using var context = CreateDbContext();
        var (_, unit, tenant) = await SeedBaseEntitiesAsync(context);

        // Seed an existing active lease: 2026-01-01 to 2026-12-31
        context.Leases.Add(new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            MonthlyRent = 5000,
            Status = LeaseStatus.Active
        });
        await context.SaveChangesAsync();

        var service = new LeaseService(context, _logger);

        // Attempt overlapping lease: 2026-06-01 to 2027-05-31
        var overlappingDto = new CreateLeaseDto
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 6, 1),
            EndDate = new DateTime(2027, 5, 31),
            MonthlyRent = 5500,
            Status = LeaseStatus.Active
        };

        var (result, leaseId) = await service.CreateLeaseAsync(overlappingDto);

        result.Should().Be(LeaseOperationResult.OverlappingLease);
        leaseId.Should().Be(0);
    }

    [Fact]
    public async Task GetLeaseById_ExistingId_ShouldReturnLeaseDtoWithDetails()
    {
        using var context = CreateDbContext();
        var (property, unit, tenant) = await SeedBaseEntitiesAsync(context);

        var lease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            MonthlyRent = 4500,
            Status = LeaseStatus.Active
        };
        context.Leases.Add(lease);
        await context.SaveChangesAsync();

        var service = new LeaseService(context, _logger);

        var (result, data) = await service.GetLeaseByIdAsync(lease.Id);

        result.Should().Be(LeaseOperationResult.Success);
        data.Should().NotBeNull();
        data!.UnitNumber.Should().Be("101");
        data.PropertyName.Should().Be("Marina Heights");
        data.TenantName.Should().Be("Omar Khalil");
        data.MonthlyRent.Should().Be(4500);
    }

    [Fact]
    public async Task GetLeaseById_NonExistentId_ShouldReturnNotFound()
    {
        using var context = CreateDbContext();
        var service = new LeaseService(context, _logger);

        var (result, data) = await service.GetLeaseByIdAsync(999);

        result.Should().Be(LeaseOperationResult.NotFound);
        data.Should().BeNull();
    }

    [Fact]
    public async Task UpdateLease_ValidData_ShouldUpdateSuccessfully()
    {
        using var context = CreateDbContext();
        var (_, unit, tenant) = await SeedBaseEntitiesAsync(context);

        var lease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            MonthlyRent = 4000,
            Status = LeaseStatus.Draft
        };
        context.Leases.Add(lease);
        await context.SaveChangesAsync();

        var service = new LeaseService(context, _logger);

        var updateDto = new UpdateLeaseDto
        {
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            MonthlyRent = 4500,
            SecurityDeposit = 4500,
            PaymentDueDay = 5,
            Status = LeaseStatus.Active,
            Notes = "Updated lease terms"
        };

        var result = await service.UpdateLeaseAsync(lease.Id, updateDto);

        result.Should().Be(LeaseOperationResult.Success);

        var updated = await context.Leases.FindAsync(lease.Id);
        updated!.MonthlyRent.Should().Be(4500);
        updated.Status.Should().Be(LeaseStatus.Active);
    }

    [Fact]
    public async Task TerminateLease_ActiveLease_ShouldSetStatusTerminatedAndUnitTurnover()
    {
        using var context = CreateDbContext();
        var (_, unit, tenant) = await SeedBaseEntitiesAsync(context);

        var lease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            MonthlyRent = 5000,
            Status = LeaseStatus.Active
        };
        context.Leases.Add(lease);
        unit.Status = UnitStatus.Occupied;
        await context.SaveChangesAsync();

        var service = new LeaseService(context, _logger);

        var terminationDate = DateTime.UtcNow;
        var terminateDto = new TerminateLeaseDto
        {
            TerminationDate = terminationDate,
            ResultingUnitStatus = UnitStatus.Turnover,
            Reason = "Tenant purchased a home"
        };

        var result = await service.TerminateLeaseAsync(lease.Id, terminateDto);

        result.Should().Be(LeaseOperationResult.Success);

        var terminatedLease = await context.Leases.FindAsync(lease.Id);
        terminatedLease!.Status.Should().Be(LeaseStatus.Terminated);
        terminatedLease.Notes.Should().Contain("Tenant purchased a home");

        var updatedUnit = await context.Units.FindAsync(unit.Id);
        updatedUnit!.Status.Should().Be(UnitStatus.Turnover);
        updatedUnit.VacantSince.Should().Be(terminationDate);
    }

    [Fact]
    public async Task TerminateLease_AlreadyTerminated_ShouldReturnInvalidStatusTransition()
    {
        using var context = CreateDbContext();
        var (_, unit, tenant) = await SeedBaseEntitiesAsync(context);

        var lease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            MonthlyRent = 5000,
            Status = LeaseStatus.Terminated
        };
        context.Leases.Add(lease);
        await context.SaveChangesAsync();

        var service = new LeaseService(context, _logger);

        var result = await service.TerminateLeaseAsync(lease.Id, new TerminateLeaseDto());

        result.Should().Be(LeaseOperationResult.InvalidStatusTransition);
    }
}
