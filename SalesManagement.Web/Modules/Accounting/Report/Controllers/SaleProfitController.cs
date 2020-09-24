using DSoft;
using DSoft.Linq.Expressions;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Report.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using Vouchers;
using Vouchers.Entities;
using Vouchers.Services;

namespace Report.Controllers
{
    [DefaultAuthorize(Roles = "REPORT_SALE_PROFIT_ROLE")]
    public class SaleProfitController : AdminController
    {
        [Inject]
        protected IVoucherService VoucherService { get; set; }

        [AdminLink(Title = "Sale profit report", Category = "Report", Icon = "fab icon-amazon-pay", Weight = 996)]
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Report(SaleProfitReportModel model)
        {
            var filter = FilterBuilder.New<Voucher>(x => x.Approved);

            filter.And(x => x.Type == VoucherType.Export || x.Type == VoucherType.Return);
            filter.And(x => x.WarehouseCode == model.Warehouse.Code);

            DateTime fromMonth, toMonth;
            fromMonth = new DateTime(model.Month.Year, model.Month.Month, 1);
            toMonth = fromMonth.AddMonths(1).AddDays(-1).AddSeconds(86399);
            filter.And(x => x.CreatedTime >= fromMonth && x.CreatedTime <= toMonth);

            var vouchers = VoucherService.Search(filter, q => q.OrderBy(x => x.CreatedTime));
            foreach (var voucher in vouchers)
            {
                var items = VoucherService.GetItems(voucher.Code);
                var item = new SaleProfitModel
                {
                    Time = voucher.CreatedTime,
                    Note = voucher.Note,
                    Weight = voucher.TotalWeight,
                    VoucherCode = voucher.Code
                };
                if (voucher.Type == VoucherType.Export)
                {
                    item.SellAmount = voucher.TotalAmount;
                    item.BuyAmount = items.Select(x => x.ImportUnitPrice * x.Quantity).DefaultIfEmpty(0).Sum();
                }
                else
                {
                    item.SellAmount = 0;
                    item.BuyAmount = voucher.TotalAmount;
                }
                model.Items.Add(item);
            }

            if (model.Export)
            {
                return this.Xlsx(model, model.Warehouse.Title + ".xlsx");
            }
            return this.Xlsx(model);
        }
    }
}
