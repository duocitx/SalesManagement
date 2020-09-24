using DSoft.Web.Mvc;
using System.Web.Mvc;

namespace GeneralLedger.Controllers
{
    public class HomeController : AdminController
    {
        [Compress]
        public ActionResult Index()
        {
            return View();
        }
    }
}
