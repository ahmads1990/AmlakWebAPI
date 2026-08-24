using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Maintenance;

public class UpdateMaintenanceTicketDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public MaintenanceCategory Category { get; set; }
    public MaintenancePriority Priority { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public decimal? EstimatedCost { get; set; }
    public string? PhotosJson { get; set; }
    public string? Notes { get; set; }
}
