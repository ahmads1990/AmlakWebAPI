using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Leases;

public class ListLeasesDto : BasePaginatedDto
{
    public int? PropertyId { get; set; }
    public int? UnitId { get; set; }
    public int? TenantId { get; set; }
    public LeaseStatus? Status { get; set; }
    public DateTime? ExpiringBefore { get; set; }
}
