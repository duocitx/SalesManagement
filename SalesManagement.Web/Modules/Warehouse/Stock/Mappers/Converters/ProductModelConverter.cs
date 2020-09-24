using AutoMapper;
using DSoft.Web.Mvc;
using Products.Models;
using Products.Services;
using Stock.Models;
using System.Linq;

namespace Stock.Mappers.Converters
{
    public class ProductModelConverter :
        ITypeConverter<string, ProductImportModel>, ITypeConverter<ProductImportModel, string>,
        ITypeConverter<string, ProductExportModel>, ITypeConverter<ProductExportModel, string>,
        ITypeConverter<string, ProductTransferModel>, ITypeConverter<ProductTransferModel, string>,
        ITypeConverter<string, ProductModel>, ITypeConverter<ProductModel, string>
    {
        public string Convert(ProductImportModel source, string destination, ResolutionContext context)
        {
            if (source == null)
            {
                return string.Empty;
            }
            return source.Code;
        }

        public ProductImportModel Convert(string source, ProductImportModel destination, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return new ProductImportModel
                {
                    Code = "",
                    Title = ""
                };
            }
            var service = Engine.Current.Container.Resolve<IProductService>();
            var entity = service.Search(x => x.Code == source).FirstOrDefault();
            if (entity == null)
            {
                return new ProductImportModel
                {
                    Code = "",
                    Title = ""
                };
            }
            destination = Mapper.Map<ProductImportModel>(entity);
            return destination;
        }

        public string Convert(ProductExportModel source, string destination, ResolutionContext context)
        {
            if (source == null)
            {
                return string.Empty;
            }
            return source.Code;
        }

        public ProductExportModel Convert(string source, ProductExportModel destination, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return new ProductExportModel
                {
                    Code = "",
                    Title = ""
                };
            }
            var service = Engine.Current.Container.Resolve<IProductService>();
            var entity = service.Search(x => x.Code == source).FirstOrDefault();
            if (entity == null)
            {
                return new ProductExportModel
                {
                    Code = "",
                    Title = ""
                };
            }
            destination = Mapper.Map<ProductExportModel>(entity);
            return destination;
        }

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

        public string Convert(ProductTransferModel source, string destination, ResolutionContext context)
        {
            if (source == null)
            {
                return string.Empty;
            }
            return source.Code;
        }

        public ProductTransferModel Convert(string source, ProductTransferModel destination, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return new ProductTransferModel
                {
                    Code = "",
                    Title = ""
                };
            }
            var service = Engine.Current.Container.Resolve<IProductService>();
            var entity = service.Search(x => x.Code == source).FirstOrDefault();
            if (entity == null)
            {
                return new ProductTransferModel
                {
                    Code = "",
                    Title = ""
                };
            }
            destination = Mapper.Map<ProductTransferModel>(entity);
            return destination;
        }
    }
}
