using Core.Entities;
using Users.Models;
using ProfileMapper = AutoMapper.Profile;

namespace Core.Mappers
{
    public class UserProfile : ProfileMapper
    {
        public UserProfile()
        {
            CreateMap<User, UserModel>()
                .ForMember(dest => dest.FirstName, opt => opt.Ignore())
                .ForMember(dest => dest.LastName, opt => opt.Ignore())
                .ForMember(dest => dest.Birthday, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .ForMember(dest => dest.Position, opt => opt.Ignore())
                .ForMember(dest => dest.Email, opt => opt.Ignore())
                .ForMember(dest => dest.Mobile, opt => opt.Ignore())
                .ForMember(dest => dest.Groups, opt => opt.Ignore());
            CreateMap<UserModel, User>();

            CreateMap<Profile, UserModel>()
                .ForMember(dest => dest.UserName, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.Activated, opt => opt.Ignore())
                .ForMember(dest => dest.Groups, opt => opt.Ignore());
            CreateMap<UserModel, Profile>();
        }
    }
}
