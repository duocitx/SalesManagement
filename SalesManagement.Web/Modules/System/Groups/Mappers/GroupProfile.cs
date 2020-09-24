using Core.Entities;
using Groups.Models;
using ProfileMapper = AutoMapper.Profile;

namespace Groups.Mappers
{
    public class GroupProfile : ProfileMapper
    {
        public GroupProfile()
        {
            CreateMap<Group, GroupModel>().ReverseMap();
        }
    }
}
