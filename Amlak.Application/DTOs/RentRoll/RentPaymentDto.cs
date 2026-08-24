using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.RentRoll;

public class RentPaymentDto
{
    public int Id { get; set; }

    public int LeaseId { get; set; }

    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;

    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string PropertyCode { get; set; } = string.Empty;
    public string NativeCurrency { get; set; } = "USD";

    public int TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;

    public DateTime BillingPeriodStart { get; set; }
    public DateTime BillingPeriodEnd { get; set; }
    public DateTime DueDate { get; set; }

    public decimal ExpectedAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal Balance { get; set; }

    public DateTime? PaymentDate { get; set; }
    public RentPaymentStatus Status { get; set; }
    public string StatusName => Status.ToString();

    public PaymentMethod? PaymentMethod { get; set; }
    public string? PaymentMethodName => PaymentMethod?.ToString();

    public string? TransactionReference { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? Notes { get; set; }
}
