using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Vendors;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class VendorsController : BaseController
{
    private readonly IVendorService _vendorService;

    public VendorsController(IVendorService vendorService)
    {
        _vendorService = vendorService;
    }

    /// <summary>
    /// Retrieves a paginated and filtered list of vendors across the portfolio.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<VendorDto>), StatusCodes.Status200OK)]
    public async Task<PaginatedResponse<VendorDto>> GetAll(
        [FromQuery] ListVendorsDto request,
        CancellationToken cancellationToken)
    {
        var (data, totalCount) = await _vendorService.GetVendorsAsync(request, cancellationToken);
        return new PaginatedResponse<VendorDto>(data.ToList(), totalCount, request.PageIndex, request.PageSize);
    }

    /// <summary>
    /// Retrieves detailed information for a single vendor by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<VendorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<VendorDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<VendorDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _vendorService.GetVendorByIdAsync(id, cancellationToken);

        return result switch
        {
            VendorOperationResult.Success => Ok(new SuccessResponse<VendorDto>(data!)),
            VendorOperationResult.NotFound => NotFound(new ErrorResponse<VendorDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<VendorDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Creates a new vendor in the directory.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<int>>> Create(
        [FromBody] CreateVendorDto dto,
        CancellationToken cancellationToken)
    {
        var (result, id) = await _vendorService.CreateVendorAsync(dto, cancellationToken);

        return result switch
        {
            VendorOperationResult.Success => CreatedAtAction(
                nameof(GetById),
                new { id },
                new SuccessResponse<int>(id, "Vendor created successfully.")),
            VendorOperationResult.DuplicateEmail => Conflict(new ErrorResponse<int>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Updates an existing vendor profile.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<bool>>> Update(
        int id,
        [FromBody] UpdateVendorDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _vendorService.UpdateVendorAsync(id, dto, cancellationToken);

        return result switch
        {
            VendorOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Vendor updated successfully.")),
            VendorOperationResult.NotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            VendorOperationResult.DuplicateEmail => Conflict(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Soft-deletes a vendor profile.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _vendorService.DeleteVendorAsync(id, cancellationToken);

        return result switch
        {
            VendorOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Vendor deleted successfully.")),
            VendorOperationResult.NotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }
}
