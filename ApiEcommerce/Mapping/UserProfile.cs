using ApiEcommerce.Models;
using ApiEcommerce.Models.Dtos;
using Mapster;

namespace ApiEcommerce.Mapping;

public static class UserProfile
{
    public static void RegisterMappings()
    {
        TypeAdapterConfig<ApplicationUser, UserDataDto>.NewConfig().TwoWays();
        TypeAdapterConfig<ApplicationUser, UserDto>.NewConfig().TwoWays();
    }

}
