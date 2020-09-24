using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Accounting.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Roles = "CATEGORY_ACCOUNT_MANAGER_ROLE")]
        [AdminLink(Icon = "fas icon-piggy-bank", Title = "Accounting's account")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }
    }
}
