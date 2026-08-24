using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;
using Amlak.Application;
using Amlak.Application.DTOs.Maintenance;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;

namespace Amlak.Infrastructure.Services;

public class MaintenanceService : IMaintenanceService
{
    private readonly AppDbContext _context;
    private readonly ILogger<MaintenanceService> _logger;

    public MaintenanceService(AppDbContext context, ILogger<MaintenanceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(IEnumerable<MaintenanceTicketDto> Data, int TotalCount)> GetTicketsAsync(
        ListMaintenanceTicketsDto dto,
        CancellationToken cancellationToken = default)
    {
        var query = _context.MaintenanceTickets
            .AsNoTracking()
            .Include(t => t.Property)
            .Include(t => t.Unit)
            .Include(t => t.Tenant)
            .Include(t => t.AssignedVendor)
            .AsQueryable();

        if (dto.PropertyId.HasValue)
        {
            query = query.Where(t => t.PropertyId == dto.PropertyId.Value);
        }

        if (dto.UnitId.HasValue)
        {
            query = query.Where(t => t.UnitId == dto.UnitId.Value);
        }

        if (dto.TenantId.HasValue)
        {
            query = query.Where(t => t.TenantId == dto.TenantId.Value);
        }

        if (dto.VendorId.HasValue)
        {
            query = query.Where(t => t.AssignedVendorId == dto.VendorId.Value);
        }

        if (dto.Category.HasValue)
        {
            query = query.Where(t => t.Category == dto.Category.Value);
        }

        if (dto.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == dto.Priority.Value);
        }

        if (dto.Status.HasValue)
        {
            query = query.Where(t => t.Status == dto.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var search = dto.SearchTerm.Trim().ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(search) ||
                t.Description.ToLower().Contains(search) ||
                t.Property.Name.ToLower().Contains(search) ||
                (t.Unit != null && t.Unit.UnitNumber.ToLower().Contains(search)) ||
                (t.Tenant != null && (t.Tenant.FirstName.ToLower().Contains(search) || t.Tenant.LastName.ToLower().Contains(search))) ||
                (t.AssignedVendor != null && t.AssignedVendor.CompanyName.ToLower().Contains(search)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = dto.OrderBy?.ToLower() switch
        {
            "priority" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(t => t.Priority)
                : query.OrderBy(t => t.Priority),
            "status" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(t => t.Status)
                : query.OrderBy(t => t.Status),
            "estimatedcost" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(t => t.EstimatedCost)
                : query.OrderBy(t => t.EstimatedCost),
            "title" => dto.SortDirection == SortingDirection.Descending
                ? query.OrderByDescending(t => t.Title)
                : query.OrderBy(t => t.Title),
            _ => dto.SortDirection == SortingDirection.Ascending
                ? query.OrderBy(t => t.ReportedDate)
                : query.OrderByDescending(t => t.ReportedDate)
        };

        var items = await query
            .Skip((dto.PageIndex - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ProjectToType<MaintenanceTicketDto>()
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(MaintenanceOperationResult Result, MaintenanceTicketDto? Data)> GetTicketByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _context.MaintenanceTickets
            .AsNoTracking()
            .Include(t => t.Property)
            .Include(t => t.Unit)
            .Include(t => t.Tenant)
            .Include(t => t.AssignedVendor)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket == null)
        {
            return (MaintenanceOperationResult.NotFound, null);
        }

        return (MaintenanceOperationResult.Success, ticket.Adapt<MaintenanceTicketDto>());
    }

    public async Task<(MaintenanceOperationResult Result, int Id)> CreateTicketAsync(
        CreateMaintenanceTicketDto dto,
        CancellationToken cancellationToken = default)
    {
        var propertyExists = await _context.Properties
            .AnyAsync(p => p.Id == dto.PropertyId, cancellationToken);

        if (!propertyExists)
        {
            return (MaintenanceOperationResult.PropertyNotFound, 0);
        }

        if (dto.UnitId.HasValue)
        {
            var unitExists = await _context.Units
                .AnyAsync(u => u.Id == dto.UnitId.Value && u.PropertyId == dto.PropertyId, cancellationToken);

            if (!unitExists)
            {
                return (MaintenanceOperationResult.UnitNotFound, 0);
            }
        }

        if (dto.TenantId.HasValue)
        {
            var tenantExists = await _context.Tenants
                .AnyAsync(t => t.Id == dto.TenantId.Value, cancellationToken);

            if (!tenantExists)
            {
                return (MaintenanceOperationResult.TenantNotFound, 0);
            }
        }

        if (dto.AssignedVendorId.HasValue)
        {
            var vendorExists = await _context.Vendors
                .AnyAsync(v => v.Id == dto.AssignedVendorId.Value, cancellationToken);

            if (!vendorExists)
            {
                return (MaintenanceOperationResult.VendorNotFound, 0);
            }
        }

        var ticket = dto.Adapt<MaintenanceTicket>();
        ticket.ReportedDate = DateTime.UtcNow;
        ticket.Status = dto.AssignedVendorId.HasValue
            ? MaintenanceStatus.Assigned
            : MaintenanceStatus.Reported;

        await _context.MaintenanceTickets.AddAsync(ticket, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created maintenance ticket {Title} with ID {TicketId} for Property {PropertyId}",
            ticket.Title, ticket.Id, ticket.PropertyId);

        return (MaintenanceOperationResult.Success, ticket.Id);
    }

    public async Task<MaintenanceOperationResult> UpdateTicketAsync(
        int id,
        UpdateMaintenanceTicketDto dto,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _context.MaintenanceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket == null)
        {
            return MaintenanceOperationResult.NotFound;
        }

        dto.Adapt(ticket);

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated maintenance ticket ID {TicketId}", ticket.Id);

        return MaintenanceOperationResult.Success;
    }

    public async Task<MaintenanceOperationResult> AssignVendorAsync(
        int id,
        AssignVendorDto dto,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _context.MaintenanceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket == null)
        {
            return MaintenanceOperationResult.NotFound;
        }

        var vendorExists = await _context.Vendors
            .AnyAsync(v => v.Id == dto.VendorId, cancellationToken);

        if (!vendorExists)
        {
            return MaintenanceOperationResult.VendorNotFound;
        }

        ticket.AssignedVendorId = dto.VendorId;
        if (dto.ScheduledDate.HasValue)
        {
            ticket.ScheduledDate = dto.ScheduledDate.Value;
        }
        if (dto.EstimatedCost.HasValue)
        {
            ticket.EstimatedCost = dto.EstimatedCost.Value;
        }
        if (!string.IsNullOrEmpty(dto.Notes))
        {
            ticket.Notes = string.IsNullOrEmpty(ticket.Notes)
                ? dto.Notes
                : $"{ticket.Notes}\n{dto.Notes}";
        }

        if (ticket.Status == MaintenanceStatus.Reported)
        {
            ticket.Status = MaintenanceStatus.Assigned;
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Assigned vendor {VendorId} to maintenance ticket ID {TicketId}", dto.VendorId, ticket.Id);

        return MaintenanceOperationResult.Success;
    }

    public async Task<MaintenanceOperationResult> UpdateStatusAsync(
        int id,
        UpdateTicketStatusDto dto,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _context.MaintenanceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket == null)
        {
            return MaintenanceOperationResult.NotFound;
        }

        ticket.Status = dto.Status;
        if (!string.IsNullOrEmpty(dto.Notes))
        {
            ticket.Notes = string.IsNullOrEmpty(ticket.Notes)
                ? dto.Notes
                : $"{ticket.Notes}\n{dto.Notes}";
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated status of maintenance ticket ID {TicketId} to {Status}", ticket.Id, dto.Status);

        return MaintenanceOperationResult.Success;
    }

    public async Task<MaintenanceOperationResult> ResolveTicketAsync(
        int id,
        ResolveTicketDto dto,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _context.MaintenanceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket == null)
        {
            return MaintenanceOperationResult.NotFound;
        }

        ticket.Status = MaintenanceStatus.Resolved;
        ticket.ActualCost = dto.ActualCost;
        ticket.ResolutionDate = dto.ResolutionDate ?? DateTime.UtcNow;
        ticket.ResolutionNotes = dto.ResolutionNotes;

        // Automated Cost-to-Expense Pipeline: automatically create or update linked PropertyExpense
        if (dto.ActualCost > 0)
        {
            var existingExpense = await _context.Expenses
                .FirstOrDefaultAsync(e => e.MaintenanceTicketId == ticket.Id, cancellationToken);

            if (existingExpense != null)
            {
                existingExpense.Amount = dto.ActualCost;
                existingExpense.ExpenseDate = ticket.ResolutionDate.Value;
                existingExpense.Notes = dto.ResolutionNotes;
                existingExpense.VendorId = ticket.AssignedVendorId;
            }
            else
            {
                var expense = new PropertyExpense
                {
                    PropertyId = ticket.PropertyId,
                    UnitId = ticket.UnitId,
                    MaintenanceTicketId = ticket.Id,
                    VendorId = ticket.AssignedVendorId,
                    Title = $"Maintenance Work Order: {ticket.Title}",
                    Category = ExpenseCategory.MaintenanceRepair,
                    Amount = dto.ActualCost,
                    ExpenseDate = ticket.ResolutionDate.Value,
                    Notes = dto.ResolutionNotes
                };

                await _context.Expenses.AddAsync(expense, cancellationToken);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Resolved maintenance ticket ID {TicketId} with actual cost {ActualCost} and attributed expense",
            ticket.Id, dto.ActualCost);

        return MaintenanceOperationResult.Success;
    }

    public async Task<MaintenanceOperationResult> DeleteTicketAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _context.MaintenanceTickets
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket == null)
        {
            return MaintenanceOperationResult.NotFound;
        }

        _context.MaintenanceTickets.Remove(ticket);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted maintenance ticket ID {TicketId}", id);

        return MaintenanceOperationResult.Success;
    }
}
