using Mapster;
using Amlak.Application.DTOs.Auth;
using Amlak.Application.DTOs.Properties;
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
    }
}
