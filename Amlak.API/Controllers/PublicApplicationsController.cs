using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Applications;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

[AllowAnonymous]
[Route("api/public/applications")]
public class PublicApplicationsController : BaseController
{
    private readonly IApplicationService _applicationService;

    public PublicApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    /// <summary>
    /// Public applicant intake endpoint allowing prospective tenants to submit rental applications.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse<int>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<int>>> SubmitApplication(
        [FromBody] SubmitApplicationDto dto,
        CancellationToken cancellationToken)
    {
        var (result, applicationId) = await _applicationService.SubmitApplicationAsync(dto, cancellationToken);

        return result switch
        {
            RentalApplicationOperationResult.Success => StatusCode(
                StatusCodes.Status201Created,
                new SuccessResponse<int>(applicationId, "Rental application submitted successfully. The property manager will review your submission shortly.")),
            RentalApplicationOperationResult.PropertyNotFound or
            RentalApplicationOperationResult.UnitNotFound => NotFound(new ErrorResponse<int>(result.ToApiErrorCode())),
            RentalApplicationOperationResult.UnitNotAvailable => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode())),
            _ => BadRequest(new ErrorResponse<int>(result.ToApiErrorCode()))
        };
    }
}
