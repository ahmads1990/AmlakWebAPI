namespace Amlak.Application.DTOs.Maintenance;

public class ResolveTicketDto
{
    public decimal ActualCost { get; set; }
    public string ResolutionNotes { get; set; } = string.Empty;
    public DateTime? ResolutionDate { get; set; }
}
