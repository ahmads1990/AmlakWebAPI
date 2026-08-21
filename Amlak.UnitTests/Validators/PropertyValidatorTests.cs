using FluentAssertions;
using Amlak.Application.DTOs.Properties;
using Amlak.Application.Validators.Properties;
using Amlak.Domain.Common;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class PropertyValidatorTests
{
    private readonly CreatePropertyDtoValidator _createValidator = new();
    private readonly UpdatePropertyDtoValidator _updateValidator = new();
    private readonly ListPropertiesDtoValidator _listValidator = new();

    [Fact]
    public void CreateProperty_ValidData_ShouldPassValidation()
    {
        var dto = new CreatePropertyDto
        {
            Name = "Sunset Heights",
            Code = "SUNSET-01",
            Type = PropertyType.ResidentialApartments,
            NativeCurrency = "AED",
            Address = "Dubai Marina 123",
            City = "Dubai",
            Country = "United Arab Emirates"
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "SUNSET", "AED", "Address", "City", "Country")]
    [InlineData("Name", "", "AED", "Address", "City", "Country")]
    [InlineData("Name", "invalid code!", "AED", "Address", "City", "Country")]
    [InlineData("Name", "SUNSET", "TOOLONG", "Address", "City", "Country")]
    [InlineData("Name", "SUNSET", "AED", "", "City", "Country")]
    [InlineData("Name", "SUNSET", "AED", "Address", "", "Country")]
    [InlineData("Name", "SUNSET", "AED", "Address", "City", "")]
    public void CreateProperty_InvalidData_ShouldFailValidation(
        string name,
        string code,
        string currency,
        string address,
        string city,
        string country)
    {
        var dto = new CreatePropertyDto
        {
            Name = name,
            Code = code,
            NativeCurrency = currency,
            Address = address,
            City = city,
            Country = country
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateProperty_InvalidId_ShouldFailValidation()
    {
        var dto = new UpdatePropertyDto
        {
            Id = 0,
            Name = "Valid Name",
            Code = "CODE-1",
            NativeCurrency = "USD",
            Address = "Address",
            City = "City",
            Country = "Country"
        };

        var result = _updateValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdatePropertyDto.Id));
    }

    [Fact]
    public void ListProperties_InvalidPageSize_ShouldFailValidation()
    {
        var dto = new ListPropertiesDto
        {
            PageIndex = 1,
            PageSize = 0
        };

        var result = _listValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }
}
