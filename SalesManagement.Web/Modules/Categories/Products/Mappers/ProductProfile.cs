using Products.Entities;
using Products.Mappers.Converters;
using Products.Models;
using ProfileMapper = AutoMapper.Profile;

namespace Products.Mappers
{
    public class ProductProfile : ProfileMapper
    {
        public ProductProfile()
        {
            CreateMap<int, ProductCategoryModel>().ConvertUsing<ProductCategoryConverter>();
            CreateMap<ProductCategoryModel, int>().ConvertUsing<ProductCategoryConverter>();

            CreateMap<Product, ProductModel>()
                .ForMember(x => x.Category, opt => opt.MapFrom(src => src.CategoryId));
            CreateMap<ProductModel, Product>()
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Category));
        }
    }
}
