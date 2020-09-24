using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Employees.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Roles = "EMPLOYEE_MANAGER_ROLE")]
        [AdminLink(Icon = "fas icon-users", Title = "Employees")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }
    }
}
