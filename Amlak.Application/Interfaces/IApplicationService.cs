using Amlak.Application.DTOs.Applications;

namespace Amlak.Application.Interfaces;

public interface IApplicationService
{
    Task<(IEnumerable<RentalApplicationDto> Data, int TotalCount)> GetApplicationsAsync(ListApplicationsDto dto, CancellationToken cancellationToken = default);
    Task<(RentalApplicationOperationResult Result, RentalApplicationDto? Data)> GetApplicationByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(RentalApplicationOperationResult Result, int ApplicationId)> SubmitApplicationAsync(SubmitApplicationDto dto, CancellationToken cancellationToken = default);
    Task<RentalApplicationOperationResult> UpdateApplicationStatusAsync(int id, UpdateApplicationStatusDto dto, CancellationToken cancellationToken = default);
    Task<(RentalApplicationOperationResult Result, int LeaseId)> ApproveApplicationAsync(int id, ApproveApplicationDto dto, CancellationToken cancellationToken = default);
    Task<RentalApplicationOperationResult> RejectApplicationAsync(int id, RejectApplicationDto dto, CancellationToken cancellationToken = default);
}
