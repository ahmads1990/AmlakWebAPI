using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Expenses;

public class CreateExpenseDto
{
    public int PropertyId { get; set; }
    public int? UnitId { get; set; }
    public int? MaintenanceTicketId { get; set; }
    public int? VendorId { get; set; }

    public string Title { get; set; } = string.Empty;
    public ExpenseCategory Category { get; set; } = ExpenseCategory.Other;
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
    public PaymentMethod? PaymentMethod { get; set; }
    public string? ReceiptUrl { get; set; }
    public string? Notes { get; set; }
}
