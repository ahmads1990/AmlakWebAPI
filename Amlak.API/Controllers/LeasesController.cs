using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Leases;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class LeasesController : BaseController
{
    private readonly ILeaseService _leaseService;

    public LeasesController(ILeaseService leaseService)
    {
        _leaseService = leaseService;
    }

    /// <summary>
    /// Retrieves a paginated and filtered list of lease agreements.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<LeaseDto>), StatusCodes.Status200OK)]
    public async Task<PaginatedResponse<LeaseDto>> GetAll(
        [FromQuery] ListLeasesDto request,
        CancellationToken cancellationToken)
    {
        var (data, totalCount) = await _leaseService.GetLeasesAsync(request, cancellationToken);
        return new PaginatedResponse<LeaseDto>(data.ToList(), totalCount, request.PageIndex, request.PageSize);
    }

    /// <summary>
    /// Retrieves detailed lease agreement information by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<LeaseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<LeaseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<LeaseDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _leaseService.GetLeaseByIdAsync(id, cancellationToken);

        return result switch
        {
            LeaseOperationResult.Success => Ok(new SuccessResponse<LeaseDto>(data!)),
            LeaseOperationResult.NotFound => NotFound(new ErrorResponse<LeaseDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<LeaseDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Creates a new lease agreement.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<int>>> Create(
        [FromBody] CreateLeaseDto request,
        CancellationToken cancellationToken)
    {
        var (result, id) = await _leaseService.CreateLeaseAsync(request, cancellationToken);

        return result switch
        {
            LeaseOperationResult.Success => CreatedAtAction(nameof(GetById), new { id }, new SuccessResponse<int>(id, "Lease agreement created successfully.")),
            LeaseOperationResult.UnitNotFound => NotFound(new ErrorResponse<int>(result.ToApiErrorCode())),
            LeaseOperationResult.TenantNotFound => NotFound(new ErrorResponse<int>(result.ToApiErrorCode())),
            LeaseOperationResult.OverlappingLease => Conflict(new ErrorResponse<int>(result.ToApiErrorCode())),
            LeaseOperationResult.UnitNotAvailable => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode())),
            LeaseOperationResult.ValidationFailed => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Updates an existing lease agreement.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<object>>> Update(
        int id,
        [FromBody] UpdateLeaseDto request,
        CancellationToken cancellationToken)
    {
        var result = await _leaseService.UpdateLeaseAsync(id, request, cancellationToken);

        return result switch
        {
            LeaseOperationResult.Success => Ok(new SuccessResponse<object>(new { id }, "Lease agreement updated successfully.")),
            LeaseOperationResult.NotFound => NotFound(new ErrorResponse<object>(result.ToApiErrorCode())),
            LeaseOperationResult.OverlappingLease => Conflict(new ErrorResponse<object>(result.ToApiErrorCode())),
            LeaseOperationResult.ValidationFailed => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Terminates an active lease agreement and updates resulting unit status.
    /// </summary>
    [HttpPost("{id:int}/terminate")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Terminate(
        int id,
        [FromBody] TerminateLeaseDto request,
        CancellationToken cancellationToken)
    {
        var result = await _leaseService.TerminateLeaseAsync(id, request, cancellationToken);

        return result switch
        {
            LeaseOperationResult.Success => Ok(new SuccessResponse<object>(new { id }, "Lease agreement terminated successfully.")),
            LeaseOperationResult.NotFound => NotFound(new ErrorResponse<object>(result.ToApiErrorCode())),
            LeaseOperationResult.InvalidStatusTransition => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Executes a 1-click lease renewal with rent escalation presets or custom rate.
    /// </summary>
    [HttpPost("{id:int}/renew")]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<int>>> Renew(
        int id,
        [FromBody] RenewLeaseDto request,
        CancellationToken cancellationToken)
    {
        var (result, newLeaseId) = await _leaseService.RenewLeaseAsync(id, request, cancellationToken);

        return result switch
        {
            LeaseOperationResult.Success => CreatedAtAction(nameof(GetById), new { id = newLeaseId }, new SuccessResponse<int>(newLeaseId, "Lease agreement renewed successfully.")),
            LeaseOperationResult.NotFound => NotFound(new ErrorResponse<int>(result.ToApiErrorCode())),
            LeaseOperationResult.OverlappingLease => Conflict(new ErrorResponse<int>(result.ToApiErrorCode())),
            LeaseOperationResult.InvalidStatusTransition => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode())),
            LeaseOperationResult.ValidationFailed => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode()))
        };
    }
}
