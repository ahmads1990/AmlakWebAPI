using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Applications;

public class UpdateApplicationStatusDto
{
    public ApplicationStatus Status { get; set; }
    public string? ReviewNotes { get; set; }
}
