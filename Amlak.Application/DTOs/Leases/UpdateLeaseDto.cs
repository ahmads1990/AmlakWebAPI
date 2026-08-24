using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Leases;

public class UpdateLeaseDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal MonthlyRent { get; set; }
    public decimal SecurityDeposit { get; set; }
    public int PaymentDueDay { get; set; } = 1;
    public LeaseStatus Status { get; set; }
    public string? Terms { get; set; }
    public string? DocumentUrl { get; set; }
    public string? Notes { get; set; }
}
