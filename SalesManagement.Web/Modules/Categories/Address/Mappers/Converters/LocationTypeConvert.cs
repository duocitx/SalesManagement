using AutoMapper;

namespace Address.Mappers.Converters
{
    public class LocationTypeConvert : ITypeConverter<string, LocationType>, ITypeConverter<LocationType, string>
    {
        public LocationType Convert(string source, LocationType destination, ResolutionContext context)
        {
            switch (source)
            {
                case "Province":
                    return LocationType.Province;
                case "District":
                    return LocationType.District;
                case "Ward":
                    return LocationType.Ward;
                case "Village":
                    return LocationType.Village;
                default:
                    return LocationType.None;
            }
        }

        public string Convert(LocationType source, string destination, ResolutionContext context)
        {
            switch (source)
            {
                case LocationType.Province:
                    return "Province";
                case LocationType.District:
                    return "District";
                case LocationType.Ward:
                    return "Ward";
                case LocationType.Village:
                    return "Village";
                default:
                    return "";
            }
        }
    }
}
