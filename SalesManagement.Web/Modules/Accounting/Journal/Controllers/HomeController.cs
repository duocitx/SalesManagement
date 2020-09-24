using Accounting.Services;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using People;
using People.Services;
using System.Linq;
using System.Web.Mvc;

namespace Journal.Controllers
{
    [DefaultAuthorize(Roles = "ACCOUNTING_ROLE")]
    public class HomeController : AdminController
    {
        [Inject]
        protected IPersonService personService;

        [Inject]
        protected IAccountService accountService;

        [AdminLink(Icon = "fas icon-book-open", Title = "Journal", Weight = 1000, Category = "Report")]
        [Compress]
        public ActionResult Index()
        {
            ViewBag.Accounts = accountService.Search(x => true, x => x.OrderBy(p => p.Code)).ToList().Select(x => new
            {
                Id = x.Code,
                Title = $"{x.Code} - {x.Title}"
            });
            ViewBag.People = personService.Search(x => x.Type != PersonType.None).Select(x => new
            {
                Id = x.Code,
                Title = x.FullName
            }).ToList();

            return View();
        }
    }
}
