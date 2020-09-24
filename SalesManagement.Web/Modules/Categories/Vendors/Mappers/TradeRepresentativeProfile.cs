using AutoMapper;
using People.Entities;
using Vendors.Models;

namespace Vendors.Mappers
{
    public class TradeRepresentativeProfile : Profile
    {
        public TradeRepresentativeProfile()
        {
            CreateMap<Person, TradeRepresentativeModel>()
                .ForMember(x => x.Province, opt => opt.MapFrom(src => src.ProvinceId))
                .ForMember(x => x.District, opt => opt.MapFrom(src => src.DistrictId))
                .ForMember(x => x.Ward, opt => opt.MapFrom(src => src.WardId))
                .ForMember(x => x.Village, opt => opt.MapFrom(src => src.VillageId));
            CreateMap<TradeRepresentativeModel, Person>()
                .ForMember(dest => dest.ProvinceId, opt => opt.MapFrom(src => src.Province))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District))
                .ForMember(dest => dest.WardId, opt => opt.MapFrom(src => src.Ward))
                .ForMember(dest => dest.VillageId, opt => opt.MapFrom(src => src.Village));
        }
    }
}
