using Accounting.Services;
using DSoft;
using DSoft.Dependency;

namespace Accounting
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IAccountService, AccountService>();
        }
    }
}
