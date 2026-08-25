using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Applications;

public class ListApplicationsDto : BasePaginatedDto
{
    public int? PropertyId { get; set; }
    public int? UnitId { get; set; }
    public ApplicationStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
