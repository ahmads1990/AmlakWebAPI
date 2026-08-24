namespace Amlak.Application.DTOs.RentRoll;

public class RentRollSummaryDto
{
    public int? PropertyId { get; set; }
    public string? PropertyName { get; set; }
    public string NativeCurrency { get; set; } = "USD";

    public decimal TotalExpected { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal TotalOutstanding { get; set; }
    public decimal TotalOverdue { get; set; }
    public decimal CollectionRatePercentage { get; set; }

    public int TotalPaymentsCount { get; set; }
    public int PaidCount { get; set; }
    public int PartiallyPaidCount { get; set; }
    public int OverdueCount { get; set; }
    public int PendingCount { get; set; }
}
