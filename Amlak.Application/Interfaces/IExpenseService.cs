using Amlak.Application.DTOs.Expenses;

namespace Amlak.Application.Interfaces;

public interface IExpenseService
{
    Task<(IEnumerable<PropertyExpenseDto> Data, int TotalCount)> GetExpensesAsync(ListExpensesDto dto, CancellationToken cancellationToken = default);
    Task<(ExpenseOperationResult Result, PropertyExpenseDto? Data)> GetExpenseByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(ExpenseOperationResult Result, int Id)> CreateExpenseAsync(CreateExpenseDto dto, CancellationToken cancellationToken = default);
    Task<ExpenseOperationResult> UpdateExpenseAsync(int id, UpdateExpenseDto dto, CancellationToken cancellationToken = default);
    Task<ExpenseOperationResult> DeleteExpenseAsync(int id, CancellationToken cancellationToken = default);
    Task<NetOperatingIncomeDto> GetNetOperatingIncomeAsync(int? propertyId, int? year, int? month, CancellationToken cancellationToken = default);
}
