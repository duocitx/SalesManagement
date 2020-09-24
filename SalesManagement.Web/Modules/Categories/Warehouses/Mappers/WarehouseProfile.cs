using Warehouses.Entities;
using Warehouses.Mappers.Converters;
using Warehouses.Models;
using ProfileMapper = AutoMapper.Profile;

namespace Warehouses.Mappers
{
    public class WarehouseProfile : ProfileMapper
    {
        public WarehouseProfile()
        {
            CreateMap<string, WarehouseModel>().ConvertUsing<WarehouseModelConverter>();
            CreateMap<WarehouseModel, string>().ConvertUsing<WarehouseModelConverter>();

            CreateMap<Warehouse, WarehouseModel>()
                 .ForMember(x => x.Province, opt => opt.MapFrom(src => src.ProvinceId))
                 .ForMember(x => x.District, opt => opt.MapFrom(src => src.DistrictId))
                 .ForMember(x => x.Ward, opt => opt.MapFrom(src => src.WardId))
                 .ForMember(x => x.Village, opt => opt.MapFrom(src => src.VillageId));

            CreateMap<WarehouseModel, Warehouse>()
                .ForMember(dest => dest.ProvinceId, opt => opt.MapFrom(src => src.Province))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District))
                .ForMember(dest => dest.WardId, opt => opt.MapFrom(src => src.Ward))
                .ForMember(dest => dest.VillageId, opt => opt.MapFrom(src => src.Village));
        }
    }
}
