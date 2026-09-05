using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Audit;

public class ListAuditLogsDto : BasePaginatedDto
{
    public AuditAction? Action { get; set; }
    public string? EntityType { get; set; }
    public string? EntityId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}
