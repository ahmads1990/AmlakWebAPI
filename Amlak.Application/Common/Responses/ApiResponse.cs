namespace Amlak.Application.Common.Responses;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public int StatusCode { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public ApiResponse() { }

    public ApiResponse(bool success, string message, T? data = default, List<string>? errors = null, int statusCode = 200)
    {
        Success = success;
        Message = message;
        Data = data;
        Errors = errors;
        StatusCode = statusCode;
        Timestamp = DateTime.UtcNow;
    }

    public static ApiResponse<T> SuccessResult(T data, string message = "Success", int statusCode = 200)
    {
        return new ApiResponse<T>(true, message, data, null, statusCode);
    }

    public static ApiResponse<T> FailureResult(string message, List<string>? errors = null, int statusCode = 400)
    {
        return new ApiResponse<T>(false, message, default, errors, statusCode);
    }

    public static ApiResponse<T> FailureResult(string message, string error, int statusCode = 400)
    {
        return new ApiResponse<T>(false, message, default, [error], statusCode);
    }
}
