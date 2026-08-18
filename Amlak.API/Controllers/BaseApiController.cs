using Microsoft.AspNetCore.Mvc;
using Amlak.Application.Common.Responses;

namespace Amlak.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    protected ActionResult<ApiResponse<T>> Success<T>(T data, string message = "Success", int statusCode = 200)
    {
        return StatusCode(statusCode, ApiResponse<T>.SuccessResult(data, message, statusCode));
    }

    protected ActionResult<ApiResponse<object>> SuccessMessage(string message = "Success", int statusCode = 200)
    {
        return StatusCode(statusCode, ApiResponse<object>.SuccessResult(new { }, message, statusCode));
    }

    protected ActionResult<ApiResponse<T>> Failure<T>(string message, List<string>? errors = null, int statusCode = 400)
    {
        return StatusCode(statusCode, ApiResponse<T>.FailureResult(message, errors, statusCode));
    }

    protected ActionResult<ApiResponse<T>> CreatedSuccess<T>(string actionName, object? routeValues, T data, string message = "Resource created successfully.")
    {
        return CreatedAtAction(actionName, routeValues, ApiResponse<T>.SuccessResult(data, message, 201));
    }
}
