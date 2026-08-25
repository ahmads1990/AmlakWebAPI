using Amlak.Application.DTOs.Currencies;

namespace Amlak.Application.Interfaces;

public interface ICurrencyService
{
    Task<IEnumerable<CurrencyRateDto>> GetAllRatesAsync(CancellationToken cancellationToken = default);
    Task<decimal> GetExchangeRateAsync(string sourceCurrency, string targetCurrency = "USD", CancellationToken cancellationToken = default);
    Task<(CurrencyOperationResult Result, ConvertedAmountDto? Data)> ConvertAmountAsync(ConvertCurrencyDto dto, CancellationToken cancellationToken = default);
    Task<decimal> NormalizeToUSDAsync(decimal amount, string sourceCurrency, CancellationToken cancellationToken = default);
    Task<(CurrencyOperationResult Result, CurrencyRateDto? Data)> SetExchangeRateAsync(SetExchangeRateDto dto, CancellationToken cancellationToken = default);
    Task EnsureDefaultRatesSeededAsync(CancellationToken cancellationToken = default);
}
