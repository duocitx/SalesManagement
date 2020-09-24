using Address.Entities;
using Address.Mappers.Converters;
using Address.Models;
using ProfileMapper = AutoMapper.Profile;

namespace Address.Mappers
{
    public class LocationProfile : ProfileMapper
    {
        public LocationProfile()
        {
            CreateMap<int, LocationModel>().ConvertUsing<LocationModelConverter>();
            CreateMap<LocationModel, int>().ConvertUsing<LocationModelConverter>();
            CreateMap<string, LocationType>().ConvertUsing<LocationTypeConvert>();
            CreateMap<LocationType, string>().ConvertUsing<LocationTypeConvert>();

            CreateMap<Location, LocationModel>().ReverseMap();
            CreateMap<Location, ProvinceModel>().ReverseMap();

            CreateMap<Location, DistrictModel>()
                .ForMember(x => x.Province, opt => opt.MapFrom(src => src.ProvinceId));
            CreateMap<DistrictModel, Location>()
                .ForMember(dest => dest.ProvinceId, opt => opt.MapFrom(src => src.Province));

            CreateMap<Location, WardModel>()
                .ForMember(x => x.Province, opt => opt.MapFrom(src => src.ProvinceId))
                .ForMember(x => x.District, opt => opt.MapFrom(src => src.DistrictId));
            CreateMap<WardModel, Location>()
                .ForMember(dest => dest.ProvinceId, opt => opt.MapFrom(src => src.Province))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District));

            CreateMap<Location, VillageModel>()
                .ForMember(x => x.Province, opt => opt.MapFrom(src => src.ProvinceId))
                .ForMember(x => x.District, opt => opt.MapFrom(src => src.DistrictId))
                .ForMember(x => x.Ward, opt => opt.MapFrom(src => src.WardId));
            CreateMap<VillageModel, Location>()
                .ForMember(dest => dest.ProvinceId, opt => opt.MapFrom(src => src.Province))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District))
                .ForMember(dest => dest.WardId, opt => opt.MapFrom(src => src.Ward));
        }
    }
}
