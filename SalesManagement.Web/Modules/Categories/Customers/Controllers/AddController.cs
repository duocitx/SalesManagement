using Address;
using Address.Models;
using Address.Services;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using People;
using People.Services;
using System.Linq;
using System.Web.Mvc;

namespace Customers.Controllers
{
    [DefaultAuthorize(Roles = "CUSTOMER_MANAGER_ROLE")]
    public class AddController : AdminController
    {
        [Inject]
        protected ILocationService locationService;
        [Inject]
        protected IPersonService personService;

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

            var employees = personService.Search(x => x.Type == PersonType.Employee,
               xs => xs.OrderBy(x => x.FullName))
               .Select(x => new SelectItemModel
               {
                   Id = x.Id,
                   Title = x.FullName
               });
            ViewBag.Employees = employees;

            return View();
        }
    }
}
