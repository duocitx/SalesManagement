using People.Entities;
using Report.Models;
using ProfileMapper = AutoMapper.Profile;

namespace Report.Mappers
{
    public class PersonProfile : ProfileMapper
    {
        public PersonProfile()
        {
            CreateMap<Person, PersonModel>().ReverseMap();
        }
    }
}
