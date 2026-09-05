using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Audit;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class AuditLogsController : BaseController
{
    private readonly IAuditService _auditService;

    public AuditLogsController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    /// <summary>
    /// Retrieves a paginated and filtered list of operational audit logs.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<AuditLogDto>), StatusCodes.Status200OK)]
    public async Task<PaginatedResponse<AuditLogDto>> GetAll(
        [FromQuery] ListAuditLogsDto request,
        CancellationToken cancellationToken)
    {
        var (data, totalCount) = await _auditService.GetAuditLogsAsync(request, cancellationToken);
        return new PaginatedResponse<AuditLogDto>(data.ToList(), totalCount, request.PageIndex, request.PageSize);
    }

    /// <summary>
    /// Retrieves a single audit log entry by ID.
    /// </summary>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(SuccessResponse<AuditLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<AuditLogDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AuditLogDto>>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _auditService.GetAuditLogByIdAsync(id, cancellationToken);

        return result switch
        {
            AuditOperationResult.Success => Ok(new SuccessResponse<AuditLogDto>(data!)),
            AuditOperationResult.NotFound => NotFound(new ErrorResponse<AuditLogDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<AuditLogDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Retrieves the chronological audit history timeline for a specific domain entity.
    /// </summary>
    [HttpGet("entity/{entityType}/{entityId}")]
    [ProducesResponseType(typeof(SuccessResponse<IEnumerable<AuditLogDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<AuditLogDto>>>> GetEntityTimeline(
        string entityType,
        string entityId,
        CancellationToken cancellationToken)
    {
        var timeline = await _auditService.GetEntityTimelineAsync(entityType, entityId, cancellationToken);
        return Ok(new SuccessResponse<IEnumerable<AuditLogDto>>(timeline));
    }

    /// <summary>
    /// Logs a manager-driven operational activity event.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse<long>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse<long>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<long>>> Create(
        [FromBody] CreateAuditLogDto request,
        CancellationToken cancellationToken)
    {
        var logId = await _auditService.LogActivityAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = logId }, new SuccessResponse<long>(logId));
    }
}
