using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Account.Controllers
{
    [Compress]
    [DefaultAuthorize]
    public class LockController : AdminController
    {
        public ActionResult Index()
        {
            ActionTitle = "Lock";
            return View("Lock");
        }
    }
}
