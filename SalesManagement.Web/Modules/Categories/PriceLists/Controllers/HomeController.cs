using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace PriceLists.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Roles = "PRICE_LISTS_MANAGER_ROLE")]
        [AdminLink(Icon = "fas icon-coins", Title = "Price lists")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }
    }
}
