using Amlak.Domain.Common;

namespace Amlak.Domain.Entities;

public class MaintenanceTicket : BaseModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public MaintenanceCategory Category { get; set; } = MaintenanceCategory.Other;
    public MaintenancePriority Priority { get; set; } = MaintenancePriority.Medium;
    public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Reported;

    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public int? UnitId { get; set; }
    public Unit? Unit { get; set; }

    public int? TenantId { get; set; }
    public Tenant? Tenant { get; set; }

    public int? AssignedVendorId { get; set; }
    public Vendor? AssignedVendor { get; set; }

    public DateTime ReportedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ScheduledDate { get; set; }
    public DateTime? ResolutionDate { get; set; }

    public decimal? EstimatedCost { get; set; }
    public decimal? ActualCost { get; set; }

    public string? ResolutionNotes { get; set; }
    public string? PhotosJson { get; set; }
    public string? Notes { get; set; }
}
