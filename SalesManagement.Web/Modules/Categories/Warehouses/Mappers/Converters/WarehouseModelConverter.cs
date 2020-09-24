using AutoMapper;
using DSoft.Web.Mvc;
using System.Linq;
using Warehouses.Models;
using Warehouses.Services;

namespace Warehouses.Mappers.Converters
{
    public class WarehouseModelConverter : ITypeConverter<string, WarehouseModel>, ITypeConverter<WarehouseModel, string>
    {
        public string Convert(WarehouseModel source, string destination, ResolutionContext context)
        {
            if (source == null)
            {
                return string.Empty;
            }
            return source.Code;
        }

        public WarehouseModel Convert(string source, WarehouseModel destination, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return new WarehouseModel
                {
                    Id = 0,
                    Title = ""
                };
            }
            var service = Engine.Current.Container.Resolve<IWarehouseService>();
            var entity = service.Search(x => x.Code == source).FirstOrDefault();
            if (entity == null)
            {
                return new WarehouseModel
                {
                    Id = 0,
                    Title = ""
                };
            }
            destination = Mapper.Map<WarehouseModel>(entity);
            return destination;
        }
    }
}
