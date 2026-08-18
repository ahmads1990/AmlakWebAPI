using System.Net;
using System.Text.Json;
using Amlak.Application.Common.Exceptions;
using Amlak.Application.Common.Responses;

namespace Amlak.API.Middlewares;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = context.Response;
        response.ContentType = "application/json";

        int statusCode;
        string message;
        List<string>? errors = null;

        switch (exception)
        {
            case ValidationException valEx:
                statusCode = (int)HttpStatusCode.UnprocessableEntity;
                message = valEx.Message;
                errors = valEx.Errors;
                _logger.LogWarning("Validation failure: {Message} | Errors: {Errors}", valEx.Message, string.Join("; ", valEx.Errors ?? []));
                break;

            case NotFoundException notFoundEx:
                statusCode = (int)HttpStatusCode.NotFound;
                message = notFoundEx.Message;
                _logger.LogWarning("Resource not found: {Message}", notFoundEx.Message);
                break;

            case UnauthorizedException unauthEx:
                statusCode = (int)HttpStatusCode.Unauthorized;
                message = unauthEx.Message;
                _logger.LogWarning("Unauthorized access attempt: {Message}", unauthEx.Message);
                break;

            case ForbiddenException forbiddenEx:
                statusCode = (int)HttpStatusCode.Forbidden;
                message = forbiddenEx.Message;
                _logger.LogWarning("Forbidden access attempt: {Message}", forbiddenEx.Message);
                break;

            case AppException appEx:
                statusCode = appEx.StatusCode;
                message = appEx.Message;
                errors = appEx.Errors;
                _logger.LogWarning("Application exception: {Message}", appEx.Message);
                break;

            default:
                statusCode = (int)HttpStatusCode.InternalServerError;
                message = _env.IsDevelopment()
                    ? exception.Message
                    : "An internal server error occurred. Please try again later.";
                if (_env.IsDevelopment())
                {
                    errors = [exception.StackTrace ?? string.Empty];
                }
                _logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);
                break;
        }

        response.StatusCode = statusCode;
        var apiResponse = ApiResponse<object>.FailureResult(message, errors, statusCode);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        await response.WriteAsync(JsonSerializer.Serialize(apiResponse, jsonOptions));
    }
}
