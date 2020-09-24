using DSoft;
using DSoft.Dependency;
using PriceLists.Services;

namespace PriceLists
{
    public class Boostrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IPriceListsService, PriceListsService>();
        }
    }
}
