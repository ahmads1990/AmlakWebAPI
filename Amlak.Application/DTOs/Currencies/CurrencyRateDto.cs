namespace Amlak.Application.DTOs.Currencies;

public class CurrencyRateDto
{
    public int Id { get; set; }
    public string SourceCurrency { get; set; } = string.Empty;
    public string TargetCurrency { get; set; } = string.Empty;
    public decimal ExchangeRate { get; set; }
    public DateTime EffectiveDate { get; set; }
    public string? Notes { get; set; }
}
