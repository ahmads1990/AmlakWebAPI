using Amlak.Application.DTOs.RentRoll;

namespace Amlak.Application.Interfaces;

public interface IRentRollService
{
    Task<(IEnumerable<RentPaymentDto> Data, int TotalCount)> GetRentRollAsync(ListRentRollDto dto, CancellationToken cancellationToken = default);
    Task<IEnumerable<RentPaymentDto>> GetLeaseRentScheduleAsync(int leaseId, CancellationToken cancellationToken = default);
    Task<(RentRollOperationResult Result, RentPaymentDto? Data)> GetPaymentByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<RentRollOperationResult> RecordPaymentAsync(RecordPaymentDto dto, CancellationToken cancellationToken = default);
    Task<RentRollSummaryDto> GetRentRollSummaryAsync(int? propertyId, int? year, int? month, CancellationToken cancellationToken = default);
    Task<int> MarkOverduePaymentsAsync(CancellationToken cancellationToken = default);
    Task GenerateScheduleForLeaseAsync(int leaseId, CancellationToken cancellationToken = default);
}
