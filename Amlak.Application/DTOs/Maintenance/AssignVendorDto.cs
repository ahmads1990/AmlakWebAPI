namespace Amlak.Application.DTOs.Maintenance;

public class AssignVendorDto
{
    public int VendorId { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public decimal? EstimatedCost { get; set; }
    public string? Notes { get; set; }
}
