using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Units;

public class ListUnitsDto : BasePaginatedDto
{
    public int? PropertyId { get; set; }
    public UnitStatus? Status { get; set; }
    public UnitType? Type { get; set; }
    public int? Bedrooms { get; set; }
    public decimal? MinRent { get; set; }
    public decimal? MaxRent { get; set; }
}
