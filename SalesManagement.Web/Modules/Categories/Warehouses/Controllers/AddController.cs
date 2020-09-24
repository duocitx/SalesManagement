using Address;
using Address.Models;
using Address.Services;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Linq;
using System.Web.Mvc;

namespace Warehouses.Controllers
{
    [DefaultAuthorize(Roles = "CATEGORY_WAREHOUSE_MANAGER_ROLE")]
    public class AddController : AdminController
    {
        [Inject]
        protected ILocationService locationService;

        [Compress]
        public ActionResult Index()
        {
            ActionTitle = "Add";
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
