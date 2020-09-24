using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;
using Vouchers.Services;

namespace Vouchers.Controllers
{
    [DefaultAuthorize]
    public class PaymentController : BaseController
    {
        [Inject]
        protected IPaymentService paymentService;

        public JsonResult Index(string person, PaymentType type)
        {
            var items = paymentService.GetPayments(person, type);
            return Json(items, JsonRequestBehavior.AllowGet);
        }
    }
}
