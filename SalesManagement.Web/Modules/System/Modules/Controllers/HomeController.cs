using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Modules.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Users = "system")]
        [AdminLink(Icon = "fas icon-code", Title = "Modules")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }
    }
}
