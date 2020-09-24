using Address.Models;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Web.Mvc;

namespace Address.Controllers
{
    public class ProvinceController : LocationController<ProvinceModel>
    {
        protected override LocationType LocationType => LocationType.Province;

        [DefaultAuthorize(Roles = "ADDRESS_MANAGER_ROLE")]
        [AdminLink(Title = "Province", Hidden = true)]
        [Compress]
        public ActionResult Index()
        {
            ActionTitle = "Province";
            return View();
        }
    }
}
