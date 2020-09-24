using Address.Models;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Linq;
using System.Web.Mvc;

namespace Address.Controllers
{
    public class VillageController : LocationController<VillageModel>
    {
        protected override LocationType LocationType => LocationType.Village;

        [DefaultAuthorize(Roles = "ADDRESS_MANAGER_ROLE")]
        [AdminLink(Title = "Village", Hidden = true)]
        [Compress]
        public ActionResult Index()
        {
            ActionTitle = "Village";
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
