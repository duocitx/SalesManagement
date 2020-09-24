using Payment.Models;
using People.Entities;
using ProfileMapper = AutoMapper.Profile;

namespace Payment.Mappers
{
    public class PersonProfile : ProfileMapper
    {
        public PersonProfile()
        {
            CreateMap<Person, PersonModel>().ReverseMap();
        }
    }
}
