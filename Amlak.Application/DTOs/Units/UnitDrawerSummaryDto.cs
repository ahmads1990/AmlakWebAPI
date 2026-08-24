using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Units;

public class UnitDrawerSummaryDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string PropertyCode { get; set; } = string.Empty;
    public string NativeCurrency { get; set; } = "USD";
    public string PropertyAddress { get; set; } = string.Empty;

    public string UnitNumber { get; set; } = string.Empty;
    public UnitType Type { get; set; }
    public string TypeName => Type.ToString();
    public UnitStatus Status { get; set; }
    public string StatusName => Status.ToString();

    public int Floor { get; set; }
    public decimal SizeSqFt { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public decimal AskingRent { get; set; }

    public DateTime? VacantSince { get; set; }
    public int DaysVacant { get; set; }
    public decimal CumulativeVacancyLoss { get; set; }

    public string? Description { get; set; }
    public string? Amenities { get; set; }
    public string? ImageUrl { get; set; }

    public int? ActiveLeaseId { get; set; }
    public string? ActiveTenantName { get; set; }
    public decimal? ActiveLeaseRent { get; set; }
    public DateTime? ActiveLeaseEndDate { get; set; }
}
