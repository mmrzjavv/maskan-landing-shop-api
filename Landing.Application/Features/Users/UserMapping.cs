using AutoMapper;
using static Landing.Application.Features.Users.DTOs.UserDto;
namespace Landing.Application.Features.Users
{
    public class UserMapping : Profile
    {
        public UserMapping()
        {
            CreateMap<Domain.Entities.Accounting.Users.User, UserGetRes>().ReverseMap();
            CreateMap<UserCreateReq, Domain.Entities.Accounting.Users.User>().ReverseMap();
            CreateMap<Domain.Entities.Accounting.Users.User, UserUpdateReq>().ReverseMap();
            CreateMap<LoginRes, Domain.Entities.Accounting.Users.User>().ReverseMap();
        }
    }
}