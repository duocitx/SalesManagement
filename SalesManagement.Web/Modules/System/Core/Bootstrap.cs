using Core.Services;
using DSoft;
using DSoft.Dependency;
using DSoft.Web.Mvc;
using DSoft.Web.Security;

namespace Core
{
    public class Bootstrap : IBootstrap, IConfigurationAction
    {
        public void Configure(IEngine engine)
        {
            var signInManager = engine.Container.Resolve<ISignInManager>();
            signInManager.OnUpdateUserInformation += (int id, string token) =>
            {
                var userService = engine.Container.Resolve<IUserService>();
                return AsyncHelper.RunSync(() => userService.GetUserData(id, token));
            };
        }

        public void Initialize(IContainer container)
        {
            container.Register<IUserService, UserService>();
            container.Register<IGroupService, GroupService>();
            container.Register<IProfileService, ProfileService>();
        }
    }
}
