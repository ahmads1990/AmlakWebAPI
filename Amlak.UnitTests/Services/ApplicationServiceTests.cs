using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Applications;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class ApplicationServiceTests
{
    private readonly ILogger<ApplicationService> _logger = Substitute.For<ILogger<ApplicationService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public ApplicationServiceTests()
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
    public async Task SubmitApplication_WhenUnitAvailable_ShouldCreatePendingApplication()
    {
        using var context = CreateDbContext();
        var prop = new Property { Name = "Sunset Heights", Code = "SUNSET-DXB", NativeCurrency = "AED" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit { PropertyId = prop.Id, UnitNumber = "402", Status = UnitStatus.Available, AskingRent = 8500m };
        context.Units.Add(unit);
        await context.SaveChangesAsync();

        var service = new ApplicationService(context, _currentUserService, _logger);

        var dto = new SubmitApplicationDto
        {
            PropertyId = prop.Id,
            UnitId = unit.Id,
            ApplicantFirstName = "Nour",
            ApplicantLastName = "El-Din",
            Email = "nour.eldin@example.com",
            PhoneNumber = "+971501234567",
            NationalId = "784-1995-1234567-3",
            EmploymentStatus = EmploymentStatus.Employed,
            EmployerName = "Tech Corp UAE",
            JobTitle = "Senior Software Architect",
            AnnualIncome = 180000m,
            PreferredMoveInDate = new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
            LeaseTermMonths = 12
        };

        var (result, appId) = await service.SubmitApplicationAsync(dto);

        result.Should().Be(RentalApplicationOperationResult.Success);
        appId.Should().BeGreaterThan(0);

        var created = await context.RentalApplications.FindAsync(appId);
        created.Should().NotBeNull();
        created!.Status.Should().Be(ApplicationStatus.Pending);
        created.ApplicantFirstName.Should().Be("Nour");
    }

    [Fact]
    public async Task SubmitApplication_WhenUnitOccupied_ShouldReturnUnitNotAvailable()
    {
        using var context = CreateDbContext();
        var prop = new Property { Name = "Sunset Heights", Code = "SUNSET-DXB", NativeCurrency = "AED" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit { PropertyId = prop.Id, UnitNumber = "403", Status = UnitStatus.Occupied, AskingRent = 35000m };
        context.Units.Add(unit);
        await context.SaveChangesAsync();

        var service = new ApplicationService(context, _currentUserService, _logger);

        var dto = new SubmitApplicationDto
        {
            PropertyId = prop.Id,
            UnitId = unit.Id,
            ApplicantFirstName = "Late",
            ApplicantLastName = "Applicant",
            Email = "late@example.com",
            PhoneNumber = "+971500000000",
            NationalId = "784-1990-0000000-1"
        };

        var (result, appId) = await service.SubmitApplicationAsync(dto);

        result.Should().Be(RentalApplicationOperationResult.UnitNotAvailable);
        appId.Should().Be(0);
    }

    [Fact]
    public async Task ApproveApplication_1ClickApproval_ShouldCreateTenantLeasePaymentScheduleAndOccupyUnit()
    {
        using var context = CreateDbContext();
        var prop = new Property { Name = "Sunset Heights", Code = "SUNSET-DXB", NativeCurrency = "AED" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit { PropertyId = prop.Id, UnitNumber = "402", Status = UnitStatus.Available, AskingRent = 8500m };
        context.Units.Add(unit);
        await context.SaveChangesAsync();

        var application = new RentalApplication
        {
            PropertyId = prop.Id,
            UnitId = unit.Id,
            ApplicantFirstName = "Kareem",
            ApplicantLastName = "Farouk",
            Email = "kareem.farouk@example.com",
            PhoneNumber = "+971509988112",
            NationalId = "784-1991-8887776-5",
            EmploymentStatus = EmploymentStatus.BusinessOwner,
            EmployerName = "Farouk Trading LLC",
            AnnualIncome = 250000m,
            PreferredMoveInDate = new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
            LeaseTermMonths = 12,
            Status = ApplicationStatus.Pending
        };
        context.RentalApplications.Add(application);
        await context.SaveChangesAsync();

        var service = new ApplicationService(context, _currentUserService, _logger);

        // Execute 1-Click Approval
        var (result, leaseId) = await service.ApproveApplicationAsync(application.Id, new ApproveApplicationDto
        {
            MonthlyRent = 8500m,
            SecurityDeposit = 8500m,
            PaymentDueDay = 1,
            ReviewNotes = "Applicant verified with bank statement & company trade license. Approved."
        });

        result.Should().Be(RentalApplicationOperationResult.Success);
        leaseId.Should().BeGreaterThan(0);

        // 1. Verify Tenant was created
        var tenant = await context.Tenants.FirstOrDefaultAsync(t => t.Email == "kareem.farouk@example.com");
        tenant.Should().NotBeNull();
        tenant!.FirstName.Should().Be("Kareem");
        tenant.LastName.Should().Be("Farouk");
        tenant.Status.Should().Be(TenantStatus.Active);

        // 2. Verify Lease was created
        var lease = await context.Leases.FindAsync(leaseId);
        lease.Should().NotBeNull();
        lease!.TenantId.Should().Be(tenant.Id);
        lease.UnitId.Should().Be(unit.Id);
        lease.MonthlyRent.Should().Be(8500m);
        lease.Status.Should().Be(LeaseStatus.Active);

        // 3. Verify Rent Schedule was generated (12 months = 12 payments)
        var payments = await context.RentPayments.Where(p => p.LeaseId == leaseId).ToListAsync();
        payments.Should().HaveCount(12);
        payments.All(p => p.ExpectedAmount == 8500m).Should().BeTrue();

        // 4. Verify Unit was transitioned to Occupied
        var updatedUnit = await context.Units.FindAsync(unit.Id);
        updatedUnit!.Status.Should().Be(UnitStatus.Occupied);

        // 5. Verify Application was marked Approved
        var updatedApp = await context.RentalApplications.FindAsync(application.Id);
        updatedApp!.Status.Should().Be(ApplicationStatus.Approved);
        updatedApp.GeneratedTenantId.Should().Be(tenant.Id);
        updatedApp.GeneratedLeaseId.Should().Be(lease.Id);
    }

    [Fact]
    public async Task RejectApplication_ShouldSetStatusToRejectedWithReason()
    {
        using var context = CreateDbContext();
        var prop = new Property { Name = "Sunset Heights", Code = "SUNSET-DXB", NativeCurrency = "AED" };
        context.Properties.Add(prop);
        await context.SaveChangesAsync();

        var unit = new Unit { PropertyId = prop.Id, UnitNumber = "402", Status = UnitStatus.Available, AskingRent = 8500m };
        context.Units.Add(unit);
        await context.SaveChangesAsync();

        var application = new RentalApplication
        {
            PropertyId = prop.Id,
            UnitId = unit.Id,
            ApplicantFirstName = "Bad",
            ApplicantLastName = "Credit",
            Email = "bad.credit@example.com",
            PhoneNumber = "+123456",
            NationalId = "ID-999",
            Status = ApplicationStatus.Pending
        };
        context.RentalApplications.Add(application);
        await context.SaveChangesAsync();

        var service = new ApplicationService(context, _currentUserService, _logger);

        var result = await service.RejectApplicationAsync(application.Id, new RejectApplicationDto
        {
            RejectionReason = "Unverifiable employment history and debt-to-income ratio above threshold."
        });

        result.Should().Be(RentalApplicationOperationResult.Success);

        var updated = await context.RentalApplications.FindAsync(application.Id);
        updated!.Status.Should().Be(ApplicationStatus.Rejected);
        updated.RejectionReason.Should().Contain("debt-to-income");
    }
}
