using Amlak.Domain.Common;

namespace Amlak.Domain.Entities;

public class PropertyExpense : BaseModel
{
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public int? UnitId { get; set; }
    public Unit? Unit { get; set; }

    public int? MaintenanceTicketId { get; set; }
    public MaintenanceTicket? MaintenanceTicket { get; set; }

    public int? VendorId { get; set; }
    public Vendor? Vendor { get; set; }

    public string Title { get; set; } = string.Empty;
    public ExpenseCategory Category { get; set; } = ExpenseCategory.Other;
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
    public PaymentMethod? PaymentMethod { get; set; }
    public string? ReceiptUrl { get; set; }
    public string? Notes { get; set; }
}
