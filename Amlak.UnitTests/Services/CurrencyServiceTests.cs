using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Currencies;
using Amlak.Application.Interfaces;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class CurrencyServiceTests
{
    private readonly ILogger<CurrencyService> _logger = Substitute.For<ILogger<CurrencyService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public CurrencyServiceTests()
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
    public async Task GetExchangeRate_WithDefaultRates_ShouldReturnAccurateRates()
    {
        using var context = CreateDbContext();
        var service = new CurrencyService(context, _logger);

        var aedRate = await service.GetExchangeRateAsync("AED", "USD");
        var gbpRate = await service.GetExchangeRateAsync("GBP", "USD");
        var usdRate = await service.GetExchangeRateAsync("USD", "USD");

        aedRate.Should().Be(0.2723m);
        gbpRate.Should().Be(1.28m);
        usdRate.Should().Be(1.0m);
    }

    [Fact]
    public async Task ConvertAmount_FromAedToUsd_ShouldCalculateAccurately()
    {
        using var context = CreateDbContext();
        var service = new CurrencyService(context, _logger);

        var dto = new ConvertCurrencyDto
        {
            Amount = 10000m,
            FromCurrency = "AED",
            ToCurrency = "USD"
        };

        var (result, data) = await service.ConvertAmountAsync(dto);

        result.Should().Be(CurrencyOperationResult.Success);
        data.Should().NotBeNull();
        data!.ConvertedAmount.Should().Be(2723.00m); // 10,000 * 0.2723
        data.FromCurrency.Should().Be("AED");
        data.TargetCurrency.Should().Be("USD");
    }

    [Fact]
    public async Task SetExchangeRate_ShouldInsertAndOverrideRatesSuccessfully()
    {
        using var context = CreateDbContext();
        var service = new CurrencyService(context, _logger);

        var setDto = new SetExchangeRateDto
        {
            SourceCurrency = "EUR",
            TargetCurrency = "USD",
            ExchangeRate = 1.105m,
            Notes = "Updated European Central Bank fix"
        };

        var (result, created) = await service.SetExchangeRateAsync(setDto);

        result.Should().Be(CurrencyOperationResult.Success);
        created.Should().NotBeNull();
        created!.ExchangeRate.Should().Be(1.105m);

        // Verify retrieval picks up the database record
        var updatedRate = await service.GetExchangeRateAsync("EUR", "USD");
        updatedRate.Should().Be(1.105m);
    }

    [Fact]
    public async Task NormalizeToUSD_ShouldNormalizeDiverseCurrenciesProperly()
    {
        using var context = CreateDbContext();
        var service = new CurrencyService(context, _logger);

        var gbpConverted = await service.NormalizeToUSDAsync(2500m, "GBP");
        var aedConverted = await service.NormalizeToUSDAsync(35000m, "AED");
        var usdOriginal = await service.NormalizeToUSDAsync(5000m, "USD");

        gbpConverted.Should().Be(3200.00m); // 2500 * 1.28
        aedConverted.Should().Be(9530.50m); // 35000 * 0.2723
        usdOriginal.Should().Be(5000.00m);
    }
}
