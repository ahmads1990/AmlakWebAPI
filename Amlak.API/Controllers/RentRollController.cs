using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.RentRoll;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class RentRollController : BaseController
{
    private readonly IRentRollService _rentRollService;

    public RentRollController(IRentRollService rentRollService)
    {
        _rentRollService = rentRollService;
    }

    /// <summary>
    /// Retrieves a paginated and filtered rent roll ledger.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<RentPaymentDto>), StatusCodes.Status200OK)]
    public async Task<PaginatedResponse<RentPaymentDto>> GetAll(
        [FromQuery] ListRentRollDto request,
        CancellationToken cancellationToken)
    {
        var (data, totalCount) = await _rentRollService.GetRentRollAsync(request, cancellationToken);
        return new PaginatedResponse<RentPaymentDto>(data.ToList(), totalCount, request.PageIndex, request.PageSize);
    }

    /// <summary>
    /// Retrieves the complete monthly payment schedule for a specific lease agreement.
    /// </summary>
    [HttpGet("lease/{leaseId:int}")]
    [ProducesResponseType(typeof(SuccessResponse<IEnumerable<RentPaymentDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<RentPaymentDto>>>> GetScheduleByLease(
        int leaseId,
        CancellationToken cancellationToken)
    {
        var data = await _rentRollService.GetLeaseRentScheduleAsync(leaseId, cancellationToken);
        return Ok(new SuccessResponse<IEnumerable<RentPaymentDto>>(data));
    }

    /// <summary>
    /// Retrieves a specific rent payment record by ID.
    /// </summary>
    [HttpGet("payments/{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<RentPaymentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<RentPaymentDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<RentPaymentDto>>> GetPaymentById(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _rentRollService.GetPaymentByIdAsync(id, cancellationToken);

        return result switch
        {
            RentRollOperationResult.Success => Ok(new SuccessResponse<RentPaymentDto>(data!)),
            RentRollOperationResult.NotFound => NotFound(new ErrorResponse<RentPaymentDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<RentPaymentDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Records a rent payment against a ledger record (supports partial and full settlement).
    /// </summary>
    [HttpPost("payments")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> RecordPayment(
        [FromBody] RecordPaymentDto request,
        CancellationToken cancellationToken)
    {
        var result = await _rentRollService.RecordPaymentAsync(request, cancellationToken);

        return result switch
        {
            RentRollOperationResult.Success => Ok(new SuccessResponse<object>(new { request.RentPaymentId }, "Rent payment recorded successfully.")),
            RentRollOperationResult.NotFound => NotFound(new ErrorResponse<object>(result.ToApiErrorCode())),
            RentRollOperationResult.PaymentAlreadySettled => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode())),
            RentRollOperationResult.InvalidPaymentAmount => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode())),
            RentRollOperationResult.ValidationFailed => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<object>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Retrieves aggregated rent roll metrics and collection rates across the portfolio or a specific property.
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(SuccessResponse<RentRollSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<RentRollSummaryDto>>> GetSummary(
        [FromQuery] int? propertyId,
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken cancellationToken)
    {
        var summary = await _rentRollService.GetRentRollSummaryAsync(propertyId, year, month, cancellationToken);
        return Ok(new SuccessResponse<RentRollSummaryDto>(summary));
    }

    /// <summary>
    /// Audits pending payments and transitions past-due records to Overdue status.
    /// </summary>
    [HttpPost("mark-overdue")]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<int>>> MarkOverdue(CancellationToken cancellationToken)
    {
        var count = await _rentRollService.MarkOverduePaymentsAsync(cancellationToken);
        return Ok(new SuccessResponse<int>(count, $"Successfully audited and updated {count} overdue payment records."));
    }
}
