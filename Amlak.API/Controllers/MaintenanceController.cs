using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Maintenance;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class MaintenanceController : BaseController
{
    private readonly IMaintenanceService _maintenanceService;

    public MaintenanceController(IMaintenanceService maintenanceService)
    {
        _maintenanceService = maintenanceService;
    }

    /// <summary>
    /// Retrieves a paginated and filtered list of maintenance tickets.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<MaintenanceTicketDto>), StatusCodes.Status200OK)]
    public async Task<PaginatedResponse<MaintenanceTicketDto>> GetAll(
        [FromQuery] ListMaintenanceTicketsDto request,
        CancellationToken cancellationToken)
    {
        var (data, totalCount) = await _maintenanceService.GetTicketsAsync(request, cancellationToken);
        return new PaginatedResponse<MaintenanceTicketDto>(data.ToList(), totalCount, request.PageIndex, request.PageSize);
    }

    /// <summary>
    /// Retrieves full details for a maintenance ticket by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<MaintenanceTicketDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<MaintenanceTicketDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<MaintenanceTicketDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _maintenanceService.GetTicketByIdAsync(id, cancellationToken);

        return result switch
        {
            MaintenanceOperationResult.Success => Ok(new SuccessResponse<MaintenanceTicketDto>(data!)),
            MaintenanceOperationResult.NotFound => NotFound(new ErrorResponse<MaintenanceTicketDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<MaintenanceTicketDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Submits a new maintenance work order.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<int>>> Create(
        [FromBody] CreateMaintenanceTicketDto dto,
        CancellationToken cancellationToken)
    {
        var (result, id) = await _maintenanceService.CreateTicketAsync(dto, cancellationToken);

        return result switch
        {
            MaintenanceOperationResult.Success => CreatedAtAction(
                nameof(GetById),
                new { id },
                new SuccessResponse<int>(id, "Maintenance ticket submitted successfully.")),
            MaintenanceOperationResult.PropertyNotFound or
            MaintenanceOperationResult.UnitNotFound or
            MaintenanceOperationResult.TenantNotFound or
            MaintenanceOperationResult.VendorNotFound => NotFound(new ErrorResponse<int>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Updates details of an existing maintenance ticket.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Update(
        int id,
        [FromBody] UpdateMaintenanceTicketDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _maintenanceService.UpdateTicketAsync(id, dto, cancellationToken);

        return result switch
        {
            MaintenanceOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Maintenance ticket updated successfully.")),
            MaintenanceOperationResult.NotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Assigns a specialized vendor/contractor to the maintenance ticket.
    /// </summary>
    [HttpPost("{id:int}/assign")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> AssignVendor(
        int id,
        [FromBody] AssignVendorDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _maintenanceService.AssignVendorAsync(id, dto, cancellationToken);

        return result switch
        {
            MaintenanceOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Vendor assigned to ticket successfully.")),
            MaintenanceOperationResult.NotFound or
            MaintenanceOperationResult.VendorNotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Updates ticket status (e.g. InProgress, OnHold, Closed, Cancelled).
    /// </summary>
    [HttpPost("{id:int}/status")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateStatus(
        int id,
        [FromBody] UpdateTicketStatusDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _maintenanceService.UpdateStatusAsync(id, dto, cancellationToken);

        return result switch
        {
            MaintenanceOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Ticket status updated successfully.")),
            MaintenanceOperationResult.NotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Marks the maintenance ticket as resolved with final actual cost and notes.
    /// </summary>
    [HttpPost("{id:int}/resolve")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Resolve(
        int id,
        [FromBody] ResolveTicketDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _maintenanceService.ResolveTicketAsync(id, dto, cancellationToken);

        return result switch
        {
            MaintenanceOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Maintenance ticket resolved successfully.")),
            MaintenanceOperationResult.NotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Soft-deletes a maintenance ticket.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _maintenanceService.DeleteTicketAsync(id, cancellationToken);

        return result switch
        {
            MaintenanceOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Maintenance ticket deleted successfully.")),
            MaintenanceOperationResult.NotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }
}
