using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Properties;

public class PropertyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public PropertyType Type { get; set; }
    public string TypeName => Type.ToString();
    public string NativeCurrency { get; set; } = "USD";
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int TotalUnitsCount { get; set; }
    public DateTime CreatedDate { get; set; }
}
