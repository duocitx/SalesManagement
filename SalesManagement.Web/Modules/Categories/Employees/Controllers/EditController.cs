using Address;
using Address.Models;
using Address.Services;
using AutoMapper;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Employees.Models;
using People.Services;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Employees.Controllers
{
    [DefaultAuthorize(Roles = "EMPLOYEE_MANAGER_ROLE")]
    public class EditController : AdminController
    {
        [Inject]
        protected ILocationService locationService;
        [Inject]
        protected IPersonService personService;

        [Compress]
        public async Task<ActionResult> Index(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Edit";
            var provinces = locationService.Search(x => x.Type == LocationType.Province,
               xs => xs.OrderBy(x => x.Title))
               .Select(x => new SelectItemModel
               {
                   Id = x.Id,
                   Title = x.Title
               });
            ViewBag.Provinces = provinces;

            var entity = await personService.Single(id, cancellationToken);
            var model = Mapper.Map<EmployeeModel>(entity);

            return View(model);
        }
    }
}
