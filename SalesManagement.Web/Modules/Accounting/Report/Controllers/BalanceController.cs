using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Report.Controllers
{
    [DefaultAuthorize(Roles = "REPORT_ACCOUNT_BALANCE_ROLE")]
    public class BalanceController : AdminController
    {
        [AdminLink(Title = "Report of account balance", Category = "Report", Icon = "fas icon-piggy-bank")]
        public ActionResult Index()
        {
            return View();
        }
    }
}
