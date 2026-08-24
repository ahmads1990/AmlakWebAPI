using Amlak.Domain.Common;

namespace Amlak.Domain.Entities;

public class Unit : BaseModel
{
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public string UnitNumber { get; set; } = string.Empty;
    public UnitType Type { get; set; } = UnitType.OneBedroom;
    public UnitStatus Status { get; set; } = UnitStatus.Available;
    public int Floor { get; set; } = 1;
    public decimal SizeSqFt { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public decimal AskingRent { get; set; }
    public DateTime? VacantSince { get; set; }
    public string? Description { get; set; }
    public string? Amenities { get; set; }
    public string? ImageUrl { get; set; }

    public ICollection<Lease> Leases { get; set; } = new List<Lease>();
}
