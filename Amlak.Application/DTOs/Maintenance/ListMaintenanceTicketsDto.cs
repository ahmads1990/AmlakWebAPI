using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Maintenance;

public class ListMaintenanceTicketsDto : BasePaginatedDto
{
    public int? PropertyId { get; set; }
    public int? UnitId { get; set; }
    public int? TenantId { get; set; }
    public int? VendorId { get; set; }
    public MaintenanceCategory? Category { get; set; }
    public MaintenancePriority? Priority { get; set; }
    public MaintenanceStatus? Status { get; set; }
}
