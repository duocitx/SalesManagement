using Address.Models;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Linq;
using System.Web.Mvc;

namespace Address.Controllers
{
    public class WardController : LocationController<WardModel>
    {
        protected override LocationType LocationType => LocationType.Ward;

        [DefaultAuthorize(Roles = "ADDRESS_MANAGER_ROLE")]
        [AdminLink(Title = "Ward", Hidden = true)]
        [Compress]
        public ActionResult Index()
        {
            ActionTitle = "Ward";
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
