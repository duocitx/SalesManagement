using AutoMapper;
using DSoft;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using Warehouses.Entities;
using Warehouses.Models;
using Warehouses.Services;

namespace Warehouses.Controllers
{
    public class ApiController : AdminController
    {
        [Inject]
        protected IWarehouseService warehouseService;

        [DefaultAuthorize(Roles = "CATEGORY_WAREHOUSE_MANAGER_ROLE")]
        [HttpPost]
        public JsonResult List(string query, int pageIndex, int pageSize)
        {
            var items = warehouseService.Search(x => (query == null || x.Title.Contains(query) || x.Code.Contains(query)));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<WarehouseModel>(x)));
        }

        [DefaultAuthorize(Roles = "CATEGORY_WAREHOUSE_MANAGER_ROLE")]
        [HttpPost]
        public async Task<JsonResult> Save(WarehouseModel model, CancellationToken cancellationToken)
        {
            Warehouse entity = Mapper.Map<Warehouse>(model);
            string prefix = string.Format("KHO{0:yyMM}", DateTime.Now);
            entity.Code = warehouseService.GenerateCode(prefix);
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = User.Identity.Id;
            await warehouseService.AddOrUpdate(cancellationToken, entity,
                nameof(entity.Title),
                nameof(entity.ProvinceId),
                nameof(entity.DistrictId),
                nameof(entity.WardId),
                nameof(entity.VillageId),
                nameof(entity.Street),
                nameof(entity.UpdatedAt),
                nameof(entity.UpdatedBy));

            return Json(new
            {
                Success = true
            });
        }

        [DefaultAuthorize(Roles = "CATEGORY_WAREHOUSE_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var product = warehouseService.Single(id);
            if (product == null)
            {
                return Json(true);
            }
            await warehouseService.Remove(id, cancellationToken);
            return Json(true);
        }

        [DefaultAuthorize]
        public JsonResult Search(string query, int pageIndex, int pageSize)
        {
            var items = warehouseService.Search(x => (query == null || x.Title.Contains(query) || x.Code.Contains(query)));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<WarehouseModel>(x)), JsonRequestBehavior.AllowGet);
        }
    }
}
