using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Report.Controllers
{
    [DefaultAuthorize(Roles = "REPORT_ACCOUNT_TRANSFER_HISTORY_ROLE")]
    public class AccountTransferHistoryController : AdminController
    {
        [AdminLink(Title = "History of account transfer", Category = "Report", Icon = "fab icon-amazon-pay")]
        public ActionResult Index()
        {
            return View();
        }
    }
}
