using DSoft;
using DSoft.Dependency;
using Warehouses.Services;

namespace Warehouses
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IWarehouseService, WarehouseService>();
        }
    }
}
