using Address.Entities;
using DSoft.Data;
using SalesManagement.Web.Data;

namespace Address.Services
{
    public class LocationService : BaseService<DataContext, Location, int>, ILocationService
    {
        public LocationService(IRepository<DataContext, Location, int> repository) : base(repository)
        {
        }
    }
}
