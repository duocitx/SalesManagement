using AutoMapper;
using Report.Models;

namespace Report.Mappers
{
    public class InventoryProfile : Profile
    {
        public InventoryProfile()
        {
            CreateMap<Inventory, InventoryModel>()
                .ForMember(dest => dest.Product, opt => opt.MapFrom(src => src.ProductCode));
            CreateMap<InventoryModel, Inventory>()
                .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.Product));
        }
    }
}
