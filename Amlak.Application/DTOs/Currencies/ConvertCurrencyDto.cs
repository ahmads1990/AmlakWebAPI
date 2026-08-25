namespace Amlak.Application.DTOs.Currencies;

public class ConvertCurrencyDto
{
    public decimal Amount { get; set; }
    public string FromCurrency { get; set; } = string.Empty;
    public string ToCurrency { get; set; } = "USD";
}
