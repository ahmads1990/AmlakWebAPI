namespace Amlak.Domain.Common;

public static class Constants
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string PropertyManager = "PropertyManager";
        public const string Landlord = "Landlord";
        public const string Tenant = "Tenant";
        public const string Vendor = "Vendor";

        public static readonly IReadOnlyList<string> All = [Admin, PropertyManager, Landlord, Tenant, Vendor];
    }

    public static class Policies
    {
        public const string RequireAdmin = "RequireAdmin";
        public const string RequireManagerOrAdmin = "RequireManagerOrAdmin";
        public const string RequireLandlordOrManagerOrAdmin = "RequireLandlordOrManagerOrAdmin";
    }
}
