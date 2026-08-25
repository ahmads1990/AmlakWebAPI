namespace Amlak.Application.DTOs.Currencies;

public class ConvertedAmountDto
{
    public decimal OriginalAmount { get; set; }
    public string FromCurrency { get; set; } = string.Empty;
    public string TargetCurrency { get; set; } = string.Empty;
    public decimal ExchangeRate { get; set; }
    public decimal ConvertedAmount { get; set; }
    public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;
}
