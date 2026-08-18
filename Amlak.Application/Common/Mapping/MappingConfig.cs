using Mapster;
using Amlak.Application.DTOs.Auth;
using Amlak.Domain.Entities.Identity;

namespace Amlak.Application.Common.Mapping;

public static class MappingConfig
{
    public static void ConfigureMappings()
    {
        TypeAdapterConfig<AppUser, UserDto>.NewConfig();
        TypeAdapterConfig<RegisterDto, AppUser>.NewConfig()
            .Ignore(dest => dest.PasswordHash);
    }
}
