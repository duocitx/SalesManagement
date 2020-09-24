using Journal.Models;
using People.Entities;
using ProfileMapper = AutoMapper.Profile;

namespace Journal.Mappers
{
    public class PersonProfile : ProfileMapper
    {
        public PersonProfile()
        {
            CreateMap<Person, PersonModel>().ReverseMap();
        }
    }
}
