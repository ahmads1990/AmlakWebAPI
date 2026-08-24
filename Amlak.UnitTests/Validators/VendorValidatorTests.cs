using FluentAssertions;
using Amlak.Application.DTOs.Vendors;
using Amlak.Application.Validators.Vendors;
using Amlak.Domain.Common;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class VendorValidatorTests
{
    private readonly CreateVendorDtoValidator _createValidator = new();
    private readonly UpdateVendorDtoValidator _updateValidator = new();
    private readonly ListVendorsDtoValidator _listValidator = new();

    [Fact]
    public void CreateVendor_WithValidData_ShouldPassValidation()
    {
        var dto = new CreateVendorDto
        {
            CompanyName = "Apex Plumbing Services",
            ContactPerson = "John Miller",
            Email = "john@apexplumbing.com",
            PhoneNumber = "+1-555-0199",
            Specialty = VendorSpecialty.Plumbing,
            Rating = 4.8m,
            IsActive = true
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "John", "john@test.com", "+123456")] // Empty CompanyName
    [InlineData("Apex", "", "john@test.com", "+123456")] // Empty ContactPerson
    [InlineData("Apex", "John", "invalid-email", "+123456")] // Invalid Email
    [InlineData("Apex", "John", "john@test.com", "")] // Empty Phone
    public void CreateVendor_WithInvalidFields_ShouldFailValidation(
        string companyName, string contactPerson, string email, string phone)
    {
        var dto = new CreateVendorDto
        {
            CompanyName = companyName,
            ContactPerson = contactPerson,
            Email = email,
            PhoneNumber = phone,
            Specialty = VendorSpecialty.Plumbing
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData(0.5)]
    [InlineData(5.5)]
    public void CreateVendor_WithInvalidRating_ShouldFailValidation(decimal rating)
    {
        var dto = new CreateVendorDto
        {
            CompanyName = "Volt Masters",
            ContactPerson = "David Sparks",
            Email = "david@voltmasters.com",
            PhoneNumber = "+123456",
            Specialty = VendorSpecialty.Electrical,
            Rating = rating
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Rating");
    }

    [Fact]
    public void UpdateVendor_WithValidData_ShouldPassValidation()
    {
        var dto = new UpdateVendorDto
        {
            CompanyName = "Volt Masters LLC",
            ContactPerson = "David Sparks",
            Email = "david@voltmasters.com",
            PhoneNumber = "+123456",
            Specialty = VendorSpecialty.Electrical,
            Rating = 4.9m,
            IsActive = true
        };

        var result = _updateValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ListVendors_WithValidPagination_ShouldPassValidation()
    {
        var dto = new ListVendorsDto
        {
            PageIndex = 1,
            PageSize = 20,
            Specialty = VendorSpecialty.HVAC,
            MinRating = 4.0m
        };

        var result = _listValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0, 10)] // Invalid PageIndex
    [InlineData(1, 0)]  // Invalid PageSize
    [InlineData(1, 150)] // PageSize > 100
    public void ListVendors_WithInvalidPagination_ShouldFailValidation(int pageIndex, int pageSize)
    {
        var dto = new ListVendorsDto
        {
            PageIndex = pageIndex,
            PageSize = pageSize
        };

        var result = _listValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }
}
