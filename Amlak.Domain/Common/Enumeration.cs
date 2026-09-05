namespace Amlak.Domain.Common;

public enum UserRole
{
    Admin = 0,
    PropertyManager = 1,
    Landlord = 2,
    Tenant = 3,
    Vendor = 4
}

public enum PropertyType
{
    ResidentialApartments = 0,
    CommercialRetail = 1,
    SingleFamilyHome = 2,
    MixedUse = 3,
    Villa = 4,
    OfficeBuilding = 5,
    IndustrialWarehouse = 6
}

public enum UnitType
{
    Studio = 0,
    OneBedroom = 1,
    TwoBedroom = 2,
    ThreeBedroom = 3,
    Penthouse = 4,
    RetailShop = 5,
    OfficeSpace = 6,
    Warehouse = 7,
    Other = 8
}

public enum UnitStatus
{
    Available = 0,
    Occupied = 1,
    Turnover = 2,
    UnderMaintenance = 3
}

public enum TenantStatus
{
    Active = 0,
    Inactive = 1,
    Pending = 2,
    Blacklisted = 3
}

public enum LeaseStatus
{
    Draft = 0,
    Active = 1,
    Terminated = 2,
    Expired = 3,
    Renewed = 4
}

public enum RentPaymentStatus
{
    Pending = 0,
    Paid = 1,
    PartiallyPaid = 2,
    Overdue = 3,
    Cancelled = 4
}

public enum PaymentMethod
{
    BankTransfer = 0,
    CreditCard = 1,
    Cheque = 2,
    Cash = 3,
    Other = 4
}

public enum VendorSpecialty
{
    GeneralContractor = 0,
    Plumbing = 1,
    Electrical = 2,
    HVAC = 3,
    Carpentry = 4,
    Painting = 5,
    Cleaning = 6,
    Roofing = 7,
    ApplianceRepair = 8,
    PestControl = 9,
    Other = 10
}

public enum MaintenanceCategory
{
    Plumbing = 0,
    Electrical = 1,
    HVAC = 2,
    Appliance = 3,
    Structural = 4,
    Painting = 5,
    Cleaning = 6,
    Security = 7,
    Other = 8
}

public enum MaintenancePriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Emergency = 3
}

public enum MaintenanceStatus
{
    Reported = 0,
    Assigned = 1,
    InProgress = 2,
    OnHold = 3,
    Resolved = 4,
    Closed = 5,
    Cancelled = 6
}

public enum ExpenseCategory
{
    MaintenanceRepair = 0,
    Utilities = 1,
    PropertyTax = 2,
    Insurance = 3,
    ManagementFee = 4,
    MarketingAdvertising = 5,
    LegalProfessional = 6,
    CleaningTurnover = 7,
    CapitalImprovement = 8,
    Other = 9
}

public enum ApplicationStatus
{
    Pending = 0,
    UnderReview = 1,
    Approved = 2,
    Rejected = 3,
    Cancelled = 4
}

public enum EmploymentStatus
{
    Employed = 0,
    SelfEmployed = 1,
    BusinessOwner = 2,
    Student = 3,
    Retired = 4,
    Other = 5
}

public enum AuditAction
{
    RentAdjusted = 1,
    UnitStatusChanged = 2,
    UnitPublished = 3,
    UnitHidden = 4,
    LeaseCreated = 5,
    LeaseRenewed = 6,
    LeaseTerminated = 7,
    EvictionSubmitted = 8,
    PaymentRecorded = 9,
    PaymentVoided = 10,
    PropertyCreated = 11,
    PropertyUpdated = 12
}
