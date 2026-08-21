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
