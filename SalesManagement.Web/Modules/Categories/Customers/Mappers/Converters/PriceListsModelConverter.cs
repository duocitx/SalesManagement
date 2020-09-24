using AutoMapper;
using Customers.Models;
using DSoft.Web.Mvc;
using PriceLists.Services;
using System.Linq;

namespace Customers.Mappers.Converters
{
    public class PriceListsModelConverter : ITypeConverter<PriceListsModel, string>, ITypeConverter<string, PriceListsModel>
    {
        public PriceListsModel Convert(string source, PriceListsModel destination, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return new PriceListsModel
                {
                    Title = "",
                    Code = ""
                };
            }
            var service = Engine.Current.Container.Resolve<IPriceListsService>();
            var entity = service.Search(x => x.Code == source).FirstOrDefault();
            if (entity == null)
            {
                return new PriceListsModel
                {
                    Title = "",
                    Code = ""
                };
            }
            destination = new PriceListsModel
            {
                Code = entity.Code,
                Title = entity.Title
            };
            return destination;
        }

        public string Convert(PriceListsModel source, string destination, ResolutionContext context)
        {
            if (source == null)
            {
                return string.Empty;
            }
            return source.Code;
        }
    }
}
