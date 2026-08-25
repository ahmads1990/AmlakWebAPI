using FluentAssertions;
using Amlak.Application.DTOs.Currencies;
using Amlak.Application.Validators.Currencies;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class CurrencyValidatorTests
{
    private readonly SetExchangeRateDtoValidator _setRateValidator = new();
    private readonly ConvertCurrencyDtoValidator _convertValidator = new();

    [Fact]
    public void SetExchangeRate_WithValidData_ShouldPassValidation()
    {
        var dto = new SetExchangeRateDto
        {
            SourceCurrency = "AED",
            TargetCurrency = "USD",
            ExchangeRate = 0.2723m,
            Notes = "Standard peg rate"
        };

        var result = _setRateValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "USD", 1.0)] // Empty source currency
    [InlineData("US", "USD", 1.0)] // Too short source currency
    [InlineData("VERYLONGCURRENCYCODE", "USD", 1.0)] // Too long source currency
    [InlineData("AED", "", 1.0)] // Empty target currency
    [InlineData("AED", "USD", 0)] // Zero rate
    [InlineData("AED", "USD", -0.5)] // Negative rate
    public void SetExchangeRate_WithInvalidData_ShouldFailValidation(
        string source, string target, decimal rate)
    {
        var dto = new SetExchangeRateDto
        {
            SourceCurrency = source,
            TargetCurrency = target,
            ExchangeRate = rate
        };

        var result = _setRateValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ConvertCurrency_WithValidData_ShouldPassValidation()
    {
        var dto = new ConvertCurrencyDto
        {
            Amount = 1500m,
            FromCurrency = "AED",
            ToCurrency = "USD"
        };

        var result = _convertValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(-10, "AED", "USD")] // Negative amount
    [InlineData(100, "", "USD")] // Empty source
    [InlineData(100, "AED", "")] // Empty target
    public void ConvertCurrency_WithInvalidData_ShouldFailValidation(
        decimal amount, string from, string to)
    {
        var dto = new ConvertCurrencyDto
        {
            Amount = amount,
            FromCurrency = from,
            ToCurrency = to
        };

        var result = _convertValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }
}
