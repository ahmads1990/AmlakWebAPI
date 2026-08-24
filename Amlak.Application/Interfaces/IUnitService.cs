using Amlak.Application.DTOs.Units;

namespace Amlak.Application.Interfaces;

public interface IUnitService
{
    Task<(IEnumerable<UnitDto> Data, int TotalCount)> GetUnitsAsync(ListUnitsDto dto, CancellationToken cancellationToken = default);
    Task<(UnitOperationResult Result, UnitDto? Data)> GetUnitByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(UnitOperationResult Result, int Id)> CreateUnitAsync(CreateUnitDto dto, CancellationToken cancellationToken = default);
    Task<UnitOperationResult> UpdateUnitAsync(UpdateUnitDto dto, CancellationToken cancellationToken = default);
    Task<UnitOperationResult> DeleteUnitAsync(int id, CancellationToken cancellationToken = default);
    Task<UnitOperationResult> UpdateUnitStatusAsync(UnitStatusUpdateDto dto, CancellationToken cancellationToken = default);
    Task<(UnitOperationResult Result, UnitDrawerSummaryDto? Data)> GetUnitDrawerSummaryAsync(int id, CancellationToken cancellationToken = default);
}
