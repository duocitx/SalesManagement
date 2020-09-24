using Address;
using Address.Models;
using Address.Services;
using AutoMapper;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using Warehouses.Models;
using Warehouses.Services;

namespace Warehouses.Controllers
{
    [DefaultAuthorize(Roles = "CATEGORY_WAREHOUSE_MANAGER_ROLE")]
    public class EditController : AdminController
    {
        [Inject]
        protected ILocationService locationService;
        [Inject]
        protected IWarehouseService warehouseService;

        [Compress]
        public async Task<ActionResult> Index(int id, CancellationToken cancellationToken)
        {
            var entity = await warehouseService.Single(id, cancellationToken);
            if (entity == null)
            {
                return HttpNotFound();
            }

            ActionTitle = "Edit";
            var provinces = locationService.Search(x => x.Type == LocationType.Province,
               xs => xs.OrderBy(x => x.Title))
               .Select(x => new SelectItemModel
               {
                   Id = x.Id,
                   Title = x.Title
               });

            ViewBag.Provinces = provinces;
            var model = Mapper.Map<WarehouseModel>(entity);

            return View(model);
        }
    }
}
