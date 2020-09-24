using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Address.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Roles = "ADDRESS_MANAGER_ROLE")]
        [AdminLink(Icon = "fas icon-map-marked-alt", Title = "Address")]
        [Compress]
        public ActionResult Index()
        {
            return Redirect("/categories/address/province");
        }
    }
}
