using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Application;
using Amlak.Application.DTOs.Audit;
using Amlak.Application.Interfaces;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class AuditService : IAuditService
{
    #region Fields

    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AuditService> _logger;

    #endregion

    #region Constructors

    public AuditService(
        AppDbContext context,
        ICurrentUserService currentUserService,
        ILogger<AuditService> logger)
    {
        _context = context;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    #endregion

    #region Public Methods

    public async Task<(IEnumerable<AuditLogDto> Data, int TotalCount)> GetAuditLogsAsync(
        ListAuditLogsDto dto,
        CancellationToken cancellationToken = default)
    {
        var query = _context.AuditLogs.AsNoTracking();

        query = ApplyFilters(query, dto);

        var totalCount = await query.CountAsync(cancellationToken);

        query = ApplySorting(query, dto.OrderBy, dto.SortDirection);

        var items = await query
            .Skip((dto.PageIndex - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync(cancellationToken);

        return (items.Adapt<IEnumerable<AuditLogDto>>(), totalCount);
    }

    public async Task<(AuditOperationResult Result, AuditLogDto? Data)> GetAuditLogByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return (AuditOperationResult.ValidationFailed, null);
        }

        var auditLog = await _context.AuditLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (auditLog == null)
        {
            return (AuditOperationResult.NotFound, null);
        }

        return (AuditOperationResult.Success, auditLog.Adapt<AuditLogDto>());
    }

    public async Task<IEnumerable<AuditLogDto>> GetEntityTimelineAsync(
        string entityType,
        string entityId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entityType) || string.IsNullOrWhiteSpace(entityId))
        {
            return Enumerable.Empty<AuditLogDto>();
        }

        var items = await _context.AuditLogs
            .AsNoTracking()
            .Where(a => a.EntityType.ToLower() == entityType.ToLower() && a.EntityId == entityId)
            .OrderByDescending(a => a.TimestampUtc)
            .ToListAsync(cancellationToken);

        return items.Adapt<IEnumerable<AuditLogDto>>();
    }

    public async Task<long> LogActivityAsync(
        CreateAuditLogDto dto,
        CancellationToken cancellationToken = default)
    {
        var actorId = _currentUserService.UserId;
        var actorRole = _currentUserService.Role?.ToString() ?? "System";
        string actorName = "System";

        if (actorId.HasValue)
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == actorId.Value, cancellationToken);

            if (user != null)
            {
                actorName = user.FullName;
                if (string.IsNullOrWhiteSpace(actorName))
                {
                    actorName = user.Email;
                }
            }
            else
            {
                actorName = $"User #{actorId.Value}";
            }
        }

        var auditLog = new AuditLog
        {
            TimestampUtc = DateTime.UtcNow,
            ActorId = actorId,
            ActorName = actorName,
            ActorRole = actorRole,
            Action = dto.Action,
            EntityType = dto.EntityType,
            EntityId = dto.EntityId,
            EntityName = dto.EntityName,
            Description = dto.Description,
            Notes = dto.Notes
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Audit activity logged: [{Action}] on {EntityType} #{EntityId} by {ActorName} ({ActorRole})",
            auditLog.Action,
            auditLog.EntityType,
            auditLog.EntityId,
            auditLog.ActorName,
            auditLog.ActorRole);

        return auditLog.Id;
    }

    #endregion

    #region Private Helper Methods

    private static IQueryable<AuditLog> ApplyFilters(IQueryable<AuditLog> query, ListAuditLogsDto dto)
    {
        if (dto.Action.HasValue)
        {
            query = query.Where(a => a.Action == dto.Action.Value);
        }

        if (!string.IsNullOrWhiteSpace(dto.EntityType))
        {
            query = query.Where(a => a.EntityType.ToLower() == dto.EntityType.Trim().ToLower());
        }

        if (!string.IsNullOrWhiteSpace(dto.EntityId))
        {
            query = query.Where(a => a.EntityId == dto.EntityId.Trim());
        }

        if (dto.DateFrom.HasValue)
        {
            query = query.Where(a => a.TimestampUtc >= dto.DateFrom.Value);
        }

        if (dto.DateTo.HasValue)
        {
            query = query.Where(a => a.TimestampUtc <= dto.DateTo.Value);
        }

        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var term = dto.SearchTerm.Trim().ToLower();
            query = query.Where(a =>
                a.Description.ToLower().Contains(term) ||
                a.EntityName.ToLower().Contains(term) ||
                a.ActorName.ToLower().Contains(term) ||
                (a.Notes != null && a.Notes.ToLower().Contains(term)));
        }

        return query;
    }

    private static IQueryable<AuditLog> ApplySorting(
        IQueryable<AuditLog> query,
        string? orderBy,
        SortingDirection direction)
    {
        var isAscending = direction == SortingDirection.Ascending;

        return (orderBy?.ToLower()) switch
        {
            "action" => isAscending ? query.OrderBy(a => a.Action) : query.OrderByDescending(a => a.Action),
            "entitytype" => isAscending ? query.OrderBy(a => a.EntityType) : query.OrderByDescending(a => a.EntityType),
            "entityname" => isAscending ? query.OrderBy(a => a.EntityName) : query.OrderByDescending(a => a.EntityName),
            "actorname" => isAscending ? query.OrderBy(a => a.ActorName) : query.OrderByDescending(a => a.ActorName),
            "timestamp" or "timestamputc" => isAscending ? query.OrderBy(a => a.TimestampUtc) : query.OrderByDescending(a => a.TimestampUtc),
            _ => isAscending ? query.OrderBy(a => a.TimestampUtc) : query.OrderByDescending(a => a.TimestampUtc)
        };
    }

    #endregion
}
