using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Properties;

public class UpdatePropertyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public PropertyType Type { get; set; }
    public string NativeCurrency { get; set; } = "USD";
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
}
