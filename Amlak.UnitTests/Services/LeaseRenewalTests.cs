using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Leases;
using Amlak.Application.Interfaces;
using Amlak.Application.Validators.Leases;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class LeaseRenewalTests
{
    private readonly ILogger<LeaseService> _logger = Substitute.For<ILogger<LeaseService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();
    private readonly RenewLeaseDtoValidator _renewValidator = new();

    public LeaseRenewalTests()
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

    private async Task<(Property property, Unit unit, Tenant tenant, Lease lease)> SeedActiveLeaseAsync(AppDbContext context)
    {
        var property = new Property
        {
            Name = "Mayfair Court",
            Code = "MC01",
            Address = "15 Mayfair Street",
            City = "London",
            Country = "UK",
            NativeCurrency = "GBP",
            TotalUnitsCount = 1
        };
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var unit = new Unit
        {
            PropertyId = property.Id,
            UnitNumber = "201",
            Status = UnitStatus.Occupied,
            AskingRent = 2000
        };
        context.Units.Add(unit);

        var tenant = new Tenant
        {
            FirstName = "James",
            LastName = "Wilson",
            Email = "james.wilson@example.com",
            PhoneNumber = "+447700900123",
            NationalId = "GB-998877"
        };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var lease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2025, 1, 1),
            EndDate = new DateTime(2025, 12, 31),
            MonthlyRent = 2000,
            SecurityDeposit = 2000,
            PaymentDueDay = 1,
            Status = LeaseStatus.Active,
            Terms = "12-month standard AST"
        };
        context.Leases.Add(lease);
        await context.SaveChangesAsync();

        return (property, unit, tenant, lease);
    }

    [Theory]
    [InlineData(3, 2060)]   // +3%
    [InlineData(5, 2100)]   // +5%
    [InlineData(10, 2200)]  // +10%
    [InlineData(0, 2000)]   // 0% (no increase)
    public async Task RenewLease_WithEscalationPercentage_ShouldCalculateEscalatedRentAndSetOldLeaseToRenewed(
        decimal percentage,
        decimal expectedRent)
    {
        using var context = CreateDbContext();
        var (_, _, _, oldLease) = await SeedActiveLeaseAsync(context);
        var service = new LeaseService(context, _logger);

        var renewDto = new RenewLeaseDto
        {
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            EscalationPercentage = percentage,
            Notes = $"Renewed with {percentage}% escalation"
        };

        var (result, newLeaseId) = await service.RenewLeaseAsync(oldLease.Id, renewDto);

        result.Should().Be(LeaseOperationResult.Success);
        newLeaseId.Should().BeGreaterThan(0);

        // Verify old lease is marked Renewed
        var oldLeaseUpdated = await context.Leases.FindAsync(oldLease.Id);
        oldLeaseUpdated!.Status.Should().Be(LeaseStatus.Renewed);

        // Verify new lease is Active with correct escalated rent
        var newLease = await context.Leases.FindAsync(newLeaseId);
        newLease.Should().NotBeNull();
        newLease!.Status.Should().Be(LeaseStatus.Active);
        newLease.MonthlyRent.Should().Be(expectedRent);
        newLease.StartDate.Should().Be(new DateTime(2026, 1, 1));
        newLease.EndDate.Should().Be(new DateTime(2026, 12, 31));
    }

    [Fact]
    public async Task RenewLease_WithCustomRent_ShouldUseExplicitRentAmount()
    {
        using var context = CreateDbContext();
        var (_, _, _, oldLease) = await SeedActiveLeaseAsync(context);
        var service = new LeaseService(context, _logger);

        var renewDto = new RenewLeaseDto
        {
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            NewMonthlyRent = 2350.50m
        };

        var (result, newLeaseId) = await service.RenewLeaseAsync(oldLease.Id, renewDto);

        result.Should().Be(LeaseOperationResult.Success);

        var newLease = await context.Leases.FindAsync(newLeaseId);
        newLease!.MonthlyRent.Should().Be(2350.50m);
    }

    [Fact]
    public async Task RenewLease_NonExistentLease_ShouldReturnNotFound()
    {
        using var context = CreateDbContext();
        var service = new LeaseService(context, _logger);

        var renewDto = new RenewLeaseDto
        {
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31)
        };

        var (result, newLeaseId) = await service.RenewLeaseAsync(999, renewDto);

        result.Should().Be(LeaseOperationResult.NotFound);
        newLeaseId.Should().Be(0);
    }

    [Fact]
    public async Task RenewLease_TerminatedLease_ShouldReturnInvalidStatusTransition()
    {
        using var context = CreateDbContext();
        var (_, _, _, oldLease) = await SeedActiveLeaseAsync(context);
        oldLease.Status = LeaseStatus.Terminated;
        await context.SaveChangesAsync();

        var service = new LeaseService(context, _logger);

        var renewDto = new RenewLeaseDto
        {
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31)
        };

        var (result, newLeaseId) = await service.RenewLeaseAsync(oldLease.Id, renewDto);

        result.Should().Be(LeaseOperationResult.InvalidStatusTransition);
        newLeaseId.Should().Be(0);
    }

    [Fact]
    public void RenewLeaseDtoValidator_EndDateBeforeStartDate_ShouldFailValidation()
    {
        var dto = new RenewLeaseDto
        {
            StartDate = new DateTime(2026, 12, 31),
            EndDate = new DateTime(2026, 1, 1)
        };

        var result = _renewValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RenewLeaseDto.StartDate));
    }
}
