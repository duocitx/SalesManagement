using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Vendors.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Roles = "VENDOR_MANAGER_ROLE")]
        [AdminLink(Icon = "fas icon-city", Title = "Vendors")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }
    }
}
