using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Currencies;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class CurrenciesController : BaseController
{
    private readonly ICurrencyService _currencyService;

    public CurrenciesController(ICurrencyService currencyService)
    {
        _currencyService = currencyService;
    }

    /// <summary>
    /// Retrieves all active currency exchange rates against base portfolio currency (USD).
    /// </summary>
    [HttpGet("rates")]
    [ProducesResponseType(typeof(SuccessResponse<IEnumerable<CurrencyRateDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CurrencyRateDto>>>> GetAllRates(CancellationToken cancellationToken)
    {
        var rates = await _currencyService.GetAllRatesAsync(cancellationToken);
        return Ok(new SuccessResponse<IEnumerable<CurrencyRateDto>>(rates));
    }

    /// <summary>
    /// Retrieves the exchange rate for a specific currency pair (e.g., AED to USD).
    /// </summary>
    [HttpGet("rate")]
    [ProducesResponseType(typeof(SuccessResponse<decimal>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<decimal>>> GetRate(
        [FromQuery] string sourceCurrency,
        [FromQuery] string targetCurrency = "USD",
        CancellationToken cancellationToken = default)
    {
        var rate = await _currencyService.GetExchangeRateAsync(sourceCurrency, targetCurrency, cancellationToken);
        return Ok(new SuccessResponse<decimal>(rate));
    }

    /// <summary>
    /// Converts an amount from one currency to another using the latest exchange rates.
    /// </summary>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(SuccessResponse<ConvertedAmountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<ConvertedAmountDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<ConvertedAmountDto>>> Convert(
        [FromBody] ConvertCurrencyDto dto,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _currencyService.ConvertAmountAsync(dto, cancellationToken);

        return result switch
        {
            CurrencyOperationResult.Success => Ok(new SuccessResponse<ConvertedAmountDto>(data!)),
            _ => BadRequest(new ErrorResponse<ConvertedAmountDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Updates or inserts a currency exchange rate.
    /// </summary>
    [HttpPost("rates")]
    [ProducesResponseType(typeof(SuccessResponse<CurrencyRateDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<CurrencyRateDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CurrencyRateDto>>> SetRate(
        [FromBody] SetExchangeRateDto dto,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _currencyService.SetExchangeRateAsync(dto, cancellationToken);

        return result switch
        {
            CurrencyOperationResult.Success => Ok(new SuccessResponse<CurrencyRateDto>(data!, "Currency exchange rate updated successfully.")),
            _ => BadRequest(new ErrorResponse<CurrencyRateDto>(result.ToApiErrorCode()))
        };
    }
}
