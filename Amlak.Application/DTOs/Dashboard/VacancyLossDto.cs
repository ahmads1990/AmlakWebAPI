namespace Amlak.Application.DTOs.Dashboard;

public class VacancyLossDto
{
    public int TotalVacantUnits { get; set; }
    public int CumulativeDaysVacant { get; set; }
    public decimal TotalEstimatedLossUSD { get; set; }
    public List<VacantUnitLossItemDto> VacantUnits { get; set; } = new();
}

public class VacantUnitLossItemDto
{
    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string PropertyCode { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public string UnitType { get; set; } = string.Empty;
    public decimal AskingRentNative { get; set; }
    public string NativeCurrency { get; set; } = string.Empty;
    public DateTime? VacantSince { get; set; }
    public int DaysVacant { get; set; }
    public decimal DailyLossUSD { get; set; }
    public decimal EstimatedLossUSD { get; set; }
}
