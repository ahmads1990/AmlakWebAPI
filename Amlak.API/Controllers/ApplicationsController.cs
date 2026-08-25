using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Applications;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class ApplicationsController : BaseController
{
    private readonly IApplicationService _applicationService;

    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    /// <summary>
    /// Retrieves a paginated and filtered list of submitted rental applications.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<RentalApplicationDto>), StatusCodes.Status200OK)]
    public async Task<PaginatedResponse<RentalApplicationDto>> GetAll(
        [FromQuery] ListApplicationsDto request,
        CancellationToken cancellationToken)
    {
        var (data, totalCount) = await _applicationService.GetApplicationsAsync(request, cancellationToken);
        return new PaginatedResponse<RentalApplicationDto>(data.ToList(), totalCount, request.PageIndex, request.PageSize);
    }

    /// <summary>
    /// Retrieves full details of a specific rental application by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<RentalApplicationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<RentalApplicationDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<RentalApplicationDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _applicationService.GetApplicationByIdAsync(id, cancellationToken);

        return result switch
        {
            RentalApplicationOperationResult.Success => Ok(new SuccessResponse<RentalApplicationDto>(data!)),
            RentalApplicationOperationResult.NotFound => NotFound(new ErrorResponse<RentalApplicationDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<RentalApplicationDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Updates status and review notes of a rental application (e.g. UnderReview).
    /// </summary>
    [HttpPut("{id:int}/status")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateStatus(
        int id,
        [FromBody] UpdateApplicationStatusDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _applicationService.UpdateApplicationStatusAsync(id, dto, cancellationToken);

        return result switch
        {
            RentalApplicationOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Application status updated successfully.")),
            RentalApplicationOperationResult.NotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// 1-Click Application Approval Engine: Converts applicant to Tenant, creates an active Lease with monthly payment schedule, sets Unit to Occupied, and approves the application.
    /// </summary>
    [HttpPost("{id:int}/approve")]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<int>>> Approve(
        int id,
        [FromBody] ApproveApplicationDto dto,
        CancellationToken cancellationToken)
    {
        var (result, leaseId) = await _applicationService.ApproveApplicationAsync(id, dto, cancellationToken);

        return result switch
        {
            RentalApplicationOperationResult.Success => Ok(new SuccessResponse<int>(
                leaseId,
                $"Rental application approved successfully. Tenant account activated and Lease Agreement #{leaseId} generated.")),
            RentalApplicationOperationResult.NotFound => NotFound(new ErrorResponse<int>(result.ToApiErrorCode())),
            RentalApplicationOperationResult.ApplicationAlreadyProcessed => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode())),
            RentalApplicationOperationResult.UnitNotAvailable => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Rejects a rental application with formal rejection reason notes.
    /// </summary>
    [HttpPost("{id:int}/reject")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Reject(
        int id,
        [FromBody] RejectApplicationDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _applicationService.RejectApplicationAsync(id, dto, cancellationToken);

        return result switch
        {
            RentalApplicationOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Rental application rejected.")),
            RentalApplicationOperationResult.NotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            RentalApplicationOperationResult.ApplicationAlreadyProcessed => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }
}
