using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.RentRoll;

public class ListRentRollDto : BasePaginatedDto
{
    public int? PropertyId { get; set; }
    public int? UnitId { get; set; }
    public int? TenantId { get; set; }
    public int? LeaseId { get; set; }
    public RentPaymentStatus? Status { get; set; }
    public DateTime? DueDateFrom { get; set; }
    public DateTime? DueDateTo { get; set; }
    public int? Month { get; set; }
    public int? Year { get; set; }
}
