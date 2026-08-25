namespace Amlak.Application.DTOs.Dashboard;

public class PropertyHealthScorecardDto
{
    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string PropertyCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string NativeCurrency { get; set; } = string.Empty;

    public int TotalUnits { get; set; }
    public int OccupiedUnits { get; set; }
    public decimal OccupancyRatePercent { get; set; }

    public decimal TotalRevenueNative { get; set; }
    public decimal TotalExpensesNative { get; set; }
    public decimal NOINative { get; set; }

    public decimal TotalRevenueUSD { get; set; }
    public decimal TotalExpensesUSD { get; set; }
    public decimal NOIUSD { get; set; }

    public decimal CollectionRatePercent { get; set; }
    public int OpenTicketsCount { get; set; }
    public int EmergencyTicketsCount { get; set; }

    public int HealthScore { get; set; } // 0 - 100
    public string HealthGrade { get; set; } = "B"; // "A", "B", "C", "F"
    public string SummaryNotes { get; set; } = string.Empty;
}
