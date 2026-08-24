using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Expenses;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class ExpensesController : BaseController
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    /// <summary>
    /// Retrieves a paginated and filtered list of property operating expenses.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<PropertyExpenseDto>), StatusCodes.Status200OK)]
    public async Task<PaginatedResponse<PropertyExpenseDto>> GetAll(
        [FromQuery] ListExpensesDto request,
        CancellationToken cancellationToken)
    {
        var (data, totalCount) = await _expenseService.GetExpensesAsync(request, cancellationToken);
        return new PaginatedResponse<PropertyExpenseDto>(data.ToList(), totalCount, request.PageIndex, request.PageSize);
    }

    /// <summary>
    /// Retrieves detailed record of an expense by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<PropertyExpenseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<PropertyExpenseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<PropertyExpenseDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var (result, data) = await _expenseService.GetExpenseByIdAsync(id, cancellationToken);

        return result switch
        {
            ExpenseOperationResult.Success => Ok(new SuccessResponse<PropertyExpenseDto>(data!)),
            ExpenseOperationResult.NotFound => NotFound(new ErrorResponse<PropertyExpenseDto>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<PropertyExpenseDto>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Records a new property operating expense.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<int>>> Create(
        [FromBody] CreateExpenseDto dto,
        CancellationToken cancellationToken)
    {
        var (result, id) = await _expenseService.CreateExpenseAsync(dto, cancellationToken);

        return result switch
        {
            ExpenseOperationResult.Success => CreatedAtAction(
                nameof(GetById),
                new { id },
                new SuccessResponse<int>(id, "Expense recorded successfully.")),
            ExpenseOperationResult.PropertyNotFound or
            ExpenseOperationResult.UnitNotFound or
            ExpenseOperationResult.VendorNotFound => NotFound(new ErrorResponse<int>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Updates an existing expense record.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Update(
        int id,
        [FromBody] UpdateExpenseDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _expenseService.UpdateExpenseAsync(id, dto, cancellationToken);

        return result switch
        {
            ExpenseOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Expense updated successfully.")),
            ExpenseOperationResult.NotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Soft-deletes an expense record.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _expenseService.DeleteExpenseAsync(id, cancellationToken);

        return result switch
        {
            ExpenseOperationResult.Success => Ok(new SuccessResponse<bool>(true, "Expense deleted successfully.")),
            ExpenseOperationResult.NotFound => NotFound(new ErrorResponse<bool>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<bool>(result.ToApiErrorCode()))
        };
    }

    /// <summary>
    /// Calculates Net Operating Income (NOI = Revenue - Operating Expenses) for a property or entire portfolio.
    /// </summary>
    [HttpGet("noi")]
    [ProducesResponseType(typeof(SuccessResponse<NetOperatingIncomeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<NetOperatingIncomeDto>>> GetNetOperatingIncome(
        [FromQuery] int? propertyId,
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken cancellationToken)
    {
        var noi = await _expenseService.GetNetOperatingIncomeAsync(propertyId, year, month, cancellationToken);
        return Ok(new SuccessResponse<NetOperatingIncomeDto>(noi));
    }
}
