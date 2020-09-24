using Core.Entities;
using Users.Models;
using ProfileMapper = AutoMapper.Profile;

namespace Users.Mappers
{
    public class GroupProfile : ProfileMapper
    {
        public GroupProfile()
        {
            CreateMap<Group, GroupModel>().ReverseMap();
        }
    }
}
