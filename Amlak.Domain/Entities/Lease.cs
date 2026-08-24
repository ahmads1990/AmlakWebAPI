using Amlak.Domain.Common;

namespace Amlak.Domain.Entities;

public class Lease : BaseModel
{
    public int UnitId { get; set; }
    public Unit Unit { get; set; } = null!;

    public int TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal MonthlyRent { get; set; }
    public decimal SecurityDeposit { get; set; }
    public int PaymentDueDay { get; set; } = 1;
    public LeaseStatus Status { get; set; } = LeaseStatus.Active;
    public string? Terms { get; set; }
    public string? DocumentUrl { get; set; }
    public string? Notes { get; set; }

    public ICollection<RentPayment> RentPayments { get; set; } = new List<RentPayment>();
}
