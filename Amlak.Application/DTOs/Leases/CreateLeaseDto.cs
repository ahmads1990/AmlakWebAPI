using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Leases;

public class CreateLeaseDto
{
    public int UnitId { get; set; }
    public int TenantId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal MonthlyRent { get; set; }
    public decimal SecurityDeposit { get; set; }
    public int PaymentDueDay { get; set; } = 1;
    public LeaseStatus Status { get; set; } = LeaseStatus.Active;
    public string? Terms { get; set; }
    public string? DocumentUrl { get; set; }
    public string? Notes { get; set; }
}
