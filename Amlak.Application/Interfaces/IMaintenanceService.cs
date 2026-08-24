using Amlak.Application.DTOs.Maintenance;

namespace Amlak.Application.Interfaces;

public interface IMaintenanceService
{
    Task<(IEnumerable<MaintenanceTicketDto> Data, int TotalCount)> GetTicketsAsync(ListMaintenanceTicketsDto dto, CancellationToken cancellationToken = default);
    Task<(MaintenanceOperationResult Result, MaintenanceTicketDto? Data)> GetTicketByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(MaintenanceOperationResult Result, int Id)> CreateTicketAsync(CreateMaintenanceTicketDto dto, CancellationToken cancellationToken = default);
    Task<MaintenanceOperationResult> UpdateTicketAsync(int id, UpdateMaintenanceTicketDto dto, CancellationToken cancellationToken = default);
    Task<MaintenanceOperationResult> AssignVendorAsync(int id, AssignVendorDto dto, CancellationToken cancellationToken = default);
    Task<MaintenanceOperationResult> UpdateStatusAsync(int id, UpdateTicketStatusDto dto, CancellationToken cancellationToken = default);
    Task<MaintenanceOperationResult> ResolveTicketAsync(int id, ResolveTicketDto dto, CancellationToken cancellationToken = default);
    Task<MaintenanceOperationResult> DeleteTicketAsync(int id, CancellationToken cancellationToken = default);
}
