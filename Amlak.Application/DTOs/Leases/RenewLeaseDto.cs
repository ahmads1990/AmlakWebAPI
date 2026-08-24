namespace Amlak.Application.DTOs.Leases;

public class RenewLeaseDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal? EscalationPercentage { get; set; }
    public decimal? NewMonthlyRent { get; set; }
    public decimal? SecurityDeposit { get; set; }
    public int? PaymentDueDay { get; set; }
    public string? Terms { get; set; }
    public string? DocumentUrl { get; set; }
    public string? Notes { get; set; }
}
