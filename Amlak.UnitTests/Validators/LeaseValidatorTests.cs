using FluentAssertions;
using Amlak.Application.DTOs.Leases;
using Amlak.Application.Validators.Leases;
using Amlak.Domain.Common;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class LeaseValidatorTests
{
    private readonly CreateLeaseDtoValidator _createValidator = new();
    private readonly UpdateLeaseDtoValidator _updateValidator = new();
    private readonly TerminateLeaseDtoValidator _terminateValidator = new();

    [Fact]
    public void CreateLeaseDto_ValidData_ShouldPassValidation()
    {
        var dto = new CreateLeaseDto
        {
            UnitId = 1,
            TenantId = 1,
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddYears(1),
            MonthlyRent = 2500,
            SecurityDeposit = 2500,
            PaymentDueDay = 1,
            Status = LeaseStatus.Active,
            Terms = "Standard 1-year tenancy agreement"
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CreateLeaseDto_InvalidUnitId_ShouldFailValidation(int unitId)
    {
        var dto = new CreateLeaseDto
        {
            UnitId = unitId,
            TenantId = 1,
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddYears(1),
            MonthlyRent = 2500,
            SecurityDeposit = 2500
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateLeaseDto.UnitId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CreateLeaseDto_InvalidTenantId_ShouldFailValidation(int tenantId)
    {
        var dto = new CreateLeaseDto
        {
            UnitId = 1,
            TenantId = tenantId,
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddYears(1),
            MonthlyRent = 2500,
            SecurityDeposit = 2500
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateLeaseDto.TenantId));
    }

    [Fact]
    public void CreateLeaseDto_EndDateBeforeStartDate_ShouldFailValidation()
    {
        var dto = new CreateLeaseDto
        {
            UnitId = 1,
            TenantId = 1,
            StartDate = DateTime.UtcNow.Date.AddYears(1),
            EndDate = DateTime.UtcNow.Date,
            MonthlyRent = 2500,
            SecurityDeposit = 2500
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateLeaseDto.StartDate));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void CreateLeaseDto_InvalidMonthlyRent_ShouldFailValidation(decimal rent)
    {
        var dto = new CreateLeaseDto
        {
            UnitId = 1,
            TenantId = 1,
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddYears(1),
            MonthlyRent = rent,
            SecurityDeposit = 1000
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateLeaseDto.MonthlyRent));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(32)]
    public void CreateLeaseDto_InvalidPaymentDueDay_ShouldFailValidation(int dueDay)
    {
        var dto = new CreateLeaseDto
        {
            UnitId = 1,
            TenantId = 1,
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddYears(1),
            MonthlyRent = 2000,
            PaymentDueDay = dueDay
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateLeaseDto.PaymentDueDay));
    }

    [Fact]
    public void UpdateLeaseDto_ValidData_ShouldPassValidation()
    {
        var dto = new UpdateLeaseDto
        {
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddYears(1),
            MonthlyRent = 3000,
            SecurityDeposit = 3000,
            PaymentDueDay = 5,
            Status = LeaseStatus.Active
        };

        var result = _updateValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void TerminateLeaseDto_ValidData_ShouldPassValidation()
    {
        var dto = new TerminateLeaseDto
        {
            TerminationDate = DateTime.UtcNow,
            ResultingUnitStatus = UnitStatus.Turnover,
            Reason = "Early tenant relocation"
        };

        var result = _terminateValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }
}
