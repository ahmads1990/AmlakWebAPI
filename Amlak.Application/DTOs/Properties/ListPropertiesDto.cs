using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Properties;

public class ListPropertiesDto : BasePaginatedDto
{
    public PropertyType? Type { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
}
