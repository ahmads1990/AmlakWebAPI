using Amlak.Domain.Common;

namespace Amlak.Domain.Entities;

public class Property : BaseModel
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public PropertyType Type { get; set; } = PropertyType.ResidentialApartments;
    public string NativeCurrency { get; set; } = "USD";
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int TotalUnitsCount { get; set; }

    public ICollection<Unit> Units { get; set; } = new List<Unit>();
}
