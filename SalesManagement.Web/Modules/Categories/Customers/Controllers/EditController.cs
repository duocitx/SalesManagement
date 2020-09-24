using Address;
using Address.Models;
using Address.Services;
using AutoMapper;
using Customers.Models;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using People;
using People.Services;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Customers.Controllers
{
    [DefaultAuthorize(Roles = "CUSTOMER_MANAGER_ROLE")]
    public class EditController : AdminController
    {
        [Inject]
        protected ILocationService locationService;
        [Inject]
        protected IPersonService personService;

        [Compress]
        public async Task<ActionResult> Index(int id, CancellationToken cancellationToken)
        {
            var entity = await personService.Single(id, cancellationToken);
            if (entity == null || entity.Type != PersonType.Customer)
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

            var employees = personService.Search(x => x.Type == PersonType.Employee,
               xs => xs.OrderBy(x => x.FullName))
               .Select(x => new SelectItemModel
               {
                   Id = x.Id,
                   Title = x.FullName
               });
            ViewBag.Employees = employees;

            var model = Mapper.Map<CustomerModel>(entity);
            return View(model);
        }
    }
}
