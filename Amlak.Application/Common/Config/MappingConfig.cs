using Mapster;
using Amlak.Application.DTOs.Applications;
using Amlak.Application.DTOs.Auth;
using Amlak.Application.DTOs.Currencies;
using Amlak.Application.DTOs.Expenses;
using Amlak.Application.DTOs.Leases;
using Amlak.Application.DTOs.Properties;
using Amlak.Application.DTOs.Maintenance;
using Amlak.Application.DTOs.RentRoll;
using Amlak.Application.DTOs.Tenants;
using Amlak.Application.DTOs.Units;
using Amlak.Application.DTOs.Vendors;
using Amlak.Domain.Entities;

namespace Amlak.Application.Common.Config;

public static class MappingConfig
{
    public static void ConfigureMappings()
    {
        TypeAdapterConfig<AppUser, UserDto>.NewConfig();
        TypeAdapterConfig<RegisterDto, AppUser>.NewConfig()
            .Ignore(dest => dest.PasswordHash);

        TypeAdapterConfig<Property, PropertyDto>.NewConfig();
        TypeAdapterConfig<CreatePropertyDto, Property>.NewConfig();
        TypeAdapterConfig<UpdatePropertyDto, Property>.NewConfig();

        TypeAdapterConfig<Unit, UnitDto>.NewConfig()
            .Map(dest => dest.PropertyName, src => src.Property.Name)
            .Map(dest => dest.PropertyCode, src => src.Property.Code)
            .Map(dest => dest.NativeCurrency, src => src.Property.NativeCurrency);

        TypeAdapterConfig<CreateUnitDto, Unit>.NewConfig();
        TypeAdapterConfig<UpdateUnitDto, Unit>.NewConfig();

        TypeAdapterConfig<Tenant, TenantDto>.NewConfig();
        TypeAdapterConfig<CreateTenantDto, Tenant>.NewConfig();
        TypeAdapterConfig<UpdateTenantDto, Tenant>.NewConfig();

        TypeAdapterConfig<Lease, LeaseDto>.NewConfig()
            .Map(dest => dest.UnitNumber, src => src.Unit.UnitNumber)
            .Map(dest => dest.PropertyId, src => src.Unit.PropertyId)
            .Map(dest => dest.PropertyName, src => src.Unit.Property.Name)
            .Map(dest => dest.PropertyCode, src => src.Unit.Property.Code)
            .Map(dest => dest.NativeCurrency, src => src.Unit.Property.NativeCurrency)
            .Map(dest => dest.TenantName, src => $"{src.Tenant.FirstName} {src.Tenant.LastName}".Trim())
            .Map(dest => dest.TenantEmail, src => src.Tenant.Email)
            .Map(dest => dest.TenantPhone, src => src.Tenant.PhoneNumber);

        TypeAdapterConfig<CreateLeaseDto, Lease>.NewConfig();
        TypeAdapterConfig<UpdateLeaseDto, Lease>.NewConfig();

        TypeAdapterConfig<RentPayment, RentPaymentDto>.NewConfig()
            .Map(dest => dest.UnitId, src => src.Lease.UnitId)
            .Map(dest => dest.UnitNumber, src => src.Lease.Unit.UnitNumber)
            .Map(dest => dest.PropertyId, src => src.Lease.Unit.PropertyId)
            .Map(dest => dest.PropertyName, src => src.Lease.Unit.Property.Name)
            .Map(dest => dest.PropertyCode, src => src.Lease.Unit.Property.Code)
            .Map(dest => dest.NativeCurrency, src => src.Lease.Unit.Property.NativeCurrency)
            .Map(dest => dest.TenantId, src => src.Lease.TenantId)
            .Map(dest => dest.TenantName, src => $"{src.Lease.Tenant.FirstName} {src.Lease.Tenant.LastName}".Trim());

        TypeAdapterConfig<Vendor, VendorDto>.NewConfig();
        TypeAdapterConfig<CreateVendorDto, Vendor>.NewConfig();
        TypeAdapterConfig<UpdateVendorDto, Vendor>.NewConfig();

        TypeAdapterConfig<MaintenanceTicket, MaintenanceTicketDto>.NewConfig()
            .Map(dest => dest.PropertyName, src => src.Property.Name)
            .Map(dest => dest.PropertyCode, src => src.Property.Code)
            .Map(dest => dest.NativeCurrency, src => src.Property.NativeCurrency)
            .Map(dest => dest.UnitNumber, src => src.Unit != null ? src.Unit.UnitNumber : null)
            .Map(dest => dest.TenantName, src => src.Tenant != null ? $"{src.Tenant.FirstName} {src.Tenant.LastName}".Trim() : null)
            .Map(dest => dest.TenantPhone, src => src.Tenant != null ? src.Tenant.PhoneNumber : null)
            .Map(dest => dest.VendorCompanyName, src => src.AssignedVendor != null ? src.AssignedVendor.CompanyName : null)
            .Map(dest => dest.VendorContactPerson, src => src.AssignedVendor != null ? src.AssignedVendor.ContactPerson : null)
            .Map(dest => dest.VendorPhone, src => src.AssignedVendor != null ? src.AssignedVendor.PhoneNumber : null);

        TypeAdapterConfig<CreateMaintenanceTicketDto, MaintenanceTicket>.NewConfig();
        TypeAdapterConfig<UpdateMaintenanceTicketDto, MaintenanceTicket>.NewConfig();

        TypeAdapterConfig<PropertyExpense, PropertyExpenseDto>.NewConfig()
            .Map(dest => dest.PropertyName, src => src.Property.Name)
            .Map(dest => dest.PropertyCode, src => src.Property.Code)
            .Map(dest => dest.NativeCurrency, src => src.Property.NativeCurrency)
            .Map(dest => dest.UnitNumber, src => src.Unit != null ? src.Unit.UnitNumber : null)
            .Map(dest => dest.MaintenanceTicketTitle, src => src.MaintenanceTicket != null ? src.MaintenanceTicket.Title : null)
            .Map(dest => dest.VendorCompanyName, src => src.Vendor != null ? src.Vendor.CompanyName : null);

        TypeAdapterConfig<CreateExpenseDto, PropertyExpense>.NewConfig();
        TypeAdapterConfig<UpdateExpenseDto, PropertyExpense>.NewConfig();

        TypeAdapterConfig<CurrencyRate, CurrencyRateDto>.NewConfig();
        TypeAdapterConfig<SetExchangeRateDto, CurrencyRate>.NewConfig();

        TypeAdapterConfig<RentalApplication, RentalApplicationDto>.NewConfig()
            .Map(dest => dest.PropertyName, src => src.Property.Name)
            .Map(dest => dest.PropertyCode, src => src.Property.Code)
            .Map(dest => dest.NativeCurrency, src => src.Property.NativeCurrency)
            .Map(dest => dest.UnitNumber, src => src.Unit.UnitNumber)
            .Map(dest => dest.UnitType, src => src.Unit.Type.ToString())
            .Map(dest => dest.AskingRent, src => src.Unit.AskingRent);

        TypeAdapterConfig<SubmitApplicationDto, RentalApplication>.NewConfig();

        TypeAdapterConfig<AuditLog, DTOs.Audit.AuditLogDto>.NewConfig();
        TypeAdapterConfig<DTOs.Audit.CreateAuditLogDto, AuditLog>.NewConfig();
    }
}
