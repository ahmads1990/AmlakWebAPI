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

public enum PropertyOperationResult
{
    Success,
    NotFound,
    DuplicateCode,
    ValidationFailed,
    HasActiveUnits,
    UnknownError
}

public enum UnitOperationResult
{
    Success,
    NotFound,
    PropertyNotFound,
    DuplicateUnitNumber,
    ValidationFailed,
    InvalidStatusTransition,
    HasActiveLease,
    UnknownError
}

public enum TenantOperationResult
{
    Success,
    NotFound,
    DuplicateEmail,
    DuplicateNationalId,
    ValidationFailed,
    HasActiveLease,
    UnknownError
}

public enum SortingDirection
{
    Ascending = 0,
    Descending = 1
}
