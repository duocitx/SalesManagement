using DSoft;
using DSoft.Dependency;
using Translate.Services;

namespace Translate
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IResourceService, ResourceService>();
        }
    }
}
