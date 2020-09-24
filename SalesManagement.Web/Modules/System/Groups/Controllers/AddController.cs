using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Groups.Models;
using Groups.Models.ViewModels;
using System.Linq;
using System.Web.Mvc;

namespace Groups.Controllers
{
    [DefaultAuthorize(Roles = "GROUP_MANAGER_ROLE", Users = "system")]
    public class AddController : AdminController
    {
        [Compress]
        public ActionResult Index()
        {
            ActionTitle = "Add new";
            return View("Form", new GroupViewModel
            {
                Item = new GroupModel
                {
                    Roles = ""
                },
                Roles = Engine.Current.Roles.ToDictionary(x => L[x.Key].ToHtmlString(), x => x.Value)
            });
        }
    }
}
