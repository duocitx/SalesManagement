using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Account.Controllers
{
    [DefaultAuthorize]
    public class SignOutController : AdminController
    {
        [Inject]
        private ISignInManager SignInManager { get; set; }

        public ActionResult Index(string r)
        {
            SignInManager.SignOut();
            return Redirect("/");
        }
    }
}
