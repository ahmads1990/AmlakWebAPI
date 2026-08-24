using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Maintenance;

public class UpdateTicketStatusDto
{
    public MaintenanceStatus Status { get; set; }
    public string? Notes { get; set; }
}
