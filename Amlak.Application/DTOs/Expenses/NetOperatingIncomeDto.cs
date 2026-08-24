namespace Amlak.Application.DTOs.Expenses;

public class NetOperatingIncomeDto
{
    public int? PropertyId { get; set; }
    public string? PropertyName { get; set; }
    public string Currency { get; set; } = "USD";
    public string Period { get; set; } = "All-Time";
    public decimal TotalRevenue { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetOperatingIncome => TotalRevenue - TotalExpenses;
    public decimal OperatingExpenseRatio => TotalRevenue > 0
        ? Math.Round((TotalExpenses / TotalRevenue) * 100m, 2)
        : 0m;
    public Dictionary<string, decimal> ExpensesByCategory { get; set; } = new();
    public int TotalExpenseRecords { get; set; }
}
