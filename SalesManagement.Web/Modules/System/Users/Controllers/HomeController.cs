using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Users.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Roles = "USER_ROLE", Users = "system")]
        [AdminLink(Title = "Users", Icon = "fas icon-users")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }
    }
}
