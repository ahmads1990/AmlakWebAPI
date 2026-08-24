using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Expenses;

public class ListExpensesDto : BasePaginatedDto
{
    public int? PropertyId { get; set; }
    public int? UnitId { get; set; }
    public int? VendorId { get; set; }
    public int? MaintenanceTicketId { get; set; }
    public ExpenseCategory? Category { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
