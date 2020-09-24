using AutoMapper;
using Core.Entities;
using Core.Services;
using DSoft;
using DSoft.Linq.Expressions;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Groups.Models;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Groups.Controllers
{
    [DefaultAuthorize(Roles = "GROUP_ROLE", Users = "system")]
    public class ApiController : AdminController
    {
        [Inject]
        protected IGroupService GroupService { get; set; }

        [HttpPost]
        public ActionResult List(string query, int pageIndex, int pageSize)
        {
            var filter = FilterBuilder.New<Group>(true);
            if (User.Identity.Name.ToLower() != "system")
            {
                filter.And(g => g.IsSystem == false);
            }
            if (string.IsNullOrEmpty(query) == false)
            {
                filter.And(g => g.Name.Contains(query));
            }
            var items = GroupService.Search(filter);
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model);
        }

        [HttpPost]
        [DefaultAuthorize(Roles = "GROUP_MANAGER_ROLE", Users = "system")]
        public async Task<ActionResult> Save(GroupModel model, CancellationToken cancellationToken)
        {
            var entity = Mapper.Map<Group>(model);

            if ((entity.Id == 1 || entity.IsSystem) && User.Identity.Name.ToLower() != "system")
            {
                return Json(false);
            }

            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            if (entity.Id == 0)
            {
                entity.IsSystem = false;
            }
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = User.Identity.Id;

            await GroupService.AddOrUpdate(cancellationToken, entity, nameof(entity.Name), nameof(entity.Roles), nameof(entity.UpdatedAt), nameof(entity.UpdatedBy));

            return Json(new
            {
                Success = true
            });
        }

        [HttpPost]
        [DefaultAuthorize(Roles = "GROUP_MANAGER_ROLE", Users = "system")]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var entity = await GroupService.Single(id);
            if (entity == null || entity.IsSystem)
            {
                return Json(false);
            }
            await GroupService.Remove(entity, cancellationToken);
            return Json(true);
        }
    }
}
