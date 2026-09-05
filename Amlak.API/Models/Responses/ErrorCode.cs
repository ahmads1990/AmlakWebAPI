using Amlak.Application.Common.Attributes;

namespace Amlak.API.Models.Responses;

public enum ApiErrorCode
{
    [ErrorMessage("Success")]
    None = 0,

    // Authentication & Authorization (1000-1999)
    [ErrorMessage("Invalid email or password")]
    InvalidCredentials = 1001,

    [ErrorMessage("This email is already registered")]
    EmailAlreadyExists = 1002,

    [ErrorMessage("Your session has expired. Please login again")]
    ExpiredToken = 1003,

    [ErrorMessage("You must be logged in to access this resource")]
    Unauthorized = 1004,

    [ErrorMessage("You don't have permission to access this resource")]
    Forbidden = 1005,

    [ErrorMessage("Invalid token")]
    InvalidToken = 1006,

    // Validation Errors (2000-2999)
    [ErrorMessage("Validation failed")]
    ValidationFailed = 2000,

    // Resource & Domain Errors (3000-3999)
    [ErrorMessage("Resource not found")]
    ResourceNotFound = 3000,

    [ErrorMessage("User not found")]
    UserNotFound = 3001,

    [ErrorMessage("Property not found")]
    PropertyNotFound = 3002,

    [ErrorMessage("Unit not found")]
    UnitNotFound = 3003,

    [ErrorMessage("Tenant not found")]
    TenantNotFound = 3004,

    [ErrorMessage("Lease agreement not found")]
    LeaseNotFound = 3005,

    [ErrorMessage("A property with this code already exists")]
    DuplicatePropertyCode = 3010,

    [ErrorMessage("Cannot perform this action because the property has active units")]
    PropertyHasActiveUnits = 3011,

    [ErrorMessage("A unit with this number already exists for this property")]
    DuplicateUnitNumber = 3020,

    [ErrorMessage("Invalid unit status transition")]
    InvalidUnitStatusTransition = 3021,

    [ErrorMessage("Cannot perform this action because the unit has an active lease")]
    UnitHasActiveLease = 3022,

    [ErrorMessage("A tenant with this email already exists")]
    DuplicateTenantEmail = 3030,

    [ErrorMessage("A tenant with this national ID or passport number already exists")]
    DuplicateNationalId = 3031,

    [ErrorMessage("Cannot perform this action because the tenant has active lease agreements")]
    TenantHasActiveLease = 3032,

    [ErrorMessage("An overlapping active lease agreement already exists for this unit in the specified date range")]
    OverlappingLease = 3040,

    [ErrorMessage("The unit is not available for leasing")]
    UnitNotAvailable = 3041,

    [ErrorMessage("Invalid lease status transition")]
    InvalidLeaseStatusTransition = 3042,

    [ErrorMessage("Payment amount must be greater than zero and cannot exceed outstanding balance")]
    InvalidPaymentAmount = 3050,

    [ErrorMessage("This rent payment record has already been settled in full")]
    PaymentAlreadySettled = 3051,

    [ErrorMessage("Vendor not found")]
    VendorNotFound = 3060,

    [ErrorMessage("A vendor with this email already exists")]
    DuplicateVendorEmail = 3061,

    [ErrorMessage("Cannot perform this action because the vendor has active maintenance tickets")]
    VendorHasActiveTickets = 3062,

    [ErrorMessage("Maintenance ticket not found")]
    MaintenanceTicketNotFound = 3070,

    [ErrorMessage("Invalid maintenance ticket status transition")]
    InvalidMaintenanceStatusTransition = 3071,

    [ErrorMessage("Property expense record not found")]
    ExpenseNotFound = 3080,

    [ErrorMessage("Invalid currency code provided")]
    InvalidCurrencyCode = 3090,

    [ErrorMessage("Exchange rate must be greater than zero")]
    InvalidExchangeRate = 3091,

    [ErrorMessage("Rental application not found")]
    RentalApplicationNotFound = 3100,

    [ErrorMessage("This rental application has already been approved or processed")]
    ApplicationAlreadyProcessed = 3101,

    [ErrorMessage("Invalid rental application status transition")]
    InvalidApplicationStatusTransition = 3102,

    [ErrorMessage("Audit log entry not found")]
    AuditLogNotFound = 3110,

    // Server Errors (5000-5999)
    [ErrorMessage("An unexpected server error occurred")]
    InternalServerError = 5000
}
