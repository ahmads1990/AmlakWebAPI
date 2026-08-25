using FluentAssertions;
using Amlak.Application.DTOs.Applications;
using Amlak.Application.Validators.Applications;
using Amlak.Domain.Common;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class ApplicationValidatorTests
{
    private readonly SubmitApplicationDtoValidator _submitValidator = new();
    private readonly ApproveApplicationDtoValidator _approveValidator = new();
    private readonly RejectApplicationDtoValidator _rejectValidator = new();

    [Fact]
    public void SubmitApplication_WithValidData_ShouldPassValidation()
    {
        var dto = new SubmitApplicationDto
        {
            PropertyId = 1,
            UnitId = 2,
            ApplicantFirstName = "Nour",
            ApplicantLastName = "El-Din",
            Email = "nour.eldin@example.com",
            PhoneNumber = "+971501234567",
            NationalId = "784-1995-1234567-3",
            EmploymentStatus = EmploymentStatus.Employed,
            EmployerName = "Tech Corp UAE",
            JobTitle = "Senior Software Architect",
            AnnualIncome = 180000m,
            PreferredMoveInDate = DateTime.UtcNow.AddDays(10),
            LeaseTermMonths = 12
        };

        var result = _submitValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "LastName", "test@example.com", "+123", "ID123", 50000, 12)] // Empty first name
    [InlineData("FirstName", "", "test@example.com", "+123", "ID123", 50000, 12)] // Empty last name
    [InlineData("FirstName", "LastName", "not-an-email", "+123", "ID123", 50000, 12)] // Invalid email
    [InlineData("FirstName", "LastName", "test@example.com", "", "ID123", 50000, 12)] // Empty phone
    [InlineData("FirstName", "LastName", "test@example.com", "+123", "", 50000, 12)] // Empty national id
    [InlineData("FirstName", "LastName", "test@example.com", "+123", "ID123", -1000, 12)] // Negative income
    [InlineData("FirstName", "LastName", "test@example.com", "+123", "ID123", 50000, 0)] // Zero term
    [InlineData("FirstName", "LastName", "test@example.com", "+123", "ID123", 50000, 72)] // Excess term
    public void SubmitApplication_WithInvalidData_ShouldFailValidation(
        string first, string last, string email, string phone, string id, decimal income, int term)
    {
        var dto = new SubmitApplicationDto
        {
            PropertyId = 1,
            UnitId = 2,
            ApplicantFirstName = first,
            ApplicantLastName = last,
            Email = email,
            PhoneNumber = phone,
            NationalId = id,
            AnnualIncome = income,
            LeaseTermMonths = term
        };

        var result = _submitValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ApproveApplication_WithValidData_ShouldPassValidation()
    {
        var dto = new ApproveApplicationDto
        {
            MonthlyRent = 8500m,
            SecurityDeposit = 8500m,
            PaymentDueDay = 1,
            Terms = "Standard 1-year agreement"
        };

        var result = _approveValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void RejectApplication_WithValidData_ShouldPassValidation()
    {
        var dto = new RejectApplicationDto
        {
            RejectionReason = "Credit score verification did not meet minimum underwriting criteria.",
            ReviewNotes = "Applicant informed by phone."
        };

        var result = _rejectValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void RejectApplication_WithoutReason_ShouldFailValidation()
    {
        var dto = new RejectApplicationDto
        {
            RejectionReason = ""
        };

        var result = _rejectValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }
}
