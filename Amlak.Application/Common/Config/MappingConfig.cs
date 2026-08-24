using Mapster;
using Amlak.Application.DTOs.Auth;
using Amlak.Application.DTOs.Properties;
using Amlak.Application.DTOs.Tenants;
using Amlak.Application.DTOs.Units;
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
    }
}
