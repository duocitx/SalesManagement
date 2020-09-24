using DSoft.Data;
using SalesManagement.Web.Data;
using System.Linq;
using Warehouses.Entities;

namespace Warehouses.Services
{
    public class WarehouseService : BaseService<DataContext, Warehouse, int>, IWarehouseService
    {
        public WarehouseService(IRepository<DataContext, Warehouse, int> repository) : base(repository)
        {
        }

        public string GenerateCode(string prefix)
        {
            var lastIndex = Entities.Where(x => x.Code.StartsWith(prefix))
                .OrderByDescending(x => x.Code)
                .FirstOrDefault();
            if (lastIndex == default(Warehouse))
            {
                return $"{prefix}00001";
            }
            int index = int.Parse(lastIndex.Code.Replace(prefix, string.Empty)) + 1;
            return $"{prefix}{index.ToString("D5")}";
        }
    }
}
