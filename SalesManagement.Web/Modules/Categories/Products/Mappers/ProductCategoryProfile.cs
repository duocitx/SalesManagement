using Products.Entities;
using Products.Models;
using ProfileMapper = AutoMapper.Profile;

namespace Products.Mappers
{
    public class ProductCategoryProfile : ProfileMapper
    {
        public ProductCategoryProfile()
        {
            CreateMap<ProductCategory, ProductCategoryModel>().ReverseMap();
        }
    }
}
