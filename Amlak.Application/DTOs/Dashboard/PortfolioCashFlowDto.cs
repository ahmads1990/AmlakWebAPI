namespace Amlak.Application.DTOs.Dashboard;

public class PortfolioCashFlowDto
{
    public string Period { get; set; } = "All-Time";
    public string BaseCurrency { get; set; } = "USD";
    public decimal TotalExpectedRentUSD { get; set; }
    public decimal TotalCollectedRentUSD { get; set; }
    public decimal CollectionRatePercent => TotalExpectedRentUSD > 0
        ? Math.Round((TotalCollectedRentUSD / TotalExpectedRentUSD) * 100, 2)
        : 0m;
    public decimal TotalOperatingExpensesUSD { get; set; }
    public decimal NetOperatingIncomeUSD => TotalCollectedRentUSD - TotalOperatingExpensesUSD;
    public decimal OperatingExpenseRatio => TotalCollectedRentUSD > 0
        ? Math.Round((TotalOperatingExpensesUSD / TotalCollectedRentUSD) * 100, 2)
        : 0m;
    public List<MonthlyCashFlowTrendDto> MonthlyTrends { get; set; } = new();
}

public class MonthlyCashFlowTrendDto
{
    public string Month { get; set; } = string.Empty; // Format: "YYYY-MM"
    public decimal ExpectedRentUSD { get; set; }
    public decimal CollectedRentUSD { get; set; }
    public decimal OperatingExpensesUSD { get; set; }
    public decimal NetOperatingIncomeUSD => CollectedRentUSD - OperatingExpensesUSD;
}
