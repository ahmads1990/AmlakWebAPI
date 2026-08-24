using FluentAssertions;
using Amlak.Application.DTOs.Tenants;
using Amlak.Application.Validators.Tenants;
using Amlak.Domain.Common;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class TenantValidatorTests
{
    private readonly CreateTenantDtoValidator _createValidator = new();
    private readonly UpdateTenantDtoValidator _updateValidator = new();
    private readonly ListTenantsDtoValidator _listValidator = new();

    [Fact]
    public void CreateTenant_ValidData_ShouldPassValidation()
    {
        var dto = new CreateTenantDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+971501112233",
            NationalId = "784-1990-1234567-1",
            Status = TenantStatus.Active,
            EmergencyContactName = "Jane Doe",
            EmergencyContactPhone = "+971501112234"
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "Doe", "john@example.com", "+12345", "ID123")] // Empty FirstName
    [InlineData("John", "", "john@example.com", "+12345", "ID123")] // Empty LastName
    [InlineData("John", "Doe", "not-an-email", "+12345", "ID123")]   // Invalid Email
    [InlineData("John", "Doe", "john@example.com", "", "ID123")]    // Empty PhoneNumber
    [InlineData("John", "Doe", "john@example.com", "+12345", "")]   // Empty NationalId
    public void CreateTenant_InvalidData_ShouldFailValidation(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string nationalId)
    {
        var dto = new CreateTenantDto
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhoneNumber = phoneNumber,
            NationalId = nationalId
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateTenant_FutureDateOfBirth_ShouldFailValidation()
    {
        var dto = new CreateTenantDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+123456789",
            NationalId = "ID123",
            DateOfBirth = DateTime.UtcNow.AddYears(1)
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateTenantDto.DateOfBirth));
    }

    [Fact]
    public void ListTenants_InvalidPagination_ShouldFailValidation()
    {
        var dto = new ListTenantsDto
        {
            PageIndex = 0,
            PageSize = 500
        };

        var result = _listValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }
}
