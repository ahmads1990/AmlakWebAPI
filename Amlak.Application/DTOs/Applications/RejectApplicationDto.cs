namespace Amlak.Application.DTOs.Applications;

public class RejectApplicationDto
{
    public string RejectionReason { get; set; } = string.Empty;
    public string? ReviewNotes { get; set; }
}
