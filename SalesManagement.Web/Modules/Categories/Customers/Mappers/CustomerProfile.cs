using Customers.Mappers.Converters;
using Customers.Models;
using People.Entities;
using ProfileMapper = AutoMapper.Profile;

namespace Customers.Mappers
{
    public class CustomerProfile : ProfileMapper
    {
        public CustomerProfile()
        {
            CreateMap<int, SaleStaffModel>().ConvertUsing<SaleStaffModelConverter>();
            CreateMap<SaleStaffModel, int>().ConvertUsing<SaleStaffModelConverter>();
            CreateMap<string, PriceListsModel>().ConvertUsing<PriceListsModelConverter>();
            CreateMap<PriceListsModel, string>().ConvertUsing<PriceListsModelConverter>();

            CreateMap<Person, CustomerModel>()
                .ForMember(x => x.Province, opt => opt.MapFrom(src => src.ProvinceId))
                .ForMember(x => x.District, opt => opt.MapFrom(src => src.DistrictId))
                .ForMember(x => x.Ward, opt => opt.MapFrom(src => src.WardId))
                .ForMember(x => x.Village, opt => opt.MapFrom(src => src.VillageId))
                .ForMember(x => x.SaleStaff, opt => opt.MapFrom(src => src.ParentId))
                .ForMember(x => x.PriceLists, opt => opt.MapFrom(src => src.PriceListsCode));
            CreateMap<CustomerModel, Person>()
                .ForMember(dest => dest.ProvinceId, opt => opt.MapFrom(src => src.Province))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District))
                .ForMember(dest => dest.WardId, opt => opt.MapFrom(src => src.Ward))
                .ForMember(dest => dest.VillageId, opt => opt.MapFrom(src => src.Village))
                .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.SaleStaff))
                .ForMember(dest => dest.PriceListsCode, opt => opt.MapFrom(src => src.PriceLists));
        }
    }
}
