using DSoft;
using DSoft.Dependency;
using Stock.Services;

namespace Vouchers
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IStockService, StockService>();
            container.Register<IStockService, ImportStockService>("Import");
            container.Register<IStockService, ExportStockService>("Export");
            container.Register<IStockService, ReturnStockService>("Return");
            container.Register<IStockService, TransferStockService>("Transfer");
        }
    }
}
