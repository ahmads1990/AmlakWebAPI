using FluentAssertions;
using Amlak.Application.DTOs.Units;
using Amlak.Application.Validators.Units;
using Amlak.Domain.Common;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class UnitValidatorTests
{
    private readonly CreateUnitDtoValidator _createValidator = new();
    private readonly UpdateUnitDtoValidator _updateValidator = new();
    private readonly ListUnitsDtoValidator _listValidator = new();
    private readonly UnitStatusUpdateDtoValidator _statusValidator = new();

    [Fact]
    public void CreateUnit_ValidData_ShouldPassValidation()
    {
        var dto = new CreateUnitDto
        {
            PropertyId = 1,
            UnitNumber = "101A",
            Type = UnitType.TwoBedroom,
            Status = UnitStatus.Available,
            Floor = 1,
            SizeSqFt = 850m,
            Bedrooms = 2,
            Bathrooms = 2,
            AskingRent = 1800m
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0, "101", 1200)] // Invalid PropertyId
    [InlineData(1, "", 1200)]    // Empty UnitNumber
    [InlineData(1, "101", 0)]    // Zero AskingRent
    [InlineData(1, "101", -500)] // Negative AskingRent
    public void CreateUnit_InvalidData_ShouldFailValidation(int propertyId, string unitNumber, decimal rent)
    {
        var dto = new CreateUnitDto
        {
            PropertyId = propertyId,
            UnitNumber = unitNumber,
            AskingRent = rent
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateUnit_InvalidId_ShouldFailValidation()
    {
        var dto = new UpdateUnitDto
        {
            Id = 0,
            PropertyId = 1,
            UnitNumber = "101",
            AskingRent = 1200m
        };

        var result = _updateValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUnitDto.Id));
    }

    [Fact]
    public void UnitStatusUpdate_InvalidUnitId_ShouldFailValidation()
    {
        var dto = new UnitStatusUpdateDto
        {
            UnitId = 0,
            NewStatus = UnitStatus.Occupied
        };

        var result = _statusValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ListUnits_MinRentGreaterThanMaxRent_ShouldFailValidation()
    {
        var dto = new ListUnitsDto
        {
            MinRent = 2000m,
            MaxRent = 1000m
        };

        var result = _listValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }
}
