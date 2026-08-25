using Amlak.Application.DTOs.Dashboard;

namespace Amlak.Application.Interfaces;

public interface IDashboardService
{
    Task<ExecutiveDashboardOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default);
    Task<ActionRadarDto> GetActionRadarAsync(CancellationToken cancellationToken = default);
    Task<PortfolioCashFlowDto> GetCashFlowAsync(int? year = null, int? month = null, CancellationToken cancellationToken = default);
    Task<VacancyLossDto> GetVacancyLossAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<PropertyHealthScorecardDto>> GetPropertyScorecardsAsync(CancellationToken cancellationToken = default);
}
