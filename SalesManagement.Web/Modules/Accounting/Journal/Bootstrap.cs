using DSoft;
using DSoft.Dependency;
using Journal.Services;

namespace Journal
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IJournalBookService, JournalBookService>();
        }
    }
}
