using AutoMapper;
using DSoft.Web.Mvc;
using People.Services;
using Receipt.Models;
using System.Linq;

namespace Receipt.Mappers.Converters
{
    public class PersonModelConverter : ITypeConverter<string, PersonModel>, ITypeConverter<PersonModel, string>
    {
        public string Convert(PersonModel source, string destination, ResolutionContext context)
        {
            if (source == null)
            {
                return string.Empty;
            }
            return source.Code;
        }

        public PersonModel Convert(string source, PersonModel destination, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return new PersonModel
                {
                    Id = 0,
                    FullName = ""
                };
            }
            var service = Engine.Current.Container.Resolve<IPersonService>();
            var entity = service.Search(x => x.Code == source).FirstOrDefault();
            if (entity == null)
            {
                return new PersonModel
                {
                    Id = 0,
                    FullName = ""
                };
            }
            destination = Mapper.Map<PersonModel>(entity);
            return destination;
        }
    }
}
