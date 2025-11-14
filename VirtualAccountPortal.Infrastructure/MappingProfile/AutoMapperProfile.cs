using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.MappingProfile
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<AuthenticateUserDto, AccountUser>().ReverseMap();
            CreateMap<AuthenticateUserDto, AccountUser>().ReverseMap();
            CreateMap<AdminUserDto, AdminUser>().ReverseMap();
            CreateMap<UserResponseModel, AdminUser>().ReverseMap();
            CreateMap<AccountUser, NewUserDto>().ReverseMap();
        }
    }
}