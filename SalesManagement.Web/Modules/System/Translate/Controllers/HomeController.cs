using DSoft.Globalization;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Translate.Controllers
{
    public class HomeController : AdminController
    {
        [DefaultAuthorize(Users = "system")]
        [AdminLink(Icon = "fas icon-language", Title = "Translate")]
        [Compress]
        public ActionResult Index()
        {
            return View(CultureHelper.Languages.ConvertKeysToUpper());
        }
    }
}
