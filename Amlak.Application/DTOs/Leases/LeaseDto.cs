using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Leases;

public class LeaseDto
{
    public int Id { get; set; }

    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;

    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string PropertyCode { get; set; } = string.Empty;
    public string NativeCurrency { get; set; } = "USD";

    public int TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string TenantEmail { get; set; } = string.Empty;
    public string TenantPhone { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal MonthlyRent { get; set; }
    public decimal SecurityDeposit { get; set; }
    public int PaymentDueDay { get; set; } = 1;
    public LeaseStatus Status { get; set; }
    public string StatusName => Status.ToString();
    public string? Terms { get; set; }
    public string? DocumentUrl { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedDate { get; set; }
}
