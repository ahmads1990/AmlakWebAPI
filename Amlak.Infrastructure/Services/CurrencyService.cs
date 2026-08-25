using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;
using Amlak.Application;
using Amlak.Application.DTOs.Currencies;
using Amlak.Application.Interfaces;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class CurrencyService : ICurrencyService
{
    private readonly AppDbContext _context;
    private readonly ILogger<CurrencyService> _logger;

    // Standard static fallback conversion rates to USD
    private static readonly Dictionary<string, decimal> DefaultUsdRates = new(StringComparer.OrdinalIgnoreCase)
    {
        { "USD", 1.0m },
        { "AED", 0.2723m },
        { "GBP", 1.28m },
        { "EUR", 1.08m },
        { "SAR", 0.2666m },
        { "EGP", 0.0205m },
        { "KWD", 3.26m },
        { "QAR", 0.2747m },
        { "BHD", 2.65m },
        { "OMR", 2.60m }
    };

    public CurrencyService(AppDbContext context, ILogger<CurrencyService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<CurrencyRateDto>> GetAllRatesAsync(CancellationToken cancellationToken = default)
    {
        var dbRates = await _context.CurrencyRates
            .AsNoTracking()
            .OrderBy(c => c.SourceCurrency)
            .ProjectToType<CurrencyRateDto>()
            .ToListAsync(cancellationToken);

        if (dbRates.Any())
        {
            return dbRates;
        }

        // Return default rates if table not yet seeded
        return DefaultUsdRates.Select(kv => new CurrencyRateDto
        {
            SourceCurrency = kv.Key,
            TargetCurrency = "USD",
            ExchangeRate = kv.Value,
            EffectiveDate = DateTime.UtcNow,
            Notes = "Default system static rate"
        });
    }

    public async Task<decimal> GetExchangeRateAsync(
        string sourceCurrency,
        string targetCurrency = "USD",
        CancellationToken cancellationToken = default)
    {
        var src = (sourceCurrency ?? "USD").Trim().ToUpperInvariant();
        var tgt = (targetCurrency ?? "USD").Trim().ToUpperInvariant();

        if (src == tgt)
        {
            return 1.0m;
        }

        // 1. Direct rate in database (Source -> Target)
        var directRate = await _context.CurrencyRates
            .AsNoTracking()
            .Where(r => r.SourceCurrency.ToUpper() == src && r.TargetCurrency.ToUpper() == tgt)
            .OrderByDescending(r => r.EffectiveDate)
            .Select(r => (decimal?)r.ExchangeRate)
            .FirstOrDefaultAsync(cancellationToken);

        if (directRate.HasValue && directRate.Value > 0)
        {
            return directRate.Value;
        }

        // 2. Inverse rate in database (Target -> Source)
        var inverseRate = await _context.CurrencyRates
            .AsNoTracking()
            .Where(r => r.SourceCurrency.ToUpper() == tgt && r.TargetCurrency.ToUpper() == src)
            .OrderByDescending(r => r.EffectiveDate)
            .Select(r => (decimal?)r.ExchangeRate)
            .FirstOrDefaultAsync(cancellationToken);

        if (inverseRate.HasValue && inverseRate.Value > 0)
        {
            return Math.Round(1.0m / inverseRate.Value, 6);
        }

        // 3. Fallback via Default USD cross-rates
        if (tgt == "USD" && DefaultUsdRates.TryGetValue(src, out var fallbackUsdRate))
        {
            return fallbackUsdRate;
        }

        if (src == "USD" && DefaultUsdRates.TryGetValue(tgt, out var targetUsdRate) && targetUsdRate > 0)
        {
            return Math.Round(1.0m / targetUsdRate, 6);
        }

        if (DefaultUsdRates.TryGetValue(src, out var sRate) &&
            DefaultUsdRates.TryGetValue(tgt, out var tRate) &&
            tRate > 0)
        {
            return Math.Round(sRate / tRate, 6);
        }

        _logger.LogWarning("Unknown currency pair {Source} to {Target}. Defaulting exchange rate to 1.0", src, tgt);
        return 1.0m;
    }

    public async Task<(CurrencyOperationResult Result, ConvertedAmountDto? Data)> ConvertAmountAsync(
        ConvertCurrencyDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto.Amount < 0)
        {
            return (CurrencyOperationResult.InvalidRate, null);
        }

        var rate = await GetExchangeRateAsync(dto.FromCurrency, dto.ToCurrency, cancellationToken);
        var convertedAmount = Math.Round(dto.Amount * rate, 2);

        var data = new ConvertedAmountDto
        {
            OriginalAmount = dto.Amount,
            FromCurrency = (dto.FromCurrency ?? "USD").ToUpperInvariant(),
            TargetCurrency = (dto.ToCurrency ?? "USD").ToUpperInvariant(),
            ExchangeRate = rate,
            ConvertedAmount = convertedAmount,
            CalculatedAt = DateTime.UtcNow
        };

        return (CurrencyOperationResult.Success, data);
    }

    public async Task<decimal> NormalizeToUSDAsync(
        decimal amount,
        string sourceCurrency,
        CancellationToken cancellationToken = default)
    {
        if (amount == 0)
        {
            return 0m;
        }

        var src = (sourceCurrency ?? "USD").Trim().ToUpperInvariant();
        if (src == "USD")
        {
            return Math.Round(amount, 2);
        }

        var rate = await GetExchangeRateAsync(src, "USD", cancellationToken);
        return Math.Round(amount * rate, 2);
    }

    public async Task<(CurrencyOperationResult Result, CurrencyRateDto? Data)> SetExchangeRateAsync(
        SetExchangeRateDto dto,
        CancellationToken cancellationToken = default)
    {
        var src = (dto.SourceCurrency ?? string.Empty).Trim().ToUpperInvariant();
        var tgt = (dto.TargetCurrency ?? "USD").Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(src) || string.IsNullOrWhiteSpace(tgt))
        {
            return (CurrencyOperationResult.InvalidCurrencyCode, null);
        }

        if (dto.ExchangeRate <= 0)
        {
            return (CurrencyOperationResult.InvalidRate, null);
        }

        var existingRate = await _context.CurrencyRates
            .FirstOrDefaultAsync(r => r.SourceCurrency.ToUpper() == src && r.TargetCurrency.ToUpper() == tgt, cancellationToken);

        if (existingRate != null)
        {
            existingRate.ExchangeRate = dto.ExchangeRate;
            existingRate.EffectiveDate = DateTime.UtcNow;
            existingRate.Notes = dto.Notes;
        }
        else
        {
            existingRate = new CurrencyRate
            {
                SourceCurrency = src,
                TargetCurrency = tgt,
                ExchangeRate = dto.ExchangeRate,
                EffectiveDate = DateTime.UtcNow,
                Notes = dto.Notes
            };

            await _context.CurrencyRates.AddAsync(existingRate, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Set exchange rate {Source}/{Target} = {Rate}", src, tgt, dto.ExchangeRate);

        return (CurrencyOperationResult.Success, existingRate.Adapt<CurrencyRateDto>());
    }

    public async Task EnsureDefaultRatesSeededAsync(CancellationToken cancellationToken = default)
    {
        var existingCodes = await _context.CurrencyRates
            .Where(r => r.TargetCurrency == "USD")
            .Select(r => r.SourceCurrency.ToUpper())
            .ToListAsync(cancellationToken);

        var toAdd = new List<CurrencyRate>();
        var now = DateTime.UtcNow;

        foreach (var (sourceCode, rate) in DefaultUsdRates)
        {
            if (!existingCodes.Contains(sourceCode.ToUpper()))
            {
                toAdd.Add(new CurrencyRate
                {
                    SourceCurrency = sourceCode.ToUpper(),
                    TargetCurrency = "USD",
                    ExchangeRate = rate,
                    EffectiveDate = now,
                    Notes = $"Default seed rate for {sourceCode}/USD"
                });
            }
        }

        if (toAdd.Any())
        {
            await _context.CurrencyRates.AddRangeAsync(toAdd, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Seeded {Count} default currency exchange rates.", toAdd.Count);
        }
    }
}
