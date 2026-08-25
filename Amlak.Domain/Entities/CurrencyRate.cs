using Amlak.Domain.Common;

namespace Amlak.Domain.Entities;

public class CurrencyRate : BaseModel
{
    public string SourceCurrency { get; set; } = string.Empty;
    public string TargetCurrency { get; set; } = "USD";
    public decimal ExchangeRate { get; set; }
    public DateTime EffectiveDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
}
