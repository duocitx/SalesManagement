using AutoMapper;
using DSoft.Web.Mvc;
using Products.Models;
using Products.Services;
using System.Linq;

namespace PriceLists.Mappers
{
    public class ProductModelConverter : ITypeConverter<string, ProductModel>, ITypeConverter<ProductModel, string>
    {
        public string Convert(ProductModel source, string destination, ResolutionContext context)
        {
            if (source == null)
            {
                return string.Empty;
            }
            return source.Code;
        }

        public ProductModel Convert(string source, ProductModel destination, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return new ProductModel
                {
                    Code = "",
                    Title = ""
                };
            }
            var service = Engine.Current.Container.Resolve<IProductService>();
            var entity = service.Search(x => x.Code == source).FirstOrDefault();
            if (entity == null)
            {
                return new ProductModel
                {
                    Code = "",
                    Title = ""
                };
            }
            destination = Mapper.Map<ProductModel>(entity);
            return destination;
        }
    }
}