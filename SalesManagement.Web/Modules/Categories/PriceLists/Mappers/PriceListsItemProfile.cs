using AutoMapper;
using PriceLists.Entities;
using PriceLists.Models;
using Products.Models;

namespace PriceLists.Mappers
{
    public class PriceListsItemProfile : Profile
    {
        public PriceListsItemProfile()
        {
            CreateMap<string, ProductModel>().ConvertUsing<ProductModelConverter>();
            CreateMap<ProductModel, string>().ConvertUsing<ProductModelConverter>();

            CreateMap<PriceListsItem, PriceListsItemModel>()
                .ForMember(dest => dest.Product, opt => opt.MapFrom(src => src.ProductCode));
            CreateMap<PriceListsItemModel, PriceListsItem>()
                .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.Product));
        }
    }
}
