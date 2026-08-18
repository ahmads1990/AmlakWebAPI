using Amlak.API.Models.Responses;
using Amlak.Application;

namespace Amlak.API.Extensions;

public static class ServiceResultExtensions
{
    public static ApiErrorCode ToApiErrorCode(this UserOperationResult result)
    {
        return result switch
        {
            UserOperationResult.Success => ApiErrorCode.None,
            UserOperationResult.EmailDuplicated => ApiErrorCode.EmailAlreadyExists,
            UserOperationResult.InvalidCredentials => ApiErrorCode.InvalidCredentials,
            UserOperationResult.UserNotFound => ApiErrorCode.UserNotFound,
            UserOperationResult.InvalidUserId => ApiErrorCode.ResourceNotFound,
            UserOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            UserOperationResult.TokenGenerationFailed => ApiErrorCode.InternalServerError,
            UserOperationResult.InvalidRefreshToken => ApiErrorCode.InvalidToken,
            UserOperationResult.ExpiredRefreshToken => ApiErrorCode.ExpiredToken,
            _ => ApiErrorCode.InternalServerError
        };
    }
}
