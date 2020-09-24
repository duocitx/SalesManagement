using AutoMapper;
using ProfileMapper = AutoMapper.Profile;

namespace People.Mappers
{
    public class PersonTypeProfile : ProfileMapper
    {
        public PersonTypeProfile()
        {
            CreateMap<string, PersonType>().ConvertUsing<PersonTypeConvert>();
            CreateMap<PersonType, string>().ConvertUsing<PersonTypeConvert>();
        }
    }

    public class PersonTypeConvert : ITypeConverter<string, PersonType>, ITypeConverter<PersonType, string>
    {
        public PersonType Convert(string source, PersonType destination, ResolutionContext context)
        {
            switch (source)
            {
                case "Vendor":
                    return PersonType.Vendor;
                case "Customer":
                    return PersonType.Customer;
                case "Employee":
                    return PersonType.Employee;
                default:
                    return PersonType.None;
            }
        }

        public string Convert(PersonType source, string destination, ResolutionContext context)
        {
            switch (source)
            {
                case PersonType.Employee:
                    return "Employee";
                case PersonType.Customer:
                    return "Customer";
                case PersonType.Vendor:
                    return "Vendor";
                default:
                    return "";
            }
        }
    }
}
