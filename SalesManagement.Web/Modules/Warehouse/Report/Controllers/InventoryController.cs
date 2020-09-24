using AutoMapper;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Report.Models;
using Report.Services;
using System.Linq;
using System.Web.Mvc;

namespace Report.Controllers
{
    [DefaultAuthorize(Roles = "INVENTORY_REPORT_ROLE")]
    public class InventoryController : AdminController
    {
        [Inject]
        protected IInventoryReportService stockService;

        [AdminLink(Icon = "fas icon-chart-bar", Title = "Inventory", Category = "Report", Weight = 1)]
        [Compress]
        public ActionResult Index()
        {
            return View(new InventoryViewModel());
        }

        public ActionResult Detail(InventoryViewModel model)
        {
            if (model.Warehouse == null || model.Warehouse.Code == null)
            {
                model.Warehouse = null;
                return this.Xlsx(model);
            }
            var items = stockService.GetInventory(model.Warehouse.Code, model.FromTime, model.ToTime);
            model.Items = items.Select(x => Mapper.Map<InventoryModel>(x)).ToList();
            model.Summary.ExportAmount = model.Items.SelectMany(x => x.Items).Select(x => x.ExportAmount).DefaultIfEmpty(0).Sum();
            model.Summary.ExportQuantity = model.Items.SelectMany(x => x.Items).Select(x => x.ExportQuantity).DefaultIfEmpty(0).Sum();
            model.Summary.ImportAmount = model.Items.SelectMany(x => x.Items).Select(x => x.ImportAmount).DefaultIfEmpty(0).Sum();
            model.Summary.ImportQuantity = model.Items.SelectMany(x => x.Items).Select(x => x.ImportQuantity).DefaultIfEmpty(0).Sum();
            model.Summary.InventoryQuantity = model.Items.SelectMany(x => x.Items).Select(x => x.InventoryQuantity).DefaultIfEmpty(0).Sum();
            model.Summary.InventoryAmount = model.Items.SelectMany(x => x.Items).Select(x => x.InventoryAmount).DefaultIfEmpty(0).Sum();
            if (model.Export)
            {
                return this.Xlsx(model, model.Warehouse.Title + ".xlsx");
            }
            return this.Xlsx(model);
        }
    }
}
