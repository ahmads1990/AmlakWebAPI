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
