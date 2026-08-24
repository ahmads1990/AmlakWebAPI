using Amlak.Application.DTOs.Tenants;

namespace Amlak.Application.Interfaces;

public interface ITenantService
{
    Task<(IEnumerable<TenantDto> Data, int TotalCount)> GetTenantsAsync(ListTenantsDto dto, CancellationToken cancellationToken = default);
    Task<(TenantOperationResult Result, TenantDto? Data)> GetTenantByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(TenantOperationResult Result, int Id)> CreateTenantAsync(CreateTenantDto dto, CancellationToken cancellationToken = default);
    Task<TenantOperationResult> UpdateTenantAsync(int id, UpdateTenantDto dto, CancellationToken cancellationToken = default);
    Task<TenantOperationResult> DeleteTenantAsync(int id, CancellationToken cancellationToken = default);
}
