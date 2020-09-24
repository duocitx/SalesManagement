using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Report.Models.Sale;
using Report.Services;
using System.Linq;
using System.Web.Mvc;

namespace Stock.Controllers
{
    [DefaultAuthorize(Roles = "SALE_REPORT_ROLE")]
    public class SaleController : AdminController
    {
        [Inject]
        protected ISaleReportService stockService;

        [AdminLink(Category = "Report", Icon = "fas icon-cart-plus", Title = "Sale summary report", Weight = 999)]
        [Compress]
        public ActionResult Summary()
        {
            return View();
        }

        [AdminLink(Category = "Report", Icon = "fas icon-shopping-cart", Title = "Sale detail report", Weight = 998)]
        [Compress]
        public ActionResult Detail()
        {
            return View();
        }

        public ActionResult ReportDetail(SaleReportViewModel model)
        {
            var items = stockService.GetSaleReport(model.Staffs?.Select(s => s.Code), model.FromTime, model.ToTime);
            model.Items = items;
            model.Weight = model.Items.Sum(x => x.Weight);
            model.Amount = model.Items.Sum(x => x.Amount);
            if (model.Export)
            {
                return this.Xlsx(model, L["Sale detail report"].ToHtmlString() + ".xlsx");
            }
            return this.Xlsx(model);
        }

        public ActionResult ReportSummary(SaleReportViewModel model)
        {
            var items = stockService.GetSaleReport(model.Staffs?.Select(s => s.Code), model.FromTime, model.ToTime);
            model.Items = items;
            model.Weight = model.Items.Sum(x => x.Weight);
            model.Amount = model.Items.Sum(x => x.Amount);
            if (model.Export)
            {
                return this.Xlsx(model, L["Sale summary report"].ToHtmlString() + ".xlsx");
            }
            return this.Xlsx(model);
        }
    }
}
