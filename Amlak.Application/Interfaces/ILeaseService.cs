using Amlak.Application.DTOs.Leases;

namespace Amlak.Application.Interfaces;

public interface ILeaseService
{
    Task<(IEnumerable<LeaseDto> Data, int TotalCount)> GetLeasesAsync(ListLeasesDto dto, CancellationToken cancellationToken = default);
    Task<(LeaseOperationResult Result, LeaseDto? Data)> GetLeaseByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(LeaseOperationResult Result, int Id)> CreateLeaseAsync(CreateLeaseDto dto, CancellationToken cancellationToken = default);
    Task<LeaseOperationResult> UpdateLeaseAsync(int id, UpdateLeaseDto dto, CancellationToken cancellationToken = default);
    Task<LeaseOperationResult> TerminateLeaseAsync(int id, TerminateLeaseDto dto, CancellationToken cancellationToken = default);
    Task<(LeaseOperationResult Result, int NewLeaseId)> RenewLeaseAsync(int leaseId, RenewLeaseDto dto, CancellationToken cancellationToken = default);
}
