using Address.Models;
using Address.Services;
using AutoMapper;
using DSoft.Web.Mvc;

namespace Address.Mappers.Converters
{
    public class LocationModelConverter : ITypeConverter<int, LocationModel>, ITypeConverter<LocationModel, int>
    {
        public LocationModel Convert(int source, LocationModel destination, ResolutionContext context)
        {
            if (source <= 0)
            {
                return new LocationModel
                {
                    Id = 0,
                    Title = ""
                };
            }
            var service = Engine.Current.Container.Resolve<ILocationService>();
            var location = service.Single(source).Result;
            if (location == null)
            {
                return new LocationModel
                {
                    Id = 0,
                    Title = ""
                };
            }
            destination = Mapper.Map<LocationModel>(location);
            return destination;
        }

        public int Convert(LocationModel source, int destination, ResolutionContext context)
        {
            if (source == null)
            {
                return 0;
            }
            return source.Id;
        }
    }
}
