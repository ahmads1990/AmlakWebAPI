using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Expenses;

public class UpdateExpenseDto
{
    public string Title { get; set; } = string.Empty;
    public ExpenseCategory Category { get; set; }
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public string? ReceiptUrl { get; set; }
    public string? Notes { get; set; }
}
