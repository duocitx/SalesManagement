using Accounting.Services;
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
    [DefaultAuthorize(Roles = "REPORT_COST_OF_ACTIVITY_ROLE")]
    public class CostController : AdminController
    {
        [Inject]
        protected IVoucherService VoucherService { get; set; }
        [Inject]
        protected IAccountService AccountService { get; set; }

        [AdminLink(Title = "Cost of activity report", Category = "Report", Icon = "fab icon-amazon-pay")]
        [Compress]
        public ActionResult Index()
        {
            var paymentOptions = PaymentTypeOptions.PaymentOptions
                .Where(x => x.Value == PaymentType.PaymentOther || x.Value == PaymentType.PaymentSalary)
                .Select(x => new PaymentTypeOption { Value = x.Value, Text = L[x.Text].ToHtmlString() });
            return View(paymentOptions);
        }

        public ActionResult Report(CostReportModel model)
        {
            var filter = FilterBuilder.New<Voucher>(x => x.Approved);

            filter.And(x => x.Type == VoucherType.BankPayment || x.Type == VoucherType.CashPayment);
            filter.And(x => x.PaymentType == PaymentType.PaymentOther || x.PaymentType == PaymentType.PaymentSalary);

            if (model.PaymentType != null)
            {
                filter.And(x => x.PaymentType == model.PaymentType.Value);
            }

            var accountCodes = AccountService.Search(x => x.WarehouseCode == model.Warehouse.Code).Select(x => x.Code).ToList();
            filter.And(x => accountCodes.Contains(x.CreditAccountCode));
            DateTime fromMonth, toMonth;
            fromMonth = new DateTime(model.Month.Year, model.Month.Month, 1);
            toMonth = fromMonth.AddMonths(1).AddDays(-1).AddSeconds(86399);
            filter.And(x => x.CreatedTime >= fromMonth && x.CreatedTime <= toMonth);

            var vouchers = VoucherService.Search(filter, q => q.OrderBy(x => x.CreatedTime));
            foreach (var voucher in vouchers)
            {
                var item = new CostModel
                {
                    Time = voucher.CreatedTime,
                    Note = voucher.Note,
                    Amount = voucher.TotalAmount,
                    VoucherCode = voucher.Code,
                    Type = PaymentTypeOptions.PaymentOptions[voucher.PaymentType]
                };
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
