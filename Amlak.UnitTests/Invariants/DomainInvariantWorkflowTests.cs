using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Leases;
using Amlak.Application.DTOs.Maintenance;
using Amlak.Application.DTOs.RentRoll;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Invariants;

public class DomainInvariantWorkflowTests
{
    private readonly ILogger<LeaseService> _leaseLogger = Substitute.For<ILogger<LeaseService>>();
    private readonly ILogger<RentRollService> _rentRollLogger = Substitute.For<ILogger<RentRollService>>();
    private readonly ILogger<MaintenanceService> _maintenanceLogger = Substitute.For<ILogger<MaintenanceService>>();
    private readonly ILogger<CurrencyService> _currencyLogger = Substitute.For<ILogger<CurrencyService>>();
    private readonly ILogger<DashboardService> _dashboardLogger = Substitute.For<ILogger<DashboardService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public DomainInvariantWorkflowTests()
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
    public async Task Invariant_LeaseOverlapGuard_ShouldPreventSimultaneousActiveLeasesForSameUnit()
    {
        using var context = CreateDbContext();
        var prop = new Property { Name = "Sunset Heights", Code = "SUNSET-DXB", NativeCurrency = "AED" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit { PropertyId = prop.Id, UnitNumber = "101", Status = UnitStatus.Occupied, AskingRent = 5500m };
        context.Units.Add(unit);

        var tenant1 = new Tenant { FirstName = "Ali", LastName = "Khan", Email = "ali@example.com" };
        var tenant2 = new Tenant { FirstName = "John", LastName = "Smith", Email = "john@example.com" };
        context.Tenants.AddRange(tenant1, tenant2);
        await context.SaveChangesAsync();

        // Active lease for unit from Jan 1 2026 to Dec 31 2026
        var existingLease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant1.Id,
            StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            MonthlyRent = 5500m,
            Status = LeaseStatus.Active
        };
        context.Leases.Add(existingLease);
        await context.SaveChangesAsync();

        var leaseService = new LeaseService(context, _leaseLogger);

        // Attempting to create an overlapping lease during the same period
        var (result, leaseId) = await leaseService.CreateLeaseAsync(new CreateLeaseDto
        {
            UnitId = unit.Id,
            TenantId = tenant2.Id,
            StartDate = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2027, 5, 31, 0, 0, 0, DateTimeKind.Utc),
            MonthlyRent = 6000m
        });

        result.Should().Be(LeaseOperationResult.OverlappingLease);
        leaseId.Should().Be(0);
    }

    [Fact]
    public async Task Invariant_LeaseActivation_ShouldMutateLinkedUnitStatusToOccupied()
    {
        using var context = CreateDbContext();
        var prop = new Property { Name = "Sunset Heights", Code = "SUNSET-DXB", NativeCurrency = "AED" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit { PropertyId = prop.Id, UnitNumber = "201", Status = UnitStatus.Available, AskingRent = 8000m };
        context.Units.Add(unit);

        var tenant = new Tenant { FirstName = "Sarah", LastName = "Jenkins", Email = "sarah@example.com" };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var leaseService = new LeaseService(context, _leaseLogger);

        var (result, leaseId) = await leaseService.CreateLeaseAsync(new CreateLeaseDto
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            MonthlyRent = 8000m,
            Status = LeaseStatus.Active
        });

        result.Should().Be(LeaseOperationResult.Success);

        var updatedUnit = await context.Units.FindAsync(unit.Id);
        updatedUnit!.Status.Should().Be(UnitStatus.Occupied);
    }

    [Fact]
    public async Task Invariant_LeaseRenewalWithEscalation_ShouldCalculateAccurateNewRentAndExtendContract()
    {
        using var context = CreateDbContext();
        var prop = new Property { Name = "Sunset Heights", Code = "SUNSET-DXB", NativeCurrency = "AED" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit { PropertyId = prop.Id, UnitNumber = "301", Status = UnitStatus.Occupied, AskingRent = 10000m };
        context.Units.Add(unit);

        var tenant = new Tenant { FirstName = "Elena", LastName = "Rostova", Email = "elena@example.com" };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var lease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2025, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            MonthlyRent = 10000m,
            Status = LeaseStatus.Active
        };
        context.Leases.Add(lease);
        await context.SaveChangesAsync();

        var leaseService = new LeaseService(context, _leaseLogger);

        // 1-Click Renewal with +5% escalation for 12 months
        var (result, newLeaseId) = await leaseService.RenewLeaseAsync(lease.Id, new RenewLeaseDto
        {
            StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            EscalationPercentage = 5.0m // 10,000 + 5% = 10,500
        });

        result.Should().Be(LeaseOperationResult.Success);

        var renewedLease = await context.Leases.FindAsync(newLeaseId);
        renewedLease.Should().NotBeNull();
        renewedLease!.MonthlyRent.Should().Be(10500.00m);
        renewedLease.StartDate.Should().Be(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        renewedLease.EndDate.Should().Be(new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc));

        var oldLease = await context.Leases.FindAsync(lease.Id);
        oldLease!.Status.Should().Be(LeaseStatus.Renewed);
    }

    [Fact]
    public async Task Invariant_RentRollPartialPayment_ShouldReduceBalanceAndApplyStatus()
    {
        using var context = CreateDbContext();
        var prop = new Property { Name = "Mayfair Court", Code = "MAYFAIR-LDN", NativeCurrency = "GBP" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit { PropertyId = prop.Id, UnitNumber = "Flat 1", Status = UnitStatus.Occupied, AskingRent = 2400m };
        var tenant = new Tenant { FirstName = "Sarah", LastName = "Jenkins", Email = "sarah.j@example.com" };
        context.Units.Add(unit);
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var lease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            MonthlyRent = 2400m,
            Status = LeaseStatus.Active
        };
        context.Leases.Add(lease);
        await context.SaveChangesAsync();

        var payment = new RentPayment
        {
            LeaseId = lease.Id,
            DueDate = new DateTime(2026, 8, 1),
            ExpectedAmount = 2400m,
            PaidAmount = 0m,
            Balance = 2400m,
            Status = RentPaymentStatus.Pending
        };
        context.RentPayments.Add(payment);
        await context.SaveChangesAsync();

        var rentRollService = new RentRollService(context, _rentRollLogger);

        // Record partial payment of 1,400 GBP
        var result = await rentRollService.RecordPaymentAsync(new RecordPaymentDto
        {
            RentPaymentId = payment.Id,
            PaymentAmount = 1400m,
            PaymentMethod = PaymentMethod.BankTransfer,
            TransactionReference = "TXN-MAYFAIR-001"
        });

        result.Should().Be(RentRollOperationResult.Success);

        var updatedPayment = await context.RentPayments.FindAsync(payment.Id);
        updatedPayment.Should().NotBeNull();
        updatedPayment!.PaidAmount.Should().Be(1400m);
        updatedPayment.Balance.Should().Be(1000m);
        updatedPayment.Status.Should().Be(RentPaymentStatus.PartiallyPaid);
    }

    [Fact]
    public async Task Invariant_MaintenanceResolveWithCost_ShouldCreateAttributedPropertyExpense()
    {
        using var context = CreateDbContext();
        var prop = new Property { Name = "Nile Plaza", Code = "NILE-CAI", NativeCurrency = "USD" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit { PropertyId = prop.Id, UnitNumber = "Shop G-01", Status = UnitStatus.Occupied, AskingRent = 3500m };
        var vendor = new Vendor { CompanyName = "ElectroFix", Specialty = VendorSpecialty.Electrical };
        context.Units.Add(unit);
        context.Vendors.Add(vendor);
        await context.SaveChangesAsync();

        var ticket = new MaintenanceTicket
        {
            PropertyId = prop.Id,
            UnitId = unit.Id,
            AssignedVendorId = vendor.Id,
            Title = "DB Switch Board Replacement",
            Category = MaintenanceCategory.Electrical,
            Priority = MaintenancePriority.High,
            Status = MaintenanceStatus.InProgress
        };
        context.MaintenanceTickets.Add(ticket);
        await context.SaveChangesAsync();

        var maintenanceService = new MaintenanceService(context, _maintenanceLogger);

        var resolveResult = await maintenanceService.ResolveTicketAsync(ticket.Id, new ResolveTicketDto
        {
            ActualCost = 450m,
            ResolutionNotes = "Replaced 63A main switch and certified test loop."
        });

        resolveResult.Should().Be(MaintenanceOperationResult.Success);

        var autoExpense = await context.Expenses.FirstOrDefaultAsync(e => e.MaintenanceTicketId == ticket.Id);
        autoExpense.Should().NotBeNull();
        autoExpense!.Amount.Should().Be(450m);
        autoExpense.PropertyId.Should().Be(prop.Id);
        autoExpense.UnitId.Should().Be(unit.Id);
        autoExpense.VendorId.Should().Be(vendor.Id);
        autoExpense.Category.Should().Be(ExpenseCategory.MaintenanceRepair);
    }

    [Fact]
    public async Task Invariant_CurrencyNormalization_ShouldAccuratelyConsolidateMixedCurrenciesToUSD()
    {
        using var context = CreateDbContext();
        var currencyService = new CurrencyService(context, _currencyLogger);
        var dashboardService = new DashboardService(context, currencyService, _dashboardLogger);

        // Dubai property (AED: rate 0.2723)
        var dxb = new Property { Name = "Dubai Marina Tower", Code = "DXB-01", NativeCurrency = "AED" };
        // London property (GBP: rate 1.28)
        var ldn = new Property { Name = "London Luxury Flats", Code = "LDN-01", NativeCurrency = "GBP" };
        context.Properties.AddRange(dxb, ldn);
        await context.SaveChangesAsync();

        var dxbUnit = new Unit { PropertyId = dxb.Id, UnitNumber = "D101", Status = UnitStatus.Occupied, AskingRent = 10000m };
        var ldnUnit = new Unit { PropertyId = ldn.Id, UnitNumber = "L101", Status = UnitStatus.Occupied, AskingRent = 2000m };
        context.Units.AddRange(dxbUnit, ldnUnit);

        var tenant = new Tenant { FirstName = "John", LastName = "Doe", Email = "john@example.com" };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var dxbLease = new Lease { UnitId = dxbUnit.Id, TenantId = tenant.Id, StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 12, 31), MonthlyRent = 10000m, Status = LeaseStatus.Active };
        var ldnLease = new Lease { UnitId = ldnUnit.Id, TenantId = tenant.Id, StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 12, 31), MonthlyRent = 2000m, Status = LeaseStatus.Active };
        context.Leases.AddRange(dxbLease, ldnLease);

        context.RentPayments.AddRange(
            new RentPayment { LeaseId = dxbLease.Id, DueDate = new DateTime(2026, 8, 1), ExpectedAmount = 10000m, PaidAmount = 10000m, Status = RentPaymentStatus.Paid },
            new RentPayment { LeaseId = ldnLease.Id, DueDate = new DateTime(2026, 8, 1), ExpectedAmount = 2000m, PaidAmount = 2000m, Status = RentPaymentStatus.Paid }
        );
        await context.SaveChangesAsync();

        var cashFlow = await dashboardService.GetCashFlowAsync(2026, 8);

        // 10,000 AED ($2,723 USD) + 2,000 GBP ($2,560 USD) = $5,283 USD
        cashFlow.TotalCollectedRentUSD.Should().Be(5283.00m);
    }
}
