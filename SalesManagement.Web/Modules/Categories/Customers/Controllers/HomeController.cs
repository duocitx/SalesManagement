using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Customers.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Roles = "CUSTOMER_MANAGER_ROLE")]
        [AdminLink(Icon = "fas icon-user-tie", Title = "Customers")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }
    }
}
