using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Units;

public class UnitStatusUpdateDto
{
    public int UnitId { get; set; }
    public UnitStatus NewStatus { get; set; }
    public string? ReasonNotes { get; set; }
}
