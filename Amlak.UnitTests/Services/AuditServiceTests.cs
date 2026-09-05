using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Audit;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class AuditServiceTests
{
    private readonly ILogger<AuditService> _logger = Substitute.For<ILogger<AuditService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public AuditServiceTests()
    {
        MappingConfig.ConfigureMappings();
        _currentUserService.UserId.Returns(1);
        _currentUserService.Role.Returns(UserRole.PropertyManager);
    }

    private AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options, _currentUserService);

        // Seed an admin/manager user for actor lookup
        context.Users.Add(new AppUser
        {
            Id = 1,
            FullName = "Sarah Manager",
            Email = "sarah@amlak.io",
            Role = UserRole.PropertyManager,
            PasswordHash = "hash"
        });
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task LogActivityAsync_WithAuthenticatedManager_ShouldRecordActorDetails()
    {
        using var context = CreateDbContext();
        var service = new AuditService(context, _currentUserService, _logger);

        var dto = new CreateAuditLogDto
        {
            Action = AuditAction.RentAdjusted,
            EntityType = "Unit",
            EntityId = "302",
            EntityName = "Sunset Heights - Unit 302",
            Description = "Increased asking rent from $4,000 to $4,500 (+12.5%)",
            Notes = "Market adjustment for renovated kitchen"
        };

        var id = await service.LogActivityAsync(dto);

        id.Should().BeGreaterThan(0);

        var saved = await context.AuditLogs.FindAsync(id);
        saved.Should().NotBeNull();
        saved!.ActorId.Should().Be(1);
        saved.ActorName.Should().Be("Sarah Manager");
        saved.ActorRole.Should().Be("PropertyManager");
        saved.Action.Should().Be(AuditAction.RentAdjusted);
        saved.EntityType.Should().Be("Unit");
        saved.EntityId.Should().Be("302");
        saved.Description.Should().Contain("Increased asking rent");
        saved.Notes.Should().Be("Market adjustment for renovated kitchen");
    }

    [Fact]
    public async Task LogActivityAsync_AnonymousOrSystem_ShouldDefaultToSystem()
    {
        var anonUserService = Substitute.For<ICurrentUserService>();
        anonUserService.UserId.Returns((int?)null);
        anonUserService.Role.Returns((UserRole?)null);

        using var context = CreateDbContext();
        var service = new AuditService(context, anonUserService, _logger);

        var dto = new CreateAuditLogDto
        {
            Action = AuditAction.UnitStatusChanged,
            EntityType = "Unit",
            EntityId = "104",
            EntityName = "Mayfair Court - Flat 104",
            Description = "Status auto-changed to Available upon lease expiration"
        };

        var id = await service.LogActivityAsync(dto);

        var saved = await context.AuditLogs.FindAsync(id);
        saved.Should().NotBeNull();
        saved!.ActorId.Should().BeNull();
        saved.ActorName.Should().Be("System");
        saved.ActorRole.Should().Be("System");
    }

    [Fact]
    public async Task GetAuditLogsAsync_WithFilters_ShouldReturnMatchingRecords()
    {
        using var context = CreateDbContext();
        var service = new AuditService(context, _currentUserService, _logger);

        await service.LogActivityAsync(new CreateAuditLogDto
        {
            Action = AuditAction.RentAdjusted,
            EntityType = "Unit",
            EntityId = "301",
            EntityName = "Sunset Heights - Unit 301",
            Description = "Adjusted rent to $5,000"
        });

        await service.LogActivityAsync(new CreateAuditLogDto
        {
            Action = AuditAction.EvictionSubmitted,
            EntityType = "Lease",
            EntityId = "12",
            EntityName = "Lease #12 (Sunset Heights)",
            Description = "Eviction filed for non-payment"
        });

        await service.LogActivityAsync(new CreateAuditLogDto
        {
            Action = AuditAction.PaymentRecorded,
            EntityType = "RentPayment",
            EntityId = "55",
            EntityName = "Payment #55",
            Description = "Recorded $4,500 payment via Bank Transfer"
        });

        // Filter by Action: EvictionSubmitted
        var (evictionLogs, evictionCount) = await service.GetAuditLogsAsync(new ListAuditLogsDto
        {
            Action = AuditAction.EvictionSubmitted
        });

        evictionCount.Should().Be(1);
        evictionLogs.Should().HaveCount(1);
        evictionLogs.First().Action.Should().Be(AuditAction.EvictionSubmitted);

        // Filter by EntityType: Unit
        var (unitLogs, unitCount) = await service.GetAuditLogsAsync(new ListAuditLogsDto
        {
            EntityType = "Unit"
        });

        unitCount.Should().Be(1);
        unitLogs.First().EntityId.Should().Be("301");

        // Filter by SearchTerm
        var (searchLogs, searchCount) = await service.GetAuditLogsAsync(new ListAuditLogsDto
        {
            SearchTerm = "Bank Transfer"
        });

        searchCount.Should().Be(1);
        searchLogs.First().Action.Should().Be(AuditAction.PaymentRecorded);
    }

    [Fact]
    public async Task GetAuditLogByIdAsync_ExistingId_ShouldReturnSuccess()
    {
        using var context = CreateDbContext();
        var service = new AuditService(context, _currentUserService, _logger);

        var id = await service.LogActivityAsync(new CreateAuditLogDto
        {
            Action = AuditAction.UnitPublished,
            EntityType = "Unit",
            EntityId = "202",
            EntityName = "Unit 202",
            Description = "Published Unit 202 to listings"
        });

        var (result, data) = await service.GetAuditLogByIdAsync(id);

        result.Should().Be(AuditOperationResult.Success);
        data.Should().NotBeNull();
        data!.Id.Should().Be(id);
        data.Action.Should().Be(AuditAction.UnitPublished);
    }

    [Fact]
    public async Task GetAuditLogByIdAsync_NonExistingId_ShouldReturnNotFound()
    {
        using var context = CreateDbContext();
        var service = new AuditService(context, _currentUserService, _logger);

        var (result, data) = await service.GetAuditLogByIdAsync(9999);

        result.Should().Be(AuditOperationResult.NotFound);
        data.Should().BeNull();
    }

    [Fact]
    public async Task GetEntityTimelineAsync_ShouldReturnChronologicalHistory()
    {
        using var context = CreateDbContext();
        var service = new AuditService(context, _currentUserService, _logger);

        // Add 2 logs for Unit 302 and 1 log for Unit 303
        await service.LogActivityAsync(new CreateAuditLogDto
        {
            Action = AuditAction.UnitPublished,
            EntityType = "Unit",
            EntityId = "302",
            EntityName = "Sunset Heights - Unit 302",
            Description = "Published unit"
        });

        await Task.Delay(10); // Ensure timestamp variance

        await service.LogActivityAsync(new CreateAuditLogDto
        {
            Action = AuditAction.RentAdjusted,
            EntityType = "Unit",
            EntityId = "302",
            EntityName = "Sunset Heights - Unit 302",
            Description = "Increased rent to $4,500"
        });

        await service.LogActivityAsync(new CreateAuditLogDto
        {
            Action = AuditAction.UnitHidden,
            EntityType = "Unit",
            EntityId = "303",
            EntityName = "Sunset Heights - Unit 303",
            Description = "Unlisted unit"
        });

        var timeline = (await service.GetEntityTimelineAsync("Unit", "302")).ToList();

        timeline.Should().HaveCount(2);
        timeline.All(t => t.EntityId == "302").Should().BeTrue();
        timeline.First().Action.Should().Be(AuditAction.RentAdjusted); // Most recent first
        timeline.Last().Action.Should().Be(AuditAction.UnitPublished);
    }
}
