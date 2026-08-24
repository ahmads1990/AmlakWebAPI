using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;
using Amlak.Application;
using Amlak.Application.DTOs.Expenses;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class ExpenseService : IExpenseService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ExpenseService> _logger;

    public ExpenseService(AppDbContext context, ILogger<ExpenseService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(IEnumerable<PropertyExpenseDto> Data, int TotalCount)> GetExpensesAsync(
        ListExpensesDto dto,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Expenses
            .AsNoTracking()
            .Include(e => e.Property)
            .Include(e => e.Unit)
            .Include(e => e.MaintenanceTicket)
            .Include(e => e.Vendor)
            .AsQueryable();

        if (dto.PropertyId.HasValue)
        {
            query = query.Where(e => e.PropertyId == dto.PropertyId.Value);
        }

        if (dto.UnitId.HasValue)
        {
            query = query.Where(e => e.UnitId == dto.UnitId.Value);
        }

        if (dto.VendorId.HasValue)
        {
            query = query.Where(e => e.VendorId == dto.VendorId.Value);
        }

        if (dto.MaintenanceTicketId.HasValue)
        {
            query = query.Where(e => e.MaintenanceTicketId == dto.MaintenanceTicketId.Value);
        }

        if (dto.Category.HasValue)
        {
            query = query.Where(e => e.Category == dto.Category.Value);
        }

        if (dto.StartDate.HasValue)
        {
            query = query.Where(e => e.ExpenseDate >= dto.StartDate.Value);
        }

        if (dto.EndDate.HasValue)
        {
            query = query.Where(e => e.ExpenseDate <= dto.EndDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var search = dto.SearchTerm.Trim().ToLower();
            query = query.Where(e =>
                e.Title.ToLower().Contains(search) ||
                e.Property.Name.ToLower().Contains(search) ||
                (e.Unit != null && e.Unit.UnitNumber.ToLower().Contains(search)) ||
                (e.Vendor != null && e.Vendor.CompanyName.ToLower().Contains(search)) ||
                (e.MaintenanceTicket != null && e.MaintenanceTicket.Title.ToLower().Contains(search)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = dto.OrderBy?.ToLower() switch
        {
            "amount" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(e => e.Amount)
                : query.OrderBy(e => e.Amount),
            "category" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(e => e.Category)
                : query.OrderBy(e => e.Category),
            "title" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(e => e.Title)
                : query.OrderBy(e => e.Title),
            _ => dto.SortDirection == SortingDirection.Ascending
                ? query.OrderBy(e => e.ExpenseDate)
                : query.OrderByDescending(e => e.ExpenseDate)
        };

        var items = await query
            .Skip((dto.PageIndex - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ProjectToType<PropertyExpenseDto>()
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(ExpenseOperationResult Result, PropertyExpenseDto? Data)> GetExpenseByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var expense = await _context.Expenses
            .AsNoTracking()
            .Include(e => e.Property)
            .Include(e => e.Unit)
            .Include(e => e.MaintenanceTicket)
            .Include(e => e.Vendor)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (expense == null)
        {
            return (ExpenseOperationResult.NotFound, null);
        }

        return (ExpenseOperationResult.Success, expense.Adapt<PropertyExpenseDto>());
    }

    public async Task<(ExpenseOperationResult Result, int Id)> CreateExpenseAsync(
        CreateExpenseDto dto,
        CancellationToken cancellationToken = default)
    {
        var propertyExists = await _context.Properties
            .AnyAsync(p => p.Id == dto.PropertyId, cancellationToken);

        if (!propertyExists)
        {
            return (ExpenseOperationResult.PropertyNotFound, 0);
        }

        if (dto.UnitId.HasValue)
        {
            var unitExists = await _context.Units
                .AnyAsync(u => u.Id == dto.UnitId.Value && u.PropertyId == dto.PropertyId, cancellationToken);

            if (!unitExists)
            {
                return (ExpenseOperationResult.UnitNotFound, 0);
            }
        }

        if (dto.VendorId.HasValue)
        {
            var vendorExists = await _context.Vendors
                .AnyAsync(v => v.Id == dto.VendorId.Value, cancellationToken);

            if (!vendorExists)
            {
                return (ExpenseOperationResult.VendorNotFound, 0);
            }
        }

        var expense = dto.Adapt<PropertyExpense>();

        await _context.Expenses.AddAsync(expense, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created expense {Title} of amount {Amount} for Property {PropertyId}",
            expense.Title, expense.Amount, expense.PropertyId);

        return (ExpenseOperationResult.Success, expense.Id);
    }

    public async Task<ExpenseOperationResult> UpdateExpenseAsync(
        int id,
        UpdateExpenseDto dto,
        CancellationToken cancellationToken = default)
    {
        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (expense == null)
        {
            return ExpenseOperationResult.NotFound;
        }

        dto.Adapt(expense);

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated expense ID {ExpenseId}", expense.Id);

        return ExpenseOperationResult.Success;
    }

    public async Task<ExpenseOperationResult> DeleteExpenseAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (expense == null)
        {
            return ExpenseOperationResult.NotFound;
        }

        _context.Expenses.Remove(expense);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted expense ID {ExpenseId}", id);

        return ExpenseOperationResult.Success;
    }

    public async Task<NetOperatingIncomeDto> GetNetOperatingIncomeAsync(
        int? propertyId,
        int? year,
        int? month,
        CancellationToken cancellationToken = default)
    {
        // 1. Revenue: Collected Rent from RentPayments
        var revenueQuery = _context.RentPayments
            .AsNoTracking()
            .Include(p => p.Lease)
                .ThenInclude(l => l.Unit)
            .Where(p => p.Status == RentPaymentStatus.Paid || p.Status == RentPaymentStatus.PartiallyPaid);

        if (propertyId.HasValue)
        {
            revenueQuery = revenueQuery.Where(p => p.Lease.Unit.PropertyId == propertyId.Value);
        }

        if (year.HasValue)
        {
            revenueQuery = revenueQuery.Where(p => p.DueDate.Year == year.Value);
        }

        if (month.HasValue)
        {
            revenueQuery = revenueQuery.Where(p => p.DueDate.Month == month.Value);
        }

        var totalRevenue = await revenueQuery.SumAsync(p => p.PaidAmount, cancellationToken);

        // 2. Expenses: All Operating Expenses from Expenses
        var expenseQuery = _context.Expenses
            .AsNoTracking()
            .AsQueryable();

        if (propertyId.HasValue)
        {
            expenseQuery = expenseQuery.Where(e => e.PropertyId == propertyId.Value);
        }

        if (year.HasValue)
        {
            expenseQuery = expenseQuery.Where(e => e.ExpenseDate.Year == year.Value);
        }

        if (month.HasValue)
        {
            expenseQuery = expenseQuery.Where(e => e.ExpenseDate.Month == month.Value);
        }

        var totalExpenses = await expenseQuery.SumAsync(e => e.Amount, cancellationToken);
        var totalExpenseCount = await expenseQuery.CountAsync(cancellationToken);

        var expensesByCategoryList = await expenseQuery
            .GroupBy(e => e.Category)
            .Select(g => new { Category = g.Key, Total = g.Sum(e => e.Amount) })
            .ToListAsync(cancellationToken);

        var expensesByCategoryDict = expensesByCategoryList
            .ToDictionary(k => k.Category.ToString(), v => v.Total);

        // 3. Metadata
        string? propertyName = null;
        var currency = "USD";

        if (propertyId.HasValue)
        {
            var prop = await _context.Properties
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == propertyId.Value, cancellationToken);

            if (prop != null)
            {
                propertyName = prop.Name;
                currency = prop.NativeCurrency;
            }
        }

        var period = (year.HasValue, month.HasValue) switch
        {
            (true, true) => $"{year:D4}-{month:D2}",
            (true, false) => $"{year:D4} Annual",
            _ => "All-Time"
        };

        return new NetOperatingIncomeDto
        {
            PropertyId = propertyId,
            PropertyName = propertyName,
            Currency = currency,
            Period = period,
            TotalRevenue = totalRevenue,
            TotalExpenses = totalExpenses,
            ExpensesByCategory = expensesByCategoryDict,
            TotalExpenseRecords = totalExpenseCount
        };
    }
}
