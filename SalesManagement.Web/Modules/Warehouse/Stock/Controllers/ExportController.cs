using AutoMapper;
using DSoft;
using DSoft.Barcode;
using DSoft.Linq.Expressions;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Journal.Entities;
using Journal.Services;
using People.Services;
using PriceLists.Services;
using Settings.Models;
using Stock.Models;
using Stock.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using Vouchers;
using Vouchers.Entities;
using Vouchers.Services;

namespace Stock.Controllers
{
    [DefaultAuthorize(Roles = "STOCKKEEPER_ROLE")]
    public class ExportController : AdminController
    {
        [Inject(Name = "Export")]
        protected IStockService voucherService;
        [Inject]
        protected IPaymentService paymentService;
        [Inject]
        protected IPersonService personService;
        [Inject]
        protected IPriceListsService priceListsService;
        [Inject]
        protected IJournalBookService journalBookService;
        [Inject]
        protected IBarcode barcode;

        [AdminLink(Icon = "fas icon-angle-double-left", Title = "Export voucher", Weight = 1)]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult List(
            string query,
          string warehouse,
          string customer,
          string saleStaff,
          int? status,
          DateTime? fromDate,
          DateTime? toDate,
          int pageIndex,
          int pageSize)
        {
            FilterExpression<Voucher> filter = FilterBuilder.New<Voucher>(x => x.Type == VoucherType.Export);
            if (string.IsNullOrEmpty(query) == false)
            {
                filter.And(x => x.Code.Contains(query));
            }
            if (string.IsNullOrEmpty(warehouse) == false)
            {
                filter.And(x => x.WarehouseCode == warehouse);
            }
            if (string.IsNullOrEmpty(customer) == false)
            {
                filter.And(x => x.PersonCode == customer);
            }
            if (string.IsNullOrEmpty(saleStaff) == false)
            {
                filter.And(x => x.StaffCode == saleStaff);
            }
            if (status.HasValue)
            {
                switch (status.Value)
                {
                    case 0:
                        filter.And(x => x.Approved == false);
                        break;
                    case 1:
                        filter.And(x => x.Approved == true);
                        break;
                    default:
                        break;
                }
            }
            if (fromDate.HasValue)
            {
                DateTime from = fromDate.Value.Date;
                filter.And(x => x.CreatedTime >= from);
            }
            if (toDate.HasValue)
            {
                DateTime to = toDate.Value.Date.AddSeconds(86399);
                filter.And(x => x.CreatedTime <= to);
            }
            var items = voucherService.Search(filter, q => q.OrderByDescending(x => x.CreatedTime));
            var model = items.Pagination(pageIndex, pageSize);
            var vouchers = model.ConvertTo(x => Mapper.Map<VoucherExportModel>(x));
            foreach (var voucher in vouchers)
            {
                voucher.Payed = paymentService.IsPayed(voucher.Code);
            }
            return Json(vouchers);
        }

        [Compress]
        public ActionResult DetailbyCode(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return HttpNotFound();
            }
            ActionTitle = "Detail";
            var entity = voucherService.Search(x => x.Code == id && x.Type == VoucherType.Export).FirstOrDefault();
            if (entity == null)
            {
                return HttpNotFound();
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherExportModel>(entity);
            model.Payed = paymentService.IsPayed(entity.Code);
            model.Details = items.Select(x => Mapper.Map<VoucherExportItemModel>(x)).ToList();
            return View("Detail", model);
        }

        [Compress]
        public async Task<ActionResult> Detail(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Detail";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Export)
            {
                return HttpNotFound();
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherExportModel>(entity);
            model.Payed = paymentService.IsPayed(entity.Code);
            model.Details = items.Select(x => Mapper.Map<VoucherExportItemModel>(x)).ToList();

            return View(model);
        }

        [Compress]
        public async Task<ActionResult> Print(int id, bool? export, CancellationToken cancellationToken)
        {
            ActionTitle = "Detail";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Export)
            {
                return HttpNotFound();
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherExportModel>(entity);
            model.Payed = paymentService.IsPayed(entity.Code);
            model.Details = items.Select(x => Mapper.Map<VoucherExportItemModel>(x)).ToList();

            model.Company = CompanyConfiguration.Default.GetCompany();
            model.Barcode = barcode.Encode(model.Code, ZXing.BarcodeFormat.CODE_128, true, 10);

            var filter = FilterBuilder.New<JournalBook>();
            filter.And(x => x.AccountCode == "131");
            filter.And(x => x.PersonCode == entity.PersonCode);
            filter.And(x => x.VoucherTime < entity.CreatedTime);
            var journalBookItems = journalBookService.Search(filter);
            var total = journalBookItems.Select(x => x.Debt).DefaultIfEmpty(0).Sum();
            var payed = journalBookItems.Select(x => x.Credit).DefaultIfEmpty(0).Sum();
            model.PreviousDebt = total - payed;

            model.TotalAmountWithDebt = model.TotalAmount + model.PreviousDebt;

            if (export.HasValue && export == true)
            {
                return this.Xlsx(model, $"{model.Code}.xlsx");
            }
            return this.PrintXlsx(model);
        }

        [Compress]
        public ActionResult Add()
        {
            ActionTitle = "Add";
            return View("Form", new VoucherExportModel
            {
                CreatedTime = DateTime.Now,
                Details = new List<VoucherExportItemModel>()
            });
        }

        [Compress]
        public async Task<ActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Edit";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Export)
            {
                return HttpNotFound();
            }

            if (entity.Approved || paymentService.IsPayed(entity.Code))
            {
                return RedirectToAction("Index");
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherExportModel>(entity);
            model.Details = items.Select(x => Mapper.Map<VoucherExportItemModel>(x)).ToList();
            foreach (var detail in model.Details)
            {
                detail.Product.Inventory = detail.Quantity;
            }
            return View("Form", model);
        }

        public async Task<JsonResult> Delete(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Export)
            {
                return Json(true);
            }

            if (entity.Approved || paymentService.IsPayed(entity.Code))
            {
                return Json(false);
            }
            var success = await voucherService.Remove(id, cancellationToken);
            return Json(new
            {
                Success = success,
                Errors = voucherService.Error
            });
        }

        public async Task<ActionResult> Save(VoucherExportModel model, CancellationToken cancellationToken)
        {
            Voucher entity = Mapper.Map<Voucher>(model);
            entity.Type = VoucherType.Export;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;

            var items = model.Details.Where(x => x.Quantity > 0).Select(x => Mapper.Map<VoucherItem>(x));
            bool success;
            if (entity.Id > 0)
            {
                if (entity.Approved || paymentService.IsPayed(entity.Code))
                {
                    return Json(new
                    {
                        Success = true
                    });
                }
                success = await voucherService.Update(entity, items, cancellationToken);
            }
            else
            {
                entity.CreatedAt = DateTime.Now;
                entity.CreatedBy = User.Identity.Id;
                string prefix = string.Format("PXK{0:yyMM}", DateTime.Now);
                entity.Code = voucherService.GenerateCode(prefix);
                success = await voucherService.Add(entity, items, cancellationToken);
            }
            return Json(new
            {
                Success = success,
                Errors = voucherService.Error
            });
        }

        [DefaultAuthorize(Roles = "WAREHOUSE_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Approve(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Export)
            {
                return Json(true);
            }
            entity.Approved = true;
            await voucherService.Update(cancellationToken, entity, nameof(entity.Approved));
            return Json(true);
        }

        [DefaultAuthorize(Roles = "WAREHOUSE_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Unapprove(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Export)
            {
                return Json(true);
            }
            entity.Approved = false;
            await voucherService.Update(cancellationToken, entity, nameof(entity.Approved));
            return Json(true);
        }

        public JsonResult GetProducts(string warehouse, string voucher, string customer, DateTime? toDate, string query, int pageIndex, int pageSize)
        {
            if (string.IsNullOrWhiteSpace(warehouse))
            {
                return Json(new
                {
                    Error = "Please choose warehouse first."
                });
            }
            if (string.IsNullOrWhiteSpace(customer))
            {
                return Json(new
                {
                    Error = "Please choose customer first."
                });
            }
            var products = voucherService.GetProductsInWarehouse(customer, warehouse, voucher, toDate ?? DateTime.Now, query, pageIndex, pageSize);
            return Json(products);
        }
    }
}
