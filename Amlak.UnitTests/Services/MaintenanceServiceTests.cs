using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Maintenance;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class MaintenanceServiceTests
{
    private readonly ILogger<MaintenanceService> _logger = Substitute.For<ILogger<MaintenanceService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public MaintenanceServiceTests()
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

    private async Task<(Property prop, Unit unit, Tenant tenant, Vendor vendor)> SeedTestDataAsync(AppDbContext context)
    {
        var prop = new Property
        {
            Name = "Sunset Heights",
            Code = "SUNSET-DXB",
            Address = "Dubai Marina",
            City = "Dubai",
            Country = "United Arab Emirates",
            Type = PropertyType.ResidentialApartments,
            NativeCurrency = "AED"
        };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit
        {
            PropertyId = prop.Id,
            UnitNumber = "101",
            Floor = 1,
            Type = UnitType.TwoBedroom,
            SizeSqFt = 1200,
            AskingRent = 8500,
            Status = UnitStatus.Occupied
        };
        context.Units.Add(unit);

        var tenant = new Tenant
        {
            FirstName = "Tariq",
            LastName = "Al-Mansoor",
            Email = "tariq@example.com",
            PhoneNumber = "+971501234567",
            NationalId = "784-1988-1234567-1"
        };
        context.Tenants.Add(tenant);

        var vendor = new Vendor
        {
            CompanyName = "Apex Plumbing",
            ContactPerson = "John Miller",
            Email = "john@apex.com",
            PhoneNumber = "+123456",
            Specialty = VendorSpecialty.Plumbing,
            Rating = 4.8m
        };
        context.Vendors.Add(vendor);

        await context.SaveChangesAsync();
        return (prop, unit, tenant, vendor);
    }

    [Fact]
    public async Task CreateTicket_WithoutVendor_ShouldCreateInReportedStatus()
    {
        using var context = CreateDbContext();
        var (prop, unit, tenant, _) = await SeedTestDataAsync(context);
        var service = new MaintenanceService(context, _logger);

        var dto = new CreateMaintenanceTicketDto
        {
            Title = "Kitchen sink leaking",
            Description = "Slow leak under pipe",
            Category = MaintenanceCategory.Plumbing,
            Priority = MaintenancePriority.Medium,
            PropertyId = prop.Id,
            UnitId = unit.Id,
            TenantId = tenant.Id,
            EstimatedCost = 150m
        };

        var (result, ticketId) = await service.CreateTicketAsync(dto);

        result.Should().Be(MaintenanceOperationResult.Success);
        ticketId.Should().BeGreaterThan(0);

        var ticket = await context.MaintenanceTickets.FindAsync(ticketId);
        ticket.Should().NotBeNull();
        ticket!.Status.Should().Be(MaintenanceStatus.Reported);
        ticket.EstimatedCost.Should().Be(150m);
    }

    [Fact]
    public async Task CreateTicket_WithAssignedVendor_ShouldCreateInAssignedStatus()
    {
        using var context = CreateDbContext();
        var (prop, unit, tenant, vendor) = await SeedTestDataAsync(context);
        var service = new MaintenanceService(context, _logger);

        var dto = new CreateMaintenanceTicketDto
        {
            Title = "Emergency Burst Pipe",
            Description = "Water flooding corridor",
            Category = MaintenanceCategory.Plumbing,
            Priority = MaintenancePriority.Emergency,
            PropertyId = prop.Id,
            UnitId = unit.Id,
            TenantId = tenant.Id,
            AssignedVendorId = vendor.Id,
            EstimatedCost = 500m
        };

        var (result, ticketId) = await service.CreateTicketAsync(dto);

        result.Should().Be(MaintenanceOperationResult.Success);

        var ticket = await context.MaintenanceTickets.FindAsync(ticketId);
        ticket!.Status.Should().Be(MaintenanceStatus.Assigned);
        ticket.AssignedVendorId.Should().Be(vendor.Id);
    }

    [Fact]
    public async Task CreateTicket_InvalidPropertyId_ShouldReturnPropertyNotFound()
    {
        using var context = CreateDbContext();
        var service = new MaintenanceService(context, _logger);

        var dto = new CreateMaintenanceTicketDto
        {
            Title = "Fix AC",
            Description = "AC failure",
            Category = MaintenanceCategory.HVAC,
            Priority = MaintenancePriority.High,
            PropertyId = 999
        };

        var (result, ticketId) = await service.CreateTicketAsync(dto);

        result.Should().Be(MaintenanceOperationResult.PropertyNotFound);
        ticketId.Should().Be(0);
    }

    [Fact]
    public async Task AssignVendor_ExistingTicket_ShouldAssignAndTransitionStatus()
    {
        using var context = CreateDbContext();
        var (prop, unit, tenant, vendor) = await SeedTestDataAsync(context);
        var service = new MaintenanceService(context, _logger);

        var ticket = new MaintenanceTicket
        {
            Title = "Leaking radiator",
            Description = "Water drops from valve",
            Category = MaintenanceCategory.Plumbing,
            Priority = MaintenancePriority.Medium,
            Status = MaintenanceStatus.Reported,
            PropertyId = prop.Id,
            UnitId = unit.Id,
            TenantId = tenant.Id
        };
        context.MaintenanceTickets.Add(ticket);
        await context.SaveChangesAsync();

        var assignDto = new AssignVendorDto
        {
            VendorId = vendor.Id,
            ScheduledDate = DateTime.UtcNow.AddDays(1),
            EstimatedCost = 200m,
            Notes = "Vendor scheduled for tomorrow morning"
        };

        var result = await service.AssignVendorAsync(ticket.Id, assignDto);

        result.Should().Be(MaintenanceOperationResult.Success);

        var updated = await context.MaintenanceTickets.FindAsync(ticket.Id);
        updated!.Status.Should().Be(MaintenanceStatus.Assigned);
        updated.AssignedVendorId.Should().Be(vendor.Id);
        updated.EstimatedCost.Should().Be(200m);
    }

    [Fact]
    public async Task UpdateStatus_ExistingTicket_ShouldUpdateStatus()
    {
        using var context = CreateDbContext();
        var (prop, unit, tenant, vendor) = await SeedTestDataAsync(context);
        var service = new MaintenanceService(context, _logger);

        var ticket = new MaintenanceTicket
        {
            Title = "Leaking radiator",
            Description = "Water drops from valve",
            Category = MaintenanceCategory.Plumbing,
            Priority = MaintenancePriority.Medium,
            Status = MaintenanceStatus.Assigned,
            PropertyId = prop.Id,
            UnitId = unit.Id,
            TenantId = tenant.Id,
            AssignedVendorId = vendor.Id
        };
        context.MaintenanceTickets.Add(ticket);
        await context.SaveChangesAsync();

        var result = await service.UpdateStatusAsync(ticket.Id, new UpdateTicketStatusDto
        {
            Status = MaintenanceStatus.InProgress,
            Notes = "Technician arrived on site"
        });

        result.Should().Be(MaintenanceOperationResult.Success);

        var updated = await context.MaintenanceTickets.FindAsync(ticket.Id);
        updated!.Status.Should().Be(MaintenanceStatus.InProgress);
    }

    [Fact]
    public async Task ResolveTicket_ExistingTicket_ShouldSetStatusResolvedAndActualCost()
    {
        using var context = CreateDbContext();
        var (prop, unit, tenant, vendor) = await SeedTestDataAsync(context);
        var service = new MaintenanceService(context, _logger);

        var ticket = new MaintenanceTicket
        {
            Title = "Leaking radiator",
            Description = "Water drops from valve",
            Category = MaintenanceCategory.Plumbing,
            Priority = MaintenancePriority.Medium,
            Status = MaintenanceStatus.InProgress,
            PropertyId = prop.Id,
            UnitId = unit.Id,
            TenantId = tenant.Id,
            AssignedVendorId = vendor.Id,
            EstimatedCost = 200m
        };
        context.MaintenanceTickets.Add(ticket);
        await context.SaveChangesAsync();

        var resolveDto = new ResolveTicketDto
        {
            ActualCost = 180m,
            ResolutionNotes = "Valve replaced and pressure tested."
        };

        var result = await service.ResolveTicketAsync(ticket.Id, resolveDto);

        result.Should().Be(MaintenanceOperationResult.Success);

        var updated = await context.MaintenanceTickets.FindAsync(ticket.Id);
        updated!.Status.Should().Be(MaintenanceStatus.Resolved);
        updated.ActualCost.Should().Be(180m);
        updated.ResolutionDate.Should().NotBeNull();
        updated.ResolutionNotes.Should().Be("Valve replaced and pressure tested.");
    }

    [Fact]
    public async Task GetTickets_WithFilters_ShouldReturnFilteredResults()
    {
        using var context = CreateDbContext();
        var (prop, unit, tenant, vendor) = await SeedTestDataAsync(context);
        var service = new MaintenanceService(context, _logger);

        context.MaintenanceTickets.AddRange(
            new MaintenanceTicket
            {
                Title = "Burst Pipe",
                Description = "Major leak",
                Category = MaintenanceCategory.Plumbing,
                Priority = MaintenancePriority.Emergency,
                Status = MaintenanceStatus.Reported,
                PropertyId = prop.Id,
                UnitId = unit.Id
            },
            new MaintenanceTicket
            {
                Title = "AC Maintenance",
                Description = "Filter replacement",
                Category = MaintenanceCategory.HVAC,
                Priority = MaintenancePriority.Low,
                Status = MaintenanceStatus.Resolved,
                PropertyId = prop.Id,
                ActualCost = 100m
            }
        );
        await context.SaveChangesAsync();

        // Filter by Priority = Emergency
        var (emergencyList, count1) = await service.GetTicketsAsync(new ListMaintenanceTicketsDto
        {
            PageIndex = 1,
            PageSize = 10,
            Priority = MaintenancePriority.Emergency
        });
        count1.Should().Be(1);
        emergencyList.First().Title.Should().Be("Burst Pipe");

        // Filter by Status = Resolved
        var (resolvedList, count2) = await service.GetTicketsAsync(new ListMaintenanceTicketsDto
        {
            PageIndex = 1,
            PageSize = 10,
            Status = MaintenanceStatus.Resolved
        });
        count2.Should().Be(1);
        resolvedList.First().Title.Should().Be("AC Maintenance");
    }
}
