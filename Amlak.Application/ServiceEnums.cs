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

public enum LeaseOperationResult
{
    Success,
    NotFound,
    UnitNotFound,
    TenantNotFound,
    UnitNotAvailable,
    OverlappingLease,
    ValidationFailed,
    InvalidStatusTransition,
    UnknownError
}

public enum RentRollOperationResult
{
    Success,
    NotFound,
    LeaseNotFound,
    InvalidPaymentAmount,
    PaymentAlreadySettled,
    ValidationFailed,
    UnknownError
}

public enum VendorOperationResult
{
    Success,
    NotFound,
    DuplicateEmail,
    ValidationFailed,
    HasActiveTickets,
    UnknownError
}

public enum MaintenanceOperationResult
{
    Success,
    NotFound,
    PropertyNotFound,
    UnitNotFound,
    TenantNotFound,
    VendorNotFound,
    InvalidStatusTransition,
    ValidationFailed,
    UnknownError
}

public enum ExpenseOperationResult
{
    Success,
    NotFound,
    PropertyNotFound,
    UnitNotFound,
    VendorNotFound,
    ValidationFailed,
    UnknownError
}

public enum CurrencyOperationResult
{
    Success,
    NotFound,
    InvalidCurrencyCode,
    InvalidRate,
    ValidationFailed,
    UnknownError
}

public enum RentalApplicationOperationResult
{
    Success,
    NotFound,
    PropertyNotFound,
    UnitNotFound,
    UnitNotAvailable,
    ApplicationAlreadyProcessed,
    ValidationFailed,
    InvalidStatusTransition,
    UnknownError
}

public enum AuditOperationResult
{
    Success,
    NotFound,
    ValidationFailed,
    UnknownError
}

public enum SortingDirection
{
    Ascending = 0,
    Descending = 1
}
