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
using Vouchers.Services;

namespace Stock.Controllers
{
    [DefaultAuthorize(Roles = "STOCKKEEPER_ROLE")]
    public class ImportController : AdminController
    {
        [Inject(Name = "Import")]
        protected IStockService voucherService;
        [Inject]
        protected IPaymentService paymentService;

        [AdminLink(Icon = "fas icon-angle-double-right", Title = "Import voucher", Weight = 0)]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult List(string query, int pageIndex, int pageSize)
        {
            var items = voucherService.Search(x => x.Type == VoucherType.Import && x.Code.Contains(query), q => q.OrderByDescending(x => x.CreatedTime));
            var model = items.Pagination(pageIndex, pageSize);
            var vouchers = model.ConvertTo(x => Mapper.Map<VoucherImportModel>(x));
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
            var entity = voucherService.Search(x => x.Code == id && x.Type == VoucherType.Import).FirstOrDefault();
            if (entity == null)
            {
                return HttpNotFound();
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherImportModel>(entity);
            model.Payed = paymentService.IsPayed(model.Code);
            model.Details = items.Select(x => Mapper.Map<VoucherImportItemModel>(x)).ToList();
            return View("Detail", model);
        }

        [Compress]
        public async Task<ActionResult> Detail(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Detail";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Import)
            {
                return HttpNotFound();
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherImportModel>(entity);
            model.Payed = paymentService.IsPayed(model.Code);
            model.Details = items.Select(x => Mapper.Map<VoucherImportItemModel>(x)).ToList();
            return View(model);
        }

        [Compress]
        public ActionResult Add()
        {
            ActionTitle = "Add";
            return View("Form", new VoucherImportModel
            {
                CreatedTime = DateTime.Now,
                Details = new List<VoucherImportItemModel>()
            });
        }

        [Compress]
        public async Task<ActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Edit";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Import)
            {
                return HttpNotFound();
            }

            if (entity.Approved || paymentService.IsPayed(entity.Code))
            {
                return RedirectToAction("Index");
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherImportModel>(entity);
            model.Details = items.Select(x => Mapper.Map<VoucherImportItemModel>(x)).ToList();
            return View("Form", model);
        }

        [HttpPost]
        public async Task<JsonResult> Delete(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Import)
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

        [DefaultAuthorize(Roles = "WAREHOUSE_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Approve(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.Import)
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
            if (entity == null || entity.Type != VoucherType.Import)
            {
                return Json(true);
            }
            entity.Approved = false;
            await voucherService.Update(cancellationToken, entity, nameof(entity.Approved));
            return Json(true);
        }

        [HttpPost]
        public async Task<ActionResult> Save(VoucherImportModel model, CancellationToken cancellationToken)
        {
            Voucher entity = Mapper.Map<Voucher>(model);
            entity.Type = VoucherType.Import;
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
                string prefix = string.Format("PNK{0:yyMM}", DateTime.Now);
                entity.Code = voucherService.GenerateCode(prefix);
                success = await voucherService.Add(entity, items, cancellationToken);
            }
            return Json(new
            {
                Success = success,
                Errors = voucherService.Error
            });
        }
    }
}
