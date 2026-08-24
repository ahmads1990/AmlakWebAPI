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

public class AutomatedExpensePipelineTests
{
    private readonly ILogger<MaintenanceService> _maintenanceLogger = Substitute.For<ILogger<MaintenanceService>>();
    private readonly ILogger<ExpenseService> _expenseLogger = Substitute.For<ILogger<ExpenseService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public AutomatedExpensePipelineTests()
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
    public async Task ResolveTicket_WithActualCost_ShouldAutomaticallyGenerateLinkedPropertyExpense()
    {
        using var context = CreateDbContext();

        // 1. Setup Property, Unit, Vendor, and Ticket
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
            UnitNumber = "202",
            Floor = 2,
            Type = UnitType.OneBedroom,
            SizeSqFt = 850,
            AskingRent = 11500,
            Status = UnitStatus.Occupied
        };
        context.Units.Add(unit);

        var vendor = new Vendor
        {
            CompanyName = "Apex Plumbing",
            ContactPerson = "John Miller",
            Email = "john@apex.com",
            PhoneNumber = "+123456",
            Specialty = VendorSpecialty.Plumbing
        };
        context.Vendors.Add(vendor);
        await context.SaveChangesAsync();

        var ticket = new MaintenanceTicket
        {
            Title = "Kitchen sink leak repair",
            Description = "Replaced pipe seal",
            Category = MaintenanceCategory.Plumbing,
            Priority = MaintenancePriority.Medium,
            Status = MaintenanceStatus.InProgress,
            PropertyId = prop.Id,
            UnitId = unit.Id,
            AssignedVendorId = vendor.Id
        };
        context.MaintenanceTickets.Add(ticket);
        await context.SaveChangesAsync();

        var maintenanceService = new MaintenanceService(context, _maintenanceLogger);
        var expenseService = new ExpenseService(context, _expenseLogger);

        // 2. Resolve the maintenance ticket with $180 actual cost
        var resolveResult = await maintenanceService.ResolveTicketAsync(ticket.Id, new ResolveTicketDto
        {
            ActualCost = 180m,
            ResolutionNotes = "Replaced drain basket and trap assembly. Completed testing."
        });

        resolveResult.Should().Be(MaintenanceOperationResult.Success);

        // 3. Verify automated PropertyExpense was created and properly attributed
        var createdExpense = await context.Expenses
            .FirstOrDefaultAsync(e => e.MaintenanceTicketId == ticket.Id);

        createdExpense.Should().NotBeNull();
        createdExpense!.Amount.Should().Be(180m);
        createdExpense.PropertyId.Should().Be(prop.Id);
        createdExpense.UnitId.Should().Be(unit.Id);
        createdExpense.VendorId.Should().Be(vendor.Id);
        createdExpense.Category.Should().Be(ExpenseCategory.MaintenanceRepair);
        createdExpense.Title.Should().Contain("Kitchen sink leak repair");
        createdExpense.Notes.Should().Be("Replaced drain basket and trap assembly. Completed testing.");

        // 4. Verify Expense Service NOI calculation includes the auto-generated expense
        var noi = await expenseService.GetNetOperatingIncomeAsync(prop.Id, null, null);
        noi.TotalExpenses.Should().Be(180m);
        noi.ExpensesByCategory.Should().ContainKey("MaintenanceRepair");
        noi.ExpensesByCategory["MaintenanceRepair"].Should().Be(180m);
    }
}
