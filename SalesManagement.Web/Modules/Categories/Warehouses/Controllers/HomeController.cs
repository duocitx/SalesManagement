using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Warehouses.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Roles = "CATEGORY_WAREHOUSE_MANAGER_ROLE")]
        [AdminLink(Icon = "fas icon-warehouse", Title = "Warehouses")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }
    }
}
