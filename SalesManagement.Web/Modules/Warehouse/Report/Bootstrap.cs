using DSoft;
using DSoft.Dependency;
using Report.Services;

namespace Report
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IInventoryReportService, InventoryReportService>();
            container.Register<ISaleReportService, SaleReportService>();
        }
    }
}
