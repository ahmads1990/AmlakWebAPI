using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Expenses;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class ExpenseServiceTests
{
    private readonly ILogger<ExpenseService> _logger = Substitute.For<ILogger<ExpenseService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public ExpenseServiceTests()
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
    public async Task CreateExpense_ValidData_ShouldCreateExpenseSuccessfully()
    {
        using var context = CreateDbContext();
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

        var service = new ExpenseService(context, _logger);

        var dto = new CreateExpenseDto
        {
            PropertyId = prop.Id,
            Title = "Common Area Deep Cleaning",
            Category = ExpenseCategory.CleaningTurnover,
            Amount = 1200m,
            ExpenseDate = new DateTime(2026, 8, 15, 0, 0, 0, DateTimeKind.Utc),
            PaymentMethod = PaymentMethod.BankTransfer,
            Notes = "Turnover cleaning for floor 2 corridors"
        };

        var (result, expenseId) = await service.CreateExpenseAsync(dto);

        result.Should().Be(ExpenseOperationResult.Success);
        expenseId.Should().BeGreaterThan(0);

        var created = await context.Expenses.FindAsync(expenseId);
        created.Should().NotBeNull();
        created!.Amount.Should().Be(1200m);
        created.Category.Should().Be(ExpenseCategory.CleaningTurnover);
    }

    [Fact]
    public async Task GetExpenses_WithFilters_ShouldReturnFilteredResults()
    {
        using var context = CreateDbContext();
        var prop = new Property
        {
            Name = "Mayfair Court",
            Code = "MAYFAIR-LDN",
            Address = "Mayfair",
            City = "London",
            Country = "United Kingdom",
            Type = PropertyType.ResidentialApartments,
            NativeCurrency = "GBP"
        };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        context.Expenses.AddRange(
            new PropertyExpense
            {
                PropertyId = prop.Id,
                Title = "Building Insurance Q1",
                Category = ExpenseCategory.Insurance,
                Amount = 3000m,
                ExpenseDate = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new PropertyExpense
            {
                PropertyId = prop.Id,
                Title = "Building Insurance Q2",
                Category = ExpenseCategory.Insurance,
                Amount = 3000m,
                ExpenseDate = new DateTime(2026, 4, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new PropertyExpense
            {
                PropertyId = prop.Id,
                Title = "Elevator Maintenance",
                Category = ExpenseCategory.MaintenanceRepair,
                Amount = 850m,
                ExpenseDate = new DateTime(2026, 5, 20, 0, 0, 0, DateTimeKind.Utc)
            }
        );
        await context.SaveChangesAsync();

        var service = new ExpenseService(context, _logger);

        // Filter by Category = Insurance
        var (insuranceList, count1) = await service.GetExpensesAsync(new ListExpensesDto
        {
            PageIndex = 1,
            PageSize = 10,
            PropertyId = prop.Id,
            Category = ExpenseCategory.Insurance
        });
        count1.Should().Be(2);

        // Search Term
        var (searchList, count2) = await service.GetExpensesAsync(new ListExpensesDto
        {
            PageIndex = 1,
            PageSize = 10,
            SearchTerm = "elevator"
        });
        count2.Should().Be(1);
        searchList.First().Title.Should().Be("Elevator Maintenance");
    }

    [Fact]
    public async Task GetNetOperatingIncome_ShouldCalculateNOIAndExpenseRatioAccurately()
    {
        using var context = CreateDbContext();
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
            UnitNumber = "403",
            Floor = 4,
            Type = UnitType.Penthouse,
            SizeSqFt = 2500,
            AskingRent = 35000,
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
        await context.SaveChangesAsync();

        var lease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            MonthlyRent = 35000m,
            SecurityDeposit = 35000m,
            PaymentDueDay = 1,
            Status = LeaseStatus.Active
        };
        context.Leases.Add(lease);
        await context.SaveChangesAsync();

        // 2 Paid Rent Payments in August 2026 (Revenue = 35,000 + 35,000 = 70,000)
        context.RentPayments.AddRange(
            new RentPayment
            {
                LeaseId = lease.Id,
                BillingPeriodStart = new DateTime(2026, 8, 1),
                BillingPeriodEnd = new DateTime(2026, 8, 31),
                DueDate = new DateTime(2026, 8, 1),
                ExpectedAmount = 35000m,
                PaidAmount = 35000m,
                Status = RentPaymentStatus.Paid
            }
        );

        // 2 Expenses in August 2026 (Expenses = 5,000 + 2,000 = 7,000)
        context.Expenses.AddRange(
            new PropertyExpense
            {
                PropertyId = prop.Id,
                Title = "Building Security Service",
                Category = ExpenseCategory.ManagementFee,
                Amount = 5000m,
                ExpenseDate = new DateTime(2026, 8, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new PropertyExpense
            {
                PropertyId = prop.Id,
                Title = "Pool Maintenance",
                Category = ExpenseCategory.MaintenanceRepair,
                Amount = 2000m,
                ExpenseDate = new DateTime(2026, 8, 12, 0, 0, 0, DateTimeKind.Utc)
            }
        );
        await context.SaveChangesAsync();

        var service = new ExpenseService(context, _logger);

        var noi = await service.GetNetOperatingIncomeAsync(prop.Id, 2026, 8);

        noi.TotalRevenue.Should().Be(35000m);
        noi.TotalExpenses.Should().Be(7000m);
        noi.NetOperatingIncome.Should().Be(28000m); // 35,000 - 7,000
        noi.OperatingExpenseRatio.Should().Be(20.0m); // (7,000 / 35,000) * 100 = 20%
        noi.ExpensesByCategory.Should().ContainKey("ManagementFee");
        noi.ExpensesByCategory["ManagementFee"].Should().Be(5000m);
        noi.ExpensesByCategory["MaintenanceRepair"].Should().Be(2000m);
    }
}
