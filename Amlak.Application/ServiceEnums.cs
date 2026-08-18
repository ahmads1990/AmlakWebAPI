namespace Amlak.Application;

public enum UserOperationResult
{
    Success,
    EmailDuplicated,
    InvalidCredentials,
    UserNotFound,
    InvalidUserId,
    ValidationFailed,
    TokenGenerationFailed,
    InvalidRefreshToken,
    ExpiredRefreshToken,
    UnknownError
}

public enum SortingDirection
{
    Ascending = 0,
    Descending = 1
}
