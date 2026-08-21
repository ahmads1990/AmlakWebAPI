using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Properties;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class PropertiesController : BaseController
{
    private readonly IPropertyService _propertyService;

    public PropertiesController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    /// <summary>
    /// Retrieves a paginated and filtered list of properties.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<PropertyDto>), StatusCodes.Status200OK)]
    public async Task<PaginatedResponse<PropertyDto>> GetAll(
        [FromQuery] ListPropertiesDto request,
        CancellationToken cancellationToken)
    {
        var (data, totalCount) = await _propertyService.GetPropertiesAsync(request, cancellationToken);
        return new PaginatedResponse<PropertyDto>(data.ToList(), totalCount, request.PageIndex, request.PageSize);
    }

    /// <summary>
    /// Retrieves detailed information for a single property by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<PropertyDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<PropertyDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<PropertyDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _propertyService.GetPropertyByIdAsync(id, cancellationToken);

        return result switch
        {
            PropertyOperationResult.Success => Ok(new SuccessResponse<PropertyDto>(data!)),
            PropertyOperationResult.NotFound => NotFound(new ErrorResponse<PropertyDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<PropertyDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Creates a new property asset in the portfolio.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<int>>> Create(
        [FromBody] CreatePropertyDto request,
        CancellationToken cancellationToken)
    {
        var (result, id) = await _propertyService.CreatePropertyAsync(request, cancellationToken);

        return result switch
        {
            PropertyOperationResult.Success => CreatedAtAction(nameof(GetById), new { id }, new SuccessResponse<int>(id, "Property created successfully.")),
            PropertyOperationResult.DuplicateCode => Conflict(new ErrorResponse<int>(result.ToApiErrorCode())),
            PropertyOperationResult.ValidationFailed => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Updates property metadata and configuration.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<object>>> Update(
        int id,
        [FromBody] UpdatePropertyDto request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            request.Id = id;
        }

        var result = await _propertyService.UpdatePropertyAsync(request, cancellationToken);

        return result switch
        {
            PropertyOperationResult.Success => Ok(new SuccessResponse<object>(new { id }, "Property updated successfully.")),
            PropertyOperationResult.NotFound => NotFound(new ErrorResponse<object>(result.ToApiErrorCode())),
            PropertyOperationResult.DuplicateCode => Conflict(new ErrorResponse<object>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Soft deletes a property asset from the portfolio.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _propertyService.DeletePropertyAsync(id, cancellationToken);

        return result switch
        {
            PropertyOperationResult.Success => Ok(new SuccessResponse<object>(new { id }, "Property deleted successfully.")),
            PropertyOperationResult.NotFound => NotFound(new ErrorResponse<object>(result.ToApiErrorCode())),
            PropertyOperationResult.HasActiveUnits => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Retrieves executive occupancy and unit breakdown summary for a property.
    /// </summary>
    [HttpGet("{id:int}/summary")]
    [ProducesResponseType(typeof(SuccessResponse<PropertySummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<PropertySummaryDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<PropertySummaryDto>>> GetSummary(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _propertyService.GetPropertySummaryAsync(id, cancellationToken);

        return result switch
        {
            PropertyOperationResult.Success => Ok(new SuccessResponse<PropertySummaryDto>(data!)),
            PropertyOperationResult.NotFound => NotFound(new ErrorResponse<PropertySummaryDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<PropertySummaryDto>(result.ToApiErrorCode()))
        };
    }
}
