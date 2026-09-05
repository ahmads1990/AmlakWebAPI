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

    public static ApiErrorCode ToApiErrorCode(this LeaseOperationResult result)
    {
        return result switch
        {
            LeaseOperationResult.Success => ApiErrorCode.None,
            LeaseOperationResult.NotFound => ApiErrorCode.LeaseNotFound,
            LeaseOperationResult.UnitNotFound => ApiErrorCode.UnitNotFound,
            LeaseOperationResult.TenantNotFound => ApiErrorCode.TenantNotFound,
            LeaseOperationResult.UnitNotAvailable => ApiErrorCode.UnitNotAvailable,
            LeaseOperationResult.OverlappingLease => ApiErrorCode.OverlappingLease,
            LeaseOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            LeaseOperationResult.InvalidStatusTransition => ApiErrorCode.InvalidLeaseStatusTransition,
            _ => ApiErrorCode.InternalServerError
        };
    }

    public static ApiErrorCode ToApiErrorCode(this RentRollOperationResult result)
    {
        return result switch
        {
            RentRollOperationResult.Success => ApiErrorCode.None,
            RentRollOperationResult.NotFound => ApiErrorCode.ResourceNotFound,
            RentRollOperationResult.LeaseNotFound => ApiErrorCode.LeaseNotFound,
            RentRollOperationResult.InvalidPaymentAmount => ApiErrorCode.InvalidPaymentAmount,
            RentRollOperationResult.PaymentAlreadySettled => ApiErrorCode.PaymentAlreadySettled,
            RentRollOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            _ => ApiErrorCode.InternalServerError
        };
    }

    public static ApiErrorCode ToApiErrorCode(this VendorOperationResult result)
    {
        return result switch
        {
            VendorOperationResult.Success => ApiErrorCode.None,
            VendorOperationResult.NotFound => ApiErrorCode.VendorNotFound,
            VendorOperationResult.DuplicateEmail => ApiErrorCode.DuplicateVendorEmail,
            VendorOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            VendorOperationResult.HasActiveTickets => ApiErrorCode.VendorHasActiveTickets,
            _ => ApiErrorCode.InternalServerError
        };
    }

    public static ApiErrorCode ToApiErrorCode(this MaintenanceOperationResult result)
    {
        return result switch
        {
            MaintenanceOperationResult.Success => ApiErrorCode.None,
            MaintenanceOperationResult.NotFound => ApiErrorCode.MaintenanceTicketNotFound,
            MaintenanceOperationResult.PropertyNotFound => ApiErrorCode.PropertyNotFound,
            MaintenanceOperationResult.UnitNotFound => ApiErrorCode.UnitNotFound,
            MaintenanceOperationResult.TenantNotFound => ApiErrorCode.TenantNotFound,
            MaintenanceOperationResult.VendorNotFound => ApiErrorCode.VendorNotFound,
            MaintenanceOperationResult.InvalidStatusTransition => ApiErrorCode.InvalidMaintenanceStatusTransition,
            MaintenanceOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            _ => ApiErrorCode.InternalServerError
        };
    }

    public static ApiErrorCode ToApiErrorCode(this ExpenseOperationResult result)
    {
        return result switch
        {
            ExpenseOperationResult.Success => ApiErrorCode.None,
            ExpenseOperationResult.NotFound => ApiErrorCode.ExpenseNotFound,
            ExpenseOperationResult.PropertyNotFound => ApiErrorCode.PropertyNotFound,
            ExpenseOperationResult.UnitNotFound => ApiErrorCode.UnitNotFound,
            ExpenseOperationResult.VendorNotFound => ApiErrorCode.VendorNotFound,
            ExpenseOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            _ => ApiErrorCode.InternalServerError
        };
    }

    public static ApiErrorCode ToApiErrorCode(this CurrencyOperationResult result)
    {
        return result switch
        {
            CurrencyOperationResult.Success => ApiErrorCode.None,
            CurrencyOperationResult.NotFound => ApiErrorCode.ResourceNotFound,
            CurrencyOperationResult.InvalidCurrencyCode => ApiErrorCode.InvalidCurrencyCode,
            CurrencyOperationResult.InvalidRate => ApiErrorCode.InvalidExchangeRate,
            CurrencyOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            _ => ApiErrorCode.InternalServerError
        };
    }

    public static ApiErrorCode ToApiErrorCode(this RentalApplicationOperationResult result)
    {
        return result switch
        {
            RentalApplicationOperationResult.Success => ApiErrorCode.None,
            RentalApplicationOperationResult.NotFound => ApiErrorCode.RentalApplicationNotFound,
            RentalApplicationOperationResult.PropertyNotFound => ApiErrorCode.PropertyNotFound,
            RentalApplicationOperationResult.UnitNotFound => ApiErrorCode.UnitNotFound,
            RentalApplicationOperationResult.UnitNotAvailable => ApiErrorCode.UnitNotAvailable,
            RentalApplicationOperationResult.ApplicationAlreadyProcessed => ApiErrorCode.ApplicationAlreadyProcessed,
            RentalApplicationOperationResult.InvalidStatusTransition => ApiErrorCode.InvalidApplicationStatusTransition,
            RentalApplicationOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            _ => ApiErrorCode.InternalServerError
        };
    }

    public static ApiErrorCode ToApiErrorCode(this AuditOperationResult result)
    {
        return result switch
        {
            AuditOperationResult.Success => ApiErrorCode.None,
            AuditOperationResult.NotFound => ApiErrorCode.AuditLogNotFound,
            AuditOperationResult.ValidationFailed => ApiErrorCode.ValidationFailed,
            _ => ApiErrorCode.InternalServerError
        };
    }
}
