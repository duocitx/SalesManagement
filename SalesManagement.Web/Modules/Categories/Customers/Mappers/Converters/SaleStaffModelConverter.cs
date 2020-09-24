using AutoMapper;
using Customers.Models;
using DSoft.Web.Mvc;
using People.Services;

namespace Customers.Mappers.Converters
{
    public class SaleStaffModelConverter : ITypeConverter<int, SaleStaffModel>, ITypeConverter<SaleStaffModel, int>
    {
        public SaleStaffModel Convert(int source, SaleStaffModel destination, ResolutionContext context)
        {
            if (source <= 0)
            {
                return new SaleStaffModel
                {
                    Id = 0,
                    FullName = "",
                    Mobile = "",
                    Code = ""
                };
            }
            var service = Engine.Current.Container.Resolve<IPersonService>();
            var entity = service.Single(source).ConfigureAwait(false).GetAwaiter().GetResult();
            if (entity == null)
            {
                return new SaleStaffModel
                {
                    Id = 0,
                    FullName = "",
                    Mobile = "",
                    Code = ""
                };
            }
            destination = Mapper.Map<SaleStaffModel>(entity);
            return destination;
        }

        public int Convert(SaleStaffModel source, int destination, ResolutionContext context)
        {
            if (source == null)
            {
                return 0;
            }
            return source.Id;
        }
    }
}
