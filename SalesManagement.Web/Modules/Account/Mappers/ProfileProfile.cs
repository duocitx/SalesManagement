using Account.Models;
using Core.Entities;
using ProfileMapper = AutoMapper.Profile;

namespace Account.Mappers
{
    public class ProfileProfile : ProfileMapper
    {
        public ProfileProfile()
        {
            CreateMap<Profile, ProfileModel>()
                .ForMember(dest => dest.File, opt => opt.Ignore());

            CreateMap<ProfileModel, Profile>();
        }
    }
}
