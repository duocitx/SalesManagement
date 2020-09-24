using Dashboard.Models;
using Dashboard.Services;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Settings.Models;
using System;
using System.Web.Mvc;

namespace Dashboard.Controllers
{
    [Compress]
    [DefaultAuthorize]
    [DefaultAuthorize(Roles = "DASHBOARD_ROLE")]
    public class HomeController : AdminController
    {
        [Inject]
        protected IChartService chartService;

        [AdminLink(Icon = "fas icon-home", Title = "Dashboard", Weight = 0)]
        public ActionResult Index()
        {
            var model = GetDashboard();
            return View(model);
        }

        [HttpPost]
        public ActionResult Index(DateTime? date, int chartType, int warning)
        {
            var model = GetDashboard(date, chartType, warning);
            return Json(model);
        }

        private DashboardViewModel GetDashboard(DateTime? date = null, int chartType = 0, int warning = 1000)
        {
            DateTime day = date ?? DateTime.Now;
            if (chartType < 0 || chartType > 2)
            {
                chartType = 0;
            }
            DashboardViewModel model = new DashboardViewModel
            {
                Company = CompanyConfiguration.Default.GetCompany(),
                Date = day,
                ChartType = chartType
            };
            model.Summary = chartService.GetSalesByYear(DateTime.Now.Year, DateTime.Now.Month);
            switch (chartType)
            {
                case 0:
                    model.Charts = chartService.GetWeightByMonth(day.Year, warning);
                    break;
                case 1:
                    model.Charts = chartService.GetWeightByDay(day.Year, day.Month, warning);
                    break;
                case 2:
                    model.Charts = chartService.GetWeightByYear(warning);
                    break;
                default:
                    model.Charts = null;
                    break;
            }
            model.Warehouses = chartService.GetWarehouseSummaries();
            return model;
        }
    }
}
