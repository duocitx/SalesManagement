using AutoMapper;
using DSoft.Web.Mvc;
using Products.Models;
using Products.Services;

namespace Products.Mappers.Converters
{
    public class ProductCategoryConverter : ITypeConverter<int, ProductCategoryModel>, ITypeConverter<ProductCategoryModel, int>
    {
        public ProductCategoryModel Convert(int source, ProductCategoryModel destination, ResolutionContext context)
        {
            if (source <= 0)
            {
                return new ProductCategoryModel
                {
                    Id = 0,
                    Title = ""
                };
            }
            var service = Engine.Current.Container.Resolve<IProductCategoryService>();
            var location = service.Single(source).Result;
            if (location == null)
            {
                return new ProductCategoryModel
                {
                    Id = 0,
                    Title = ""
                };
            }
            destination = Mapper.Map<ProductCategoryModel>(location);
            return destination;
        }

        public int Convert(ProductCategoryModel source, int destination, ResolutionContext context)
        {
            if (source == null)
            {
                return 0;
            }
            return source.Id;
        }
    }
}
