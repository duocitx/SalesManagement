using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Groups.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Roles = "GROUP_ROLE", Users = "system")]
        [AdminLink(Title = "Groups", Icon = "fas icon-object-group")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }
    }
}
