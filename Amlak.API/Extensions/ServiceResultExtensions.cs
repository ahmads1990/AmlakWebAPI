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

    public static ApiErrorCode ToApiErrorCode(this PropertyOperationResult result)
    {
        return result switch
        {
            PropertyOperationResult.Success => ApiErrorCode.None,
            PropertyOperationResult.NotFound => ApiErrorCode.PropertyNotFound,
            PropertyOperationResult.DuplicateCode => ApiErrorCode.DuplicatePropertyCode,
            PropertyOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            PropertyOperationResult.HasActiveUnits => ApiErrorCode.PropertyHasActiveUnits,
            _ => ApiErrorCode.InternalServerError
        };
    }

    public static ApiErrorCode ToApiErrorCode(this UnitOperationResult result)
    {
        return result switch
        {
            UnitOperationResult.Success => ApiErrorCode.None,
            UnitOperationResult.NotFound => ApiErrorCode.UnitNotFound,
            UnitOperationResult.PropertyNotFound => ApiErrorCode.PropertyNotFound,
            UnitOperationResult.DuplicateUnitNumber => ApiErrorCode.DuplicateUnitNumber,
            UnitOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            UnitOperationResult.InvalidStatusTransition => ApiErrorCode.InvalidUnitStatusTransition,
            UnitOperationResult.HasActiveLease => ApiErrorCode.UnitHasActiveLease,
            _ => ApiErrorCode.InternalServerError
        };
    }

    public static ApiErrorCode ToApiErrorCode(this TenantOperationResult result)
    {
        return result switch
        {
            TenantOperationResult.Success => ApiErrorCode.None,
            TenantOperationResult.NotFound => ApiErrorCode.TenantNotFound,
            TenantOperationResult.DuplicateEmail => ApiErrorCode.DuplicateTenantEmail,
            TenantOperationResult.DuplicateNationalId => ApiErrorCode.DuplicateNationalId,
            TenantOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            TenantOperationResult.HasActiveLease => ApiErrorCode.TenantHasActiveLease,
            _ => ApiErrorCode.InternalServerError
        };
    }
}
