using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Expenses;

public class PropertyExpenseDto
{
    public int Id { get; set; }

    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string PropertyCode { get; set; } = string.Empty;
    public string NativeCurrency { get; set; } = string.Empty;

    public int? UnitId { get; set; }
    public string? UnitNumber { get; set; }

    public int? MaintenanceTicketId { get; set; }
    public string? MaintenanceTicketTitle { get; set; }

    public int? VendorId { get; set; }
    public string? VendorCompanyName { get; set; }

    public string Title { get; set; } = string.Empty;
    public ExpenseCategory Category { get; set; }
    public string CategoryName => Category.ToString();
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public string? PaymentMethodName => PaymentMethod?.ToString();
    public string? ReceiptUrl { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedDate { get; set; }
}
