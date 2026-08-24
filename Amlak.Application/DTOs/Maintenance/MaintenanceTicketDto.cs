using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Maintenance;

public class MaintenanceTicketDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public MaintenanceCategory Category { get; set; }
    public string CategoryName => Category.ToString();
    public MaintenancePriority Priority { get; set; }
    public string PriorityName => Priority.ToString();
    public MaintenanceStatus Status { get; set; }
    public string StatusName => Status.ToString();

    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string PropertyCode { get; set; } = string.Empty;
    public string NativeCurrency { get; set; } = string.Empty;

    public int? UnitId { get; set; }
    public string? UnitNumber { get; set; }

    public int? TenantId { get; set; }
    public string? TenantName { get; set; }
    public string? TenantPhone { get; set; }

    public int? AssignedVendorId { get; set; }
    public string? VendorCompanyName { get; set; }
    public string? VendorContactPerson { get; set; }
    public string? VendorPhone { get; set; }

    public DateTime ReportedDate { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public DateTime? ResolutionDate { get; set; }

    public decimal? EstimatedCost { get; set; }
    public decimal? ActualCost { get; set; }

    public string? ResolutionNotes { get; set; }
    public string? PhotosJson { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedDate { get; set; }
}
