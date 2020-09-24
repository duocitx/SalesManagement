using Address.Models;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Linq;
using System.Web.Mvc;

namespace Address.Controllers
{
    public class DistrictController : LocationController<DistrictModel>
    {
        protected override LocationType LocationType => LocationType.District;

        [DefaultAuthorize(Roles = "ADDRESS_MANAGER_ROLE")]
        [AdminLink(Title = "District", Hidden = true)]
        [Compress]
        public ActionResult Index()
        {
            ActionTitle = "District";
            var provinces = locationService.Search(x => x.Type == LocationType.Province,
                xs => xs.OrderBy(x => x.Title))
                .Select(x => new SelectItemModel
                {
                    Id = x.Id,
                    Title = x.Title
                });
            ViewBag.Provinces = provinces;
            return View();
        }
    }
}
