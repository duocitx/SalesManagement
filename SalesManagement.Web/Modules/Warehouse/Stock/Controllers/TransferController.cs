using AutoMapper;
using DSoft;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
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

namespace Stock.Controllers
{
    [DefaultAuthorize(Roles = "STOCKKEEPER_ROLE")]
    public class TransferController : AdminController
    {
        [Inject(Name = "Transfer")]
        protected IStockService voucherService;

        [AdminLink(Icon = "fas icon-exchange-alt", Title = "Transfer voucher", Weight = 1)]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult List(string query, int pageIndex, int pageSize)
        {
            var items = voucherService.Search(x => x.Type == VoucherType.Transfer && x.Code.Contains(query), q => q.OrderByDescending(x => x.CreatedTime));
            var model = items.Pagination(pageIndex, pageSize);
            var vouchers = model.ConvertTo(x => Mapper.Map<VoucherTransferModel>(x));
            return Json(vouchers);
        }

        [Compress]
        public async Task<ActionResult> Detail(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Detail";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Transfer)
            {
                return HttpNotFound();
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherTransferModel>(entity);
            model.Details = items.Select(x => Mapper.Map<VoucherTransferItemModel>(x)).ToList();
            return View(model);
        }

        [Compress]
        public ActionResult Add()
        {
            ActionTitle = "Add";
            return View("Form", new VoucherTransferModel
            {
                CreatedTime = DateTime.Now,
                Details = new List<VoucherTransferItemModel>()
            });
        }

        [Compress]
        public async Task<ActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Edit";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Transfer)
            {
                return HttpNotFound();
            }

            if (entity.Approved)
            {
                return RedirectToAction("Index");
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherTransferModel>(entity);
            model.Details = items.Select(x => Mapper.Map<VoucherTransferItemModel>(x)).ToList();
            foreach (var detail in model.Details)
            {
                detail.Product.Inventory = detail.Quantity;
            }
            return View("Form", model);
        }

        [HttpPost]
        public async Task<JsonResult> Delete(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Transfer)
            {
                return Json(true);
            }

            if (entity.Approved)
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

        [DefaultAuthorize(Roles = "WAREHOUSE_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Approve(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Transfer)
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
            if (entity == null || entity.Type != VoucherType.Transfer)
            {
                return Json(true);
            }
            entity.Approved = false;
            await voucherService.Update(cancellationToken, entity, nameof(entity.Approved));
            return Json(true);
        }

        [HttpPost]
        public async Task<ActionResult> Save(VoucherTransferModel model, CancellationToken cancellationToken)
        {
            Voucher entity = Mapper.Map<Voucher>(model);
            entity.Type = VoucherType.Transfer;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;

            bool success;
            var items = model.Details.Where(x => x.Quantity > 0).Select(x => Mapper.Map<VoucherItem>(x));
            if (entity.Id > 0)
            {
                if (entity.Approved)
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
                string prefix = string.Format("PDCKHO{0:yyMM}", DateTime.Now);
                entity.Code = voucherService.GenerateCode(prefix);
                success = await voucherService.Add(entity, items, cancellationToken);
            }
            return Json(new
            {
                Success = success,
                Errors = voucherService.Error
            });
        }

        public JsonResult GetProducts(string warehouse, string voucher, DateTime? toDate, string query, int pageIndex, int pageSize)
        {
            if (string.IsNullOrWhiteSpace(warehouse))
            {
                return Json(new
                {
                    Error = "Please choose warehouse first."
                });
            }
            var products = voucherService.GetProductsInWarehouse(warehouse, voucher, toDate ?? DateTime.Now);
            var items = products.Where(x => x.Code.Contains(query) || x.Title.Contains(query));
            return Json(items.Pagination(pageIndex, pageSize));
        }
    }
}
