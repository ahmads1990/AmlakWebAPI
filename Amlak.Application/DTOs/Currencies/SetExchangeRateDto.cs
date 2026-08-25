namespace Amlak.Application.DTOs.Currencies;

public class SetExchangeRateDto
{
    public string SourceCurrency { get; set; } = string.Empty;
    public string TargetCurrency { get; set; } = "USD";
    public decimal ExchangeRate { get; set; }
    public string? Notes { get; set; }
}
