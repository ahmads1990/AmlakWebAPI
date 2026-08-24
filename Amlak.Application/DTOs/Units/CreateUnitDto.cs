using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Units;

public class CreateUnitDto
{
    public int PropertyId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public UnitType Type { get; set; } = UnitType.OneBedroom;
    public UnitStatus Status { get; set; } = UnitStatus.Available;
    public int Floor { get; set; } = 1;
    public decimal SizeSqFt { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; } = 1;
    public decimal AskingRent { get; set; }
    public string? Description { get; set; }
    public string? Amenities { get; set; }
    public string? ImageUrl { get; set; }
}
