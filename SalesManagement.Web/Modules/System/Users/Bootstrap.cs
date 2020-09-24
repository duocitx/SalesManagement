using DSoft;
using DSoft.Dependency;
using Users.Services;

namespace Users
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IUserService, UserService>("UserService");
        }
    }
}
