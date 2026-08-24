using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.RentRoll;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class RentRollServiceTests
{
    private readonly ILogger<RentRollService> _logger = Substitute.For<ILogger<RentRollService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public RentRollServiceTests()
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

    private async Task<(Property property, Unit unit, Tenant tenant, Lease lease)> SeedLeaseWithPropertyAsync(AppDbContext context)
    {
        var property = new Property
        {
            Name = "Sunset Heights",
            Code = "SH01",
            Address = "100 Ocean Drive",
            City = "Miami",
            Country = "USA",
            NativeCurrency = "USD",
            TotalUnitsCount = 1
        };
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var unit = new Unit
        {
            PropertyId = property.Id,
            UnitNumber = "4B",
            Status = UnitStatus.Occupied,
            AskingRent = 3000
        };
        context.Units.Add(unit);

        var tenant = new Tenant
        {
            FirstName = "Michael",
            LastName = "Scott",
            Email = "michael@dunder.com",
            PhoneNumber = "+15551234567",
            NationalId = "US-112233"
        };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var lease = new Lease
        {
            UnitId = unit.Id,
            TenantId = tenant.Id,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            MonthlyRent = 3000,
            SecurityDeposit = 3000,
            PaymentDueDay = 1,
            Status = LeaseStatus.Active
        };
        context.Leases.Add(lease);
        await context.SaveChangesAsync();

        return (property, unit, tenant, lease);
    }

    [Fact]
    public async Task GenerateScheduleForLease_1YearLease_ShouldGenerate12Payments()
    {
        using var context = CreateDbContext();
        var (_, _, _, lease) = await SeedLeaseWithPropertyAsync(context);
        var service = new RentRollService(context, _logger);

        await service.GenerateScheduleForLeaseAsync(lease.Id);

        var payments = await context.RentPayments
            .Where(r => r.LeaseId == lease.Id)
            .OrderBy(r => r.DueDate)
            .ToListAsync();

        payments.Should().HaveCount(12);
        payments.All(p => p.ExpectedAmount == 3000).Should().BeTrue();
        payments.All(p => p.Balance == 3000).Should().BeTrue();
        payments.All(p => p.PaidAmount == 0).Should().BeTrue();
    }

    [Fact]
    public async Task RecordPayment_FullPayment_ShouldTransitionStatusToPaidAndZeroBalance()
    {
        using var context = CreateDbContext();
        var (_, _, _, lease) = await SeedLeaseWithPropertyAsync(context);

        var payment = new RentPayment
        {
            LeaseId = lease.Id,
            BillingPeriodStart = new DateTime(2026, 8, 1),
            BillingPeriodEnd = new DateTime(2026, 8, 31),
            DueDate = new DateTime(2026, 8, 1),
            ExpectedAmount = 3000,
            PaidAmount = 0,
            Balance = 3000,
            Status = RentPaymentStatus.Pending
        };
        context.RentPayments.Add(payment);
        await context.SaveChangesAsync();

        var service = new RentRollService(context, _logger);

        var recordDto = new RecordPaymentDto
        {
            RentPaymentId = payment.Id,
            PaymentAmount = 3000,
            PaymentDate = DateTime.UtcNow,
            PaymentMethod = PaymentMethod.BankTransfer,
            TransactionReference = "WIRE-9988"
        };

        var result = await service.RecordPaymentAsync(recordDto);

        result.Should().Be(RentRollOperationResult.Success);

        var updated = await context.RentPayments.FindAsync(payment.Id);
        updated!.Status.Should().Be(RentPaymentStatus.Paid);
        updated.PaidAmount.Should().Be(3000);
        updated.Balance.Should().Be(0);
        updated.ReceiptNumber.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task RecordPayment_PartialPayment_ShouldTransitionStatusToPartiallyPaidAndReduceBalance()
    {
        using var context = CreateDbContext();
        var (_, _, _, lease) = await SeedLeaseWithPropertyAsync(context);

        var payment = new RentPayment
        {
            LeaseId = lease.Id,
            BillingPeriodStart = new DateTime(2026, 8, 1),
            BillingPeriodEnd = new DateTime(2026, 8, 31),
            DueDate = new DateTime(2026, 8, 1),
            ExpectedAmount = 3000,
            PaidAmount = 0,
            Balance = 3000,
            Status = RentPaymentStatus.Pending
        };
        context.RentPayments.Add(payment);
        await context.SaveChangesAsync();

        var service = new RentRollService(context, _logger);

        var recordDto = new RecordPaymentDto
        {
            RentPaymentId = payment.Id,
            PaymentAmount = 1800,
            PaymentDate = DateTime.UtcNow,
            PaymentMethod = PaymentMethod.CreditCard
        };

        var result = await service.RecordPaymentAsync(recordDto);

        result.Should().Be(RentRollOperationResult.Success);

        var updated = await context.RentPayments.FindAsync(payment.Id);
        updated!.Status.Should().Be(RentPaymentStatus.PartiallyPaid);
        updated.PaidAmount.Should().Be(1800);
        updated.Balance.Should().Be(1200);
    }

    [Fact]
    public async Task RecordPayment_AmountGreaterThanBalance_ShouldReturnInvalidPaymentAmount()
    {
        using var context = CreateDbContext();
        var (_, _, _, lease) = await SeedLeaseWithPropertyAsync(context);

        var payment = new RentPayment
        {
            LeaseId = lease.Id,
            BillingPeriodStart = new DateTime(2026, 8, 1),
            BillingPeriodEnd = new DateTime(2026, 8, 31),
            DueDate = new DateTime(2026, 8, 1),
            ExpectedAmount = 3000,
            PaidAmount = 1000,
            Balance = 2000,
            Status = RentPaymentStatus.PartiallyPaid
        };
        context.RentPayments.Add(payment);
        await context.SaveChangesAsync();

        var service = new RentRollService(context, _logger);

        var recordDto = new RecordPaymentDto
        {
            RentPaymentId = payment.Id,
            PaymentAmount = 2500, // Exceeds 2000 balance
            PaymentDate = DateTime.UtcNow
        };

        var result = await service.RecordPaymentAsync(recordDto);

        result.Should().Be(RentRollOperationResult.InvalidPaymentAmount);
    }

    [Fact]
    public async Task RecordPayment_AlreadySettledPayment_ShouldReturnPaymentAlreadySettled()
    {
        using var context = CreateDbContext();
        var (_, _, _, lease) = await SeedLeaseWithPropertyAsync(context);

        var payment = new RentPayment
        {
            LeaseId = lease.Id,
            BillingPeriodStart = new DateTime(2026, 7, 1),
            BillingPeriodEnd = new DateTime(2026, 7, 31),
            DueDate = new DateTime(2026, 7, 1),
            ExpectedAmount = 3000,
            PaidAmount = 3000,
            Balance = 0,
            Status = RentPaymentStatus.Paid
        };
        context.RentPayments.Add(payment);
        await context.SaveChangesAsync();

        var service = new RentRollService(context, _logger);

        var recordDto = new RecordPaymentDto
        {
            RentPaymentId = payment.Id,
            PaymentAmount = 500,
            PaymentDate = DateTime.UtcNow
        };

        var result = await service.RecordPaymentAsync(recordDto);

        result.Should().Be(RentRollOperationResult.PaymentAlreadySettled);
    }

    [Fact]
    public async Task MarkOverduePayments_PastDuePayments_ShouldTransitionToOverdue()
    {
        using var context = CreateDbContext();
        var (_, _, _, lease) = await SeedLeaseWithPropertyAsync(context);

        var pastDuePayment = new RentPayment
        {
            LeaseId = lease.Id,
            BillingPeriodStart = DateTime.UtcNow.AddMonths(-2),
            BillingPeriodEnd = DateTime.UtcNow.AddMonths(-1),
            DueDate = DateTime.UtcNow.AddDays(-15),
            ExpectedAmount = 3000,
            PaidAmount = 0,
            Balance = 3000,
            Status = RentPaymentStatus.Pending
        };

        var futurePayment = new RentPayment
        {
            LeaseId = lease.Id,
            BillingPeriodStart = DateTime.UtcNow.AddMonths(1),
            BillingPeriodEnd = DateTime.UtcNow.AddMonths(2),
            DueDate = DateTime.UtcNow.AddDays(15),
            ExpectedAmount = 3000,
            PaidAmount = 0,
            Balance = 3000,
            Status = RentPaymentStatus.Pending
        };

        context.RentPayments.AddRange(pastDuePayment, futurePayment);
        await context.SaveChangesAsync();

        var service = new RentRollService(context, _logger);

        var markedCount = await service.MarkOverduePaymentsAsync();

        markedCount.Should().Be(1);

        var updatedPast = await context.RentPayments.FindAsync(pastDuePayment.Id);
        updatedPast!.Status.Should().Be(RentPaymentStatus.Overdue);

        var updatedFuture = await context.RentPayments.FindAsync(futurePayment.Id);
        updatedFuture!.Status.Should().Be(RentPaymentStatus.Pending);
    }

    [Fact]
    public async Task GetRentRollSummary_CalculatesAccurateTotalsAndCollectionRate()
    {
        using var context = CreateDbContext();
        var (property, _, _, lease) = await SeedLeaseWithPropertyAsync(context);

        context.RentPayments.AddRange(
            new RentPayment
            {
                LeaseId = lease.Id,
                BillingPeriodStart = new DateTime(2026, 1, 1),
                BillingPeriodEnd = new DateTime(2026, 1, 31),
                DueDate = new DateTime(2026, 1, 1),
                ExpectedAmount = 3000,
                PaidAmount = 3000,
                Balance = 0,
                Status = RentPaymentStatus.Paid
            },
            new RentPayment
            {
                LeaseId = lease.Id,
                BillingPeriodStart = new DateTime(2026, 2, 1),
                BillingPeriodEnd = new DateTime(2026, 2, 28),
                DueDate = new DateTime(2026, 2, 1),
                ExpectedAmount = 3000,
                PaidAmount = 1500,
                Balance = 1500,
                Status = RentPaymentStatus.PartiallyPaid
            },
            new RentPayment
            {
                LeaseId = lease.Id,
                BillingPeriodStart = new DateTime(2026, 3, 1),
                BillingPeriodEnd = new DateTime(2026, 3, 31),
                DueDate = new DateTime(2026, 3, 1),
                ExpectedAmount = 3000,
                PaidAmount = 0,
                Balance = 3000,
                Status = RentPaymentStatus.Overdue
            }
        );
        await context.SaveChangesAsync();

        var service = new RentRollService(context, _logger);

        var summary = await service.GetRentRollSummaryAsync(property.Id, 2026, null);

        summary.TotalExpected.Should().Be(9000);
        summary.TotalCollected.Should().Be(4500);
        summary.TotalOutstanding.Should().Be(4500);
        summary.TotalOverdue.Should().Be(3000);
        summary.CollectionRatePercentage.Should().Be(50.0m);
        summary.PaidCount.Should().Be(1);
        summary.PartiallyPaidCount.Should().Be(1);
        summary.OverdueCount.Should().Be(1);
    }
}
