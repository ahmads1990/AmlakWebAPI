using Amlak.Domain.Common;

namespace Amlak.Domain.Entities;

public class RentPayment : BaseModel
{
    public int LeaseId { get; set; }
    public Lease Lease { get; set; } = null!;

    public DateTime BillingPeriodStart { get; set; }
    public DateTime BillingPeriodEnd { get; set; }
    public DateTime DueDate { get; set; }

    public decimal ExpectedAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal Balance { get; set; }

    public DateTime? PaymentDate { get; set; }
    public RentPaymentStatus Status { get; set; } = RentPaymentStatus.Pending;
    public PaymentMethod? PaymentMethod { get; set; }
    public string? TransactionReference { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? Notes { get; set; }
}
