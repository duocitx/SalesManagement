using People.Entities;
using Receipt.Models;
using ProfileMapper = AutoMapper.Profile;

namespace Receipt.Mappers
{
    public class PersonProfile : ProfileMapper
    {
        public PersonProfile()
        {
            CreateMap<Person, PersonModel>().ReverseMap();
        }
    }
}
