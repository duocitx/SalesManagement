using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System;
using System.Web;
using System.Web.Mvc;

namespace SalesManagement.Web.Controllers
{
    [Compress]
    [DefaultAuthorize]
    public class HomeController : AdminController
    {
        public HomeController()
        {
        }

        // GET: Home
        public ActionResult Index()
        {
            return Redirect("/account/profile");
        }

        public ActionResult ChangeLanguage(string lang, string url)
        {
            HttpCookie cookie = new HttpCookie("_culture", lang)
            {
                Expires = DateTime.MaxValue
            };
            Response.Cookies.Add(cookie);
            return Redirect(url);
        }
    }
}