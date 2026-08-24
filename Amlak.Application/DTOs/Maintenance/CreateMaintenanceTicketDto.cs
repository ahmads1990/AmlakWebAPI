using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Maintenance;

public class CreateMaintenanceTicketDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public MaintenanceCategory Category { get; set; } = MaintenanceCategory.Other;
    public MaintenancePriority Priority { get; set; } = MaintenancePriority.Medium;

    public int PropertyId { get; set; }
    public int? UnitId { get; set; }
    public int? TenantId { get; set; }
    public int? AssignedVendorId { get; set; }

    public DateTime? ScheduledDate { get; set; }
    public decimal? EstimatedCost { get; set; }
    public string? PhotosJson { get; set; }
    public string? Notes { get; set; }
}
