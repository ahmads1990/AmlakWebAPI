namespace Amlak.Application.DTOs.Dashboard;

public class ExecutiveDashboardOverviewDto
{
    public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;
    public string BaseCurrency { get; set; } = "USD";
    public int TotalProperties { get; set; }
    public int TotalUnits { get; set; }
    public int TotalOccupiedUnits { get; set; }
    public decimal OverallOccupancyRate => TotalUnits > 0
        ? Math.Round(((decimal)TotalOccupiedUnits / TotalUnits) * 100, 2)
        : 0m;

    public ActionRadarDto ActionRadar { get; set; } = new();
    public PortfolioCashFlowDto CashFlow { get; set; } = new();
    public VacancyLossDto VacancyLoss { get; set; } = new();
    public List<PropertyHealthScorecardDto> Scorecards { get; set; } = new();
}
