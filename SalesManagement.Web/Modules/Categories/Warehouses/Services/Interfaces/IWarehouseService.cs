using DSoft.Data;
using Warehouses.Entities;

namespace Warehouses.Services
{
    public interface IWarehouseService : IService<Warehouse, int>
    {
        string GenerateCode(string prefix);
    }
}
