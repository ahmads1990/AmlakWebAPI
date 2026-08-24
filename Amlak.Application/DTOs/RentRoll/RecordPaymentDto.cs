using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.RentRoll;

public class RecordPaymentDto
{
    public int RentPaymentId { get; set; }
    public decimal PaymentAmount { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.BankTransfer;
    public string? TransactionReference { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? Notes { get; set; }
}
