using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Units;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class UnitsController : BaseController
{
    private readonly IUnitService _unitService;

    public UnitsController(IUnitService unitService)
    {
        _unitService = unitService;
    }

    /// <summary>
    /// Retrieves a paginated and filtered list of units across the portfolio or for a specific property.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<UnitDto>), StatusCodes.Status200OK)]
    public async Task<PaginatedResponse<UnitDto>> GetAll(
        [FromQuery] ListUnitsDto request,
        CancellationToken cancellationToken)
    {
        var (data, totalCount) = await _unitService.GetUnitsAsync(request, cancellationToken);
        return new PaginatedResponse<UnitDto>(data.ToList(), totalCount, request.PageIndex, request.PageSize);
    }

    /// <summary>
    /// Retrieves detailed information for a single unit by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<UnitDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<UnitDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UnitDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _unitService.GetUnitByIdAsync(id, cancellationToken);

        return result switch
        {
            UnitOperationResult.Success => Ok(new SuccessResponse<UnitDto>(data!)),
            UnitOperationResult.NotFound => NotFound(new ErrorResponse<UnitDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<UnitDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Creates a new unit under a specified property.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<int>>> Create(
        [FromBody] CreateUnitDto request,
        CancellationToken cancellationToken)
    {
        var (result, id) = await _unitService.CreateUnitAsync(request, cancellationToken);

        return result switch
        {
            UnitOperationResult.Success => CreatedAtAction(nameof(GetById), new { id }, new SuccessResponse<int>(id, "Unit created successfully.")),
            UnitOperationResult.PropertyNotFound => NotFound(new ErrorResponse<int>(result.ToApiErrorCode())),
            UnitOperationResult.DuplicateUnitNumber => Conflict(new ErrorResponse<int>(result.ToApiErrorCode())),
            UnitOperationResult.ValidationFailed => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Updates unit metadata, floor plan, and asking rent.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<object>>> Update(
        int id,
        [FromBody] UpdateUnitDto request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            request.Id = id;
        }

        var result = await _unitService.UpdateUnitAsync(request, cancellationToken);

        return result switch
        {
            UnitOperationResult.Success => Ok(new SuccessResponse<object>(new { id }, "Unit updated successfully.")),
            UnitOperationResult.NotFound => NotFound(new ErrorResponse<object>(result.ToApiErrorCode())),
            UnitOperationResult.DuplicateUnitNumber => Conflict(new ErrorResponse<object>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Soft deletes a unit from the property portfolio.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _unitService.DeleteUnitAsync(id, cancellationToken);

        return result switch
        {
            UnitOperationResult.Success => Ok(new SuccessResponse<object>(new { id }, "Unit deleted successfully.")),
            UnitOperationResult.NotFound => NotFound(new ErrorResponse<object>(result.ToApiErrorCode())),
            UnitOperationResult.HasActiveLease => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Transitions unit status (Available, Occupied, Turnover, UnderMaintenance).
    /// </summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<object>>> UpdateStatus(
        int id,
        [FromBody] UnitStatusUpdateDto request,
        CancellationToken cancellationToken)
    {
        if (id != request.UnitId)
        {
            request.UnitId = id;
        }

        var result = await _unitService.UpdateUnitStatusAsync(request, cancellationToken);

        return result switch
        {
            UnitOperationResult.Success => Ok(new SuccessResponse<object>(new { id, status = request.NewStatus.ToString() }, "Unit status updated successfully.")),
            UnitOperationResult.NotFound => NotFound(new ErrorResponse<object>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Retrieves the deep-dive unit drawer summary (unit info, vacancy loss ticker, active lease/tenant details).
    /// </summary>
    [HttpGet("{id:int}/drawer")]
    [ProducesResponseType(typeof(SuccessResponse<UnitDrawerSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<UnitDrawerSummaryDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UnitDrawerSummaryDto>>> GetDrawerSummary(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _unitService.GetUnitDrawerSummaryAsync(id, cancellationToken);

        return result switch
        {
            UnitOperationResult.Success => Ok(new SuccessResponse<UnitDrawerSummaryDto>(data!)),
            UnitOperationResult.NotFound => NotFound(new ErrorResponse<UnitDrawerSummaryDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<UnitDrawerSummaryDto>(result.ToApiErrorCode()))
        };
    }
}
