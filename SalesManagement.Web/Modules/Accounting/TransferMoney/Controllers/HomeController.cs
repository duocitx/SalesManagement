using Accounting.Services;
using AutoMapper;
using DSoft;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System;
using System.Data.Entity.Validation;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using TransferMoney.Models;
using TransferMoney.Services;
using Vouchers;
using Vouchers.Entities;

namespace TransferMoney.Controllers
{
    [DefaultAuthorize(Roles = "ACCOUNTING_ROLE")]
    public class HomeController : AdminController
    {
        [Inject]
        protected ITransferMoneyService voucherService;
        [Inject]
        protected IAccountService accountService;

        [AdminLink(Title = "Transfer Money Voucher", Weight = 5, Icon = "fas icon-exchange-alt")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult List(string query, int pageIndex, int pageSize)
        {
            var items = voucherService.Search(x => x.Type == VoucherType.TransferMoney && x.Code.Contains(query), q => q.OrderByDescending(x => x.CreatedTime));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<VoucherModel>(x)));
        }

        [Compress]
        public ActionResult DetailbyCode(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return HttpNotFound();
            }
            ActionTitle = "Detail";
            var entity = voucherService.Search(x => x.Code == id && x.Type == VoucherType.TransferMoney).FirstOrDefault();
            if (entity == null)
            {
                return HttpNotFound();
            }

            var model = Mapper.Map<VoucherModel>(entity);
            return View("Detail", model);
        }

        [Compress]
        public async Task<ActionResult> Detail(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Detail";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.TransferMoney)
            {
                return HttpNotFound();
            }

            var model = Mapper.Map<VoucherModel>(entity);
            return View(model);
        }

        [Compress]
        public ActionResult Add()
        {
            ActionTitle = "Add";
            ViewBag.BankAccounts = accountService.GetBankAccounts();
            ViewBag.CashAccounts = accountService.GetCashAccounts();
            return View("Form", new VoucherModel
            {
                CreatedTime = DateTime.Now
            });
        }

        [Compress]
        public async Task<ActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Edit";
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Type != VoucherType.TransferMoney)
            {
                return HttpNotFound();
            }

            if (entity.Approved)
            {
                return RedirectToAction("Index");
            }

            var model = Mapper.Map<VoucherModel>(entity);

            ViewBag.BankAccounts = accountService.GetBankAccounts();
            ViewBag.CashAccounts = accountService.GetCashAccounts();
            return View("Form", model);
        }

        public async Task<JsonResult> Delete(int id, CancellationToken cancellationToken)
        {
            var entity = await voucherService.Single(id, cancellationToken);
            if (entity == null || entity.Approved || entity.Type != VoucherType.TransferMoney)
            {
                return Json(true);
            }
            await voucherService.Remove(id, cancellationToken);
            return Json(true);
        }

        public async Task<ActionResult> Save(VoucherModel model, CancellationToken cancellationToken)
        {
            Voucher entity = Mapper.Map<Voucher>(model);
            entity.Type = VoucherType.TransferMoney;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;

            if (entity.Id > 0)
            {
                await voucherService.Update(entity, cancellationToken);
            }
            else
            {
                entity.CreatedAt = DateTime.Now;
                entity.CreatedBy = User.Identity.Id;
                string prefix = string.Format("DCT{0:yyMM}", DateTime.Now);
                entity.Code = voucherService.GenerateCode(prefix);
                try
                {
                    await voucherService.Add(entity, cancellationToken);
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
            if (entity == null || entity.Type != VoucherType.TransferMoney)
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
            if (entity == null || entity.Type != VoucherType.TransferMoney)
            {
                return Json(true);
            }
            entity.Approved = false;
            await voucherService.Update(cancellationToken, entity, nameof(entity.Approved));
            return Json(true);
        }
    }
}
