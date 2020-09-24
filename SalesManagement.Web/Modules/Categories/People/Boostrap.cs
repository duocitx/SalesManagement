using DSoft;
using DSoft.Dependency;
using People.Services;

namespace People
{
    public class Boostrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IPersonService, PersonService>();
        }
    }
}
