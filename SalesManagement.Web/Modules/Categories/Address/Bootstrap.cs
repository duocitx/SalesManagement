using Address.Services;
using DSoft;
using DSoft.Dependency;

namespace Address
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<ILocationService, LocationService>();
        }
    }
}
