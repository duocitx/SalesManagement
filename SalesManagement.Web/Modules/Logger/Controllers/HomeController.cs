using DSoft.Web.Mvc;
using System.Web.Mvc;

namespace Logger.Controllers
{
    public class HomeController : AdminController
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}
