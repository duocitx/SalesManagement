using Accounting.Entities;
using Accounting.Models;
using Accounting.Services;
using AutoMapper;
using DSoft;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Accounting.Controllers
{
    public class ApiController : AdminController
    {
        [Inject]
        protected IAccountService accountService;

        [DefaultAuthorize(Roles = "CATEGORY_ACCOUNT_MANAGER_ROLE")]
        public JsonResult List(string query, int pageIndex, int pageSize)
        {
            var items = accountService.Search(x => query == null || x.Title.Contains(query) || x.Code.Contains(query), x => x.OrderBy(a => a.IsSystem));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<AccountModel>(x)));
        }

        [DefaultAuthorize(Roles = "CATEGORY_ACCOUNT_MANAGER_ROLE")]
        [HttpPost]
        public async Task<JsonResult> Save(AccountModel model, CancellationToken cancellationToken)
        {
            Account entity = Mapper.Map<Account>(model);
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = User.Identity.Id;
            entity.IsSystem = false;
            if (model.Id > 0)
            {
                var account = await accountService.Single(model.Id);
                if (account == null || account.IsSystem)
                {
                    return Json(new
                    {
                        Success = true
                    });
                }
            }

            entity.Code = $"{model.ParentCode}{model.Code}";

            await accountService.AddOrUpdate(cancellationToken, entity,
                nameof(entity.Title),
                nameof(entity.Code),
                nameof(entity.ParentCode),
                nameof(entity.WarehouseCode),
                nameof(entity.UpdatedAt),
                nameof(entity.UpdatedBy));

            return Json(new
            {
                Success = true
            });
        }

        [DefaultAuthorize(Roles = "CATEGORY_ACCOUNT_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var account = await accountService.Single(id);
            if (account == null || account.IsSystem)
            {
                return Json(false);
            }
            await accountService.Remove(id, cancellationToken);
            return Json(true);
        }
    }
}
