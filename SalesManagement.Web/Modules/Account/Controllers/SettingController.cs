using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Account.Controllers
{
    [DefaultAuthorize]
    public class SettingController : AdminController
    {
        [Compress]
        public ActionResult Index()
        {
            ActionTitle = "Setting";
            return View("Setting");
        }
    }
}
