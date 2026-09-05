using Amlak.Application.DTOs.Audit;

namespace Amlak.Application.Interfaces;

public interface IAuditService
{
    Task<(IEnumerable<AuditLogDto> Data, int TotalCount)> GetAuditLogsAsync(ListAuditLogsDto dto, CancellationToken cancellationToken = default);
    Task<(AuditOperationResult Result, AuditLogDto? Data)> GetAuditLogByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IEnumerable<AuditLogDto>> GetEntityTimelineAsync(string entityType, string entityId, CancellationToken cancellationToken = default);
    Task<long> LogActivityAsync(CreateAuditLogDto dto, CancellationToken cancellationToken = default);
}
