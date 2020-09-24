using Address.Entities;
using Address.Models;
using Address.Services;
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

namespace Address.Controllers
{
    public abstract class LocationController<TLocationModel> : AdminController
        where TLocationModel : LocationModel
    {
        [Inject]
        protected ILocationService locationService;

        abstract protected LocationType LocationType { get; }

        [DefaultAuthorize(Roles = "ADDRESS_MANAGER_ROLE")]
        [HttpPost]
        public JsonResult List(string query, int pageIndex, int pageSize)
        {
            var items = locationService.Search(x => x.Type == LocationType && (query == null || x.Title.Contains(query)));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<TLocationModel>(x)));
        }

        [DefaultAuthorize(Roles = "ADDRESS_MANAGER_ROLE")]
        [HttpPost]
        public async Task<JsonResult> Save(TLocationModel model, CancellationToken cancellationToken)
        {
            Location entity = Mapper.Map<Location>(model);
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = User.Identity.Id;
            entity.Type = LocationType;

            await locationService.AddOrUpdate(cancellationToken, entity, nameof(entity.Title), nameof(entity.ProvinceId), nameof(entity.DistrictId), nameof(entity.WardId), nameof(entity.UpdatedAt), nameof(entity.UpdatedBy));

            return Json(new
            {
                Success = true
            });
        }

        [DefaultAuthorize(Roles = "ADDRESS_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (LocationType != LocationType.Village)
            {
                var locations = locationService.Search(x => x.ProvinceId == id);
                if (locations.Count() > 0)
                {
                    return Json(false);
                }
            }
            var location = await locationService.Single(id, cancellationToken);
            if (location != null && location.Type == LocationType)
            {
                await locationService.Remove(location, cancellationToken);
            }
            return Json(true);
        }

        [AllowAnonymous]
        public JsonResult GetDistricts(int provinceId)
        {
            var districts = locationService.Search(x => x.Type == LocationType.District && x.ProvinceId == provinceId,
                xs => xs.OrderBy(x => x.Title))
                .Select(x => new SelectItemModel
                {
                    Id = x.Id,
                    Title = x.Title
                });
            return Json(districts);
        }

        [AllowAnonymous]
        public JsonResult GetWards(int districtId)
        {
            var wards = locationService.Search(x => x.Type == LocationType.Ward && x.DistrictId == districtId,
                xs => xs.OrderBy(x => x.Title))
                .Select(x => new SelectItemModel
                {
                    Id = x.Id,
                    Title = x.Title
                });
            return Json(wards);
        }

        [AllowAnonymous]
        public JsonResult GetVillages(int wardId)
        {
            var villages = locationService.Search(x => x.Type == LocationType.Village && x.WardId == wardId,
                xs => xs.OrderBy(x => x.Title))
                .Select(x => new SelectItemModel
                {
                    Id = x.Id,
                    Title = x.Title
                });
            return Json(villages);
        }
    }
}
