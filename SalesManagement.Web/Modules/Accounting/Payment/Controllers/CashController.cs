using Accounting.Services;
using AutoMapper;
using DSoft;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Payment.Models;
using Payment.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using Vouchers;
using Vouchers.Entities;

namespace Payment.Controllers
{
    [DefaultAuthorize(Roles = "ACCOUNTING_ROLE")]
    public class CashController : AdminController
    {
        [Inject]
        protected IPaymentService voucherService;
        [Inject]
        protected Vouchers.Services.IPaymentService paymentService;
        [Inject]
        protected IAccountService accountService;

        [AdminLink(Title = "Cash Payment Voucher", Weight = 3, Icon = "far icon-money-bill-alt")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult List(string query, int pageIndex, int pageSize)
        {
            var items = voucherService.Search(x => x.Type == VoucherType.CashPayment && x.Code.Contains(query), q => q.OrderByDescending(x => x.CreatedTime));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x =>
            {
                var item = Mapper.Map<VoucherModel>(x);
                item.PaymentTypeTitle = PaymentTypeOptions.PaymentOptions[(PaymentType)item.PaymentType];
                return item;
            }));
        }

        [Compress]
        public ActionResult DetailbyCode(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return HttpNotFound();
            }
            ActionTitle = "Detail";
            var entity = voucherService.Search(x => x.Code == id && x.Type == VoucherType.CashPayment).FirstOrDefault();
            if (entity == null)
            {
                return HttpNotFound();
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherModel>(entity);
            model.PaymentTypeTitle = PaymentTypeOptions.PaymentOptions[(PaymentType)model.PaymentType];
            model.Details = items.Select(x => Mapper.Map<VoucherItemModel>(x)).ToList();
            return View("Detail", model);
        }

        [Compress]
        public async Task<ActionResult> Detail(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Detail";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.CashPayment)
            {
                return HttpNotFound();
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherModel>(entity);
            model.PaymentTypeTitle = PaymentTypeOptions.PaymentOptions[(PaymentType)model.PaymentType];
            model.Details = items.Select(x => Mapper.Map<VoucherItemModel>(x)).ToList();
            return View(model);
        }

        [Compress]
        public ActionResult Add()
        {
            ActionTitle = "Add";

            var model = new VoucherModel
            {
                PaymentType = (int)PaymentType.PaymentOther,
                CreatedTime = DateTime.Now,
                Details = new List<VoucherItemModel>()
            };

            ViewBag.PaymentTypes = PaymentTypeOptions.PaymentOptions;
            ViewBag.CashAccounts = accountService.GetCashAccounts();
            return View("Form", model);
        }

        [Compress]
        public async Task<ActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Edit";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.CashPayment)
            {
                return HttpNotFound();
            }

            if (entity.Approved)
            {
                return RedirectToAction("Index");
            }

            var items = voucherService.GetItems(entity.Code);

            var model = Mapper.Map<VoucherModel>(entity);
            model.Details = items.Select(x => Mapper.Map<VoucherItemModel>(x)).ToList();

            if (entity.PaymentType == PaymentType.PaymentBuy)
            {
                foreach (var item in model.Details)
                {
                    item.Payment = new Vouchers.Entities.Payment
                    {
                        PersonCode = entity.PersonCode,
                        VoucherCode = item.Invoice,
                        Type = entity.PaymentType
                    };
                    var payment = paymentService.Search(p => p.VoucherCode == item.Invoice && p.Type == entity.PaymentType && p.PersonCode == entity.PersonCode).FirstOrDefault();
                    if (payment != null)
                    {
                        item.Payment.VoucherTime = payment.VoucherTime;
                        item.Payment.Total = payment.Total;
                        item.Payment.Payed = payment.Payed - item.Amount;
                    }
                }
            }
            else if (entity.PaymentType == PaymentType.PaymentCost)
            {
                foreach (var item in model.Details)
                {
                    item.Payment = new Vouchers.Entities.Payment
                    {
                        PersonCode = entity.PersonCode,
                        VoucherCode = item.Invoice,
                        Type = entity.PaymentType
                    };
                    var payment = paymentService.Search(p => p.VoucherCode == item.Invoice && p.Type == entity.PaymentType).FirstOrDefault();
                    if (payment != null)
                    {
                        item.Payment.VoucherTime = payment.VoucherTime;
                        item.Payment.Total = payment.Total;
                        item.Payment.Payed = payment.Payed - item.Amount;
                    }
                }
            }
            ViewBag.PaymentTypes = PaymentTypeOptions.PaymentOptions;
            ViewBag.CashAccounts = accountService.GetCashAccounts();
            return View("Form", model);
        }

        public async Task<JsonResult> Delete(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Approved || entity.Type != VoucherType.CashPayment)
            {
                return Json(true);
            }
            await voucherService.Remove(id, cancellationToken);
            return Json(true);
        }

        public async Task<ActionResult> Save(VoucherModel model, CancellationToken cancellationToken)
        {
            Voucher entity = Mapper.Map<Voucher>(model);
            entity.Type = VoucherType.CashPayment;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;

            IEnumerable<VoucherItem> items = model.Details != null ? model.Details.Select(x => Mapper.Map<VoucherItem>(x)) : new VoucherItem[0];
            if (entity.Id > 0)
            {
                await voucherService.Update(entity, items, cancellationToken);
            }
            else
            {
                entity.CreatedAt = DateTime.Now;
                entity.CreatedBy = User.Identity.Id;
                string prefix = string.Format("PC{0:yyMM}", DateTime.Now);
                entity.Code = voucherService.GenerateCode(prefix);
                try
                {
                    await voucherService.Add(entity, items, cancellationToken);
                }
                catch (DbEntityValidationException e)
                {
                    foreach (var eve in e.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                            eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                                ve.PropertyName, ve.ErrorMessage);
                        }
                    }
                    throw;
                }
            }
            return Json(new
            {
                Success = true
            });
        }

        [DefaultAuthorize(Roles = "ACCOUNTING_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Approve(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.CashPayment)
            {
                return Json(true);
            }
            entity.Approved = true;
            await voucherService.Update(cancellationToken, entity, nameof(entity.Approved));
            return Json(true);
        }

        [DefaultAuthorize(Roles = "ACCOUNTING_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Unapprove(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.CashPayment)
            {
                return Json(true);
            }
            entity.Approved = false;
            await voucherService.Update(cancellationToken, entity, nameof(entity.Approved));
            return Json(true);
        }
    }
}
