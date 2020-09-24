using AutoMapper;
using PriceLists.Models;
using PriceLists.Models.ViewModels;
using PriceListsEntity = PriceLists.Entities.PriceLists;

namespace PriceLists.Mappers
{
    public class PriceListsProfile : Profile
    {
        public PriceListsProfile()
        {
            CreateMap<PriceListsEntity, PriceListsModel>().ReverseMap();
            CreateMap<PriceListsEntity, PriceListsViewModel>()
                .ForMember(dest => dest.Customers, opt => opt.Ignore())
                .ForMember(dest => dest.Products, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}
