using Amlak.Domain.Common;

namespace Amlak.Application.DTOs.Audit;

public class CreateAuditLogDto
{
    public AuditAction Action { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
