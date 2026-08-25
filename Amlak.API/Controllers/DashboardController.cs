using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Models.Responses;
using Amlak.Application.DTOs.Dashboard;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[Authorize]
public class DashboardController : BaseController
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    /// <summary>
    /// Retrieves executive dashboard overview consolidating Action Radar, Multi-Currency Cash Flow, Vacancy Loss, and Property Scorecards.
    /// </summary>
    [HttpGet("overview")]
    [ProducesResponseType(typeof(SuccessResponse<ExecutiveDashboardOverviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ExecutiveDashboardOverviewDto>>> GetOverview(CancellationToken cancellationToken)
    {
        var overview = await _dashboardService.GetOverviewAsync(cancellationToken);
        return Ok(new SuccessResponse<ExecutiveDashboardOverviewDto>(overview));
    }

    /// <summary>
    /// Retrieves urgent action items: overdue payments, leases expiring in 30/60 days, emergency/unassigned maintenance, and turnover units.
    /// </summary>
    [HttpGet("action-radar")]
    [ProducesResponseType(typeof(SuccessResponse<ActionRadarDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ActionRadarDto>>> GetActionRadar(CancellationToken cancellationToken)
    {
        var radar = await _dashboardService.GetActionRadarAsync(cancellationToken);
        return Ok(new SuccessResponse<ActionRadarDto>(radar));
    }

    /// <summary>
    /// Retrieves portfolio-wide cash flow normalized to USD base currency (Expected vs Collected rent, Operating Expenses, Net Operating Income).
    /// </summary>
    [HttpGet("cashflow")]
    [ProducesResponseType(typeof(SuccessResponse<PortfolioCashFlowDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PortfolioCashFlowDto>>> GetCashFlow(
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken cancellationToken)
    {
        var cashflow = await _dashboardService.GetCashFlowAsync(year, month, cancellationToken);
        return Ok(new SuccessResponse<PortfolioCashFlowDto>(cashflow));
    }

    /// <summary>
    /// Retrieves cumulative dollars lost from vacant and turnover units across all properties, normalized to USD.
    /// </summary>
    [HttpGet("vacancy-loss")]
    [ProducesResponseType(typeof(SuccessResponse<VacancyLossDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<VacancyLossDto>>> GetVacancyLoss(CancellationToken cancellationToken)
    {
        var vacancyLoss = await _dashboardService.GetVacancyLossAsync(cancellationToken);
        return Ok(new SuccessResponse<VacancyLossDto>(vacancyLoss));
    }

    /// <summary>
    /// Retrieves algorithmic property health scorecards (Score 0-100, Grade A/B/C/F) measuring occupancy, collection rate, NOI, and work order health.
    /// </summary>
    [HttpGet("scorecards")]
    [ProducesResponseType(typeof(SuccessResponse<IEnumerable<PropertyHealthScorecardDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<PropertyHealthScorecardDto>>>> GetScorecards(CancellationToken cancellationToken)
    {
        var scorecards = await _dashboardService.GetPropertyScorecardsAsync(cancellationToken);
        return Ok(new SuccessResponse<IEnumerable<PropertyHealthScorecardDto>>(scorecards));
    }
}
