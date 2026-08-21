using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Properties;

public class PropertySummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public PropertyType Type { get; set; }
    public string NativeCurrency { get; set; } = "USD";
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int TotalUnits { get; set; }
    public int OccupiedUnits { get; set; }
    public int VacantUnits { get; set; }
    public int TurnoverUnits { get; set; }
    public double OccupancyRate { get; set; }
    public decimal TotalAskingRent { get; set; }
    public int ActiveLeasesCount { get; set; }
}
