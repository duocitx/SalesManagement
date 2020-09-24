using Dashboard.Services;
using DSoft;
using DSoft.Dependency;

namespace Dashboard
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IChartService, ChartService>();
        }
    }
}
