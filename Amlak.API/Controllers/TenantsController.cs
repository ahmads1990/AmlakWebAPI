using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Tenants;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class TenantsController : BaseController
{
    private readonly ITenantService _tenantService;

    public TenantsController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    /// <summary>
    /// Retrieves a paginated and filtered list of tenants across the portfolio.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<TenantDto>), StatusCodes.Status200OK)]
    public async Task<PaginatedResponse<TenantDto>> GetAll(
        [FromQuery] ListTenantsDto request,
        CancellationToken cancellationToken)
    {
        var (data, totalCount) = await _tenantService.GetTenantsAsync(request, cancellationToken);
        return new PaginatedResponse<TenantDto>(data.ToList(), totalCount, request.PageIndex, request.PageSize);
    }

    /// <summary>
    /// Retrieves detailed profile information for a single tenant by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<TenantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<TenantDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TenantDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _tenantService.GetTenantByIdAsync(id, cancellationToken);

        return result switch
        {
            TenantOperationResult.Success => Ok(new SuccessResponse<TenantDto>(data!)),
            TenantOperationResult.NotFound => NotFound(new ErrorResponse<TenantDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<TenantDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Creates a new tenant profile.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<int>>> Create(
        [FromBody] CreateTenantDto request,
        CancellationToken cancellationToken)
    {
        var (result, id) = await _tenantService.CreateTenantAsync(request, cancellationToken);

        return result switch
        {
            TenantOperationResult.Success => CreatedAtAction(nameof(GetById), new { id }, new SuccessResponse<int>(id, "Tenant profile created successfully.")),
            TenantOperationResult.DuplicateEmail => Conflict(new ErrorResponse<int>(result.ToApiErrorCode())),
            TenantOperationResult.DuplicateNationalId => Conflict(new ErrorResponse<int>(result.ToApiErrorCode())),
            TenantOperationResult.ValidationFailed => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Updates an existing tenant profile.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<object>>> Update(
        int id,
        [FromBody] UpdateTenantDto request,
        CancellationToken cancellationToken)
    {
        var result = await _tenantService.UpdateTenantAsync(id, request, cancellationToken);

        return result switch
        {
            TenantOperationResult.Success => Ok(new SuccessResponse<object>(new { id }, "Tenant updated successfully.")),
            TenantOperationResult.NotFound => NotFound(new ErrorResponse<object>(result.ToApiErrorCode())),
            TenantOperationResult.DuplicateEmail => Conflict(new ErrorResponse<object>(result.ToApiErrorCode())),
            TenantOperationResult.DuplicateNationalId => Conflict(new ErrorResponse<object>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Soft deletes a tenant profile.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _tenantService.DeleteTenantAsync(id, cancellationToken);

        return result switch
        {
            TenantOperationResult.Success => Ok(new SuccessResponse<object>(new { id }, "Tenant deleted successfully.")),
            TenantOperationResult.NotFound => NotFound(new ErrorResponse<object>(result.ToApiErrorCode())),
            TenantOperationResult.HasActiveLease => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode()))
        };
    }
}
