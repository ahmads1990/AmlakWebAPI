using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Leases;

public class TerminateLeaseDto
{
    public DateTime TerminationDate { get; set; } = DateTime.UtcNow;
    public string? Reason { get; set; }
    public UnitStatus ResultingUnitStatus { get; set; } = UnitStatus.Turnover;
}
