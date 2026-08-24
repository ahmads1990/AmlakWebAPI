using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Units;

public class UnitDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string PropertyCode { get; set; } = string.Empty;
    public string NativeCurrency { get; set; } = "USD";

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
    public int DaysVacant => (Status == UnitStatus.Available || Status == UnitStatus.Turnover) && VacantSince.HasValue
        ? Math.Max(0, (int)(DateTime.UtcNow - VacantSince.Value).TotalDays)
        : 0;

    public decimal CumulativeVacancyLoss => DaysVacant > 0
        ? Math.Round(DaysVacant * (AskingRent / 30.0m), 2)
        : 0m;

    public string? Description { get; set; }
    public string? Amenities { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedDate { get; set; }
}
