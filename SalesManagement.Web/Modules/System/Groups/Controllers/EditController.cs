using AutoMapper;
using Core.Services;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Groups.Models;
using Groups.Models.ViewModels;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Groups.Controllers
{
    [DefaultAuthorize(Roles = "GROUP_MANAGER_ROLE", Users = "system")]
    public class EditController : AdminController
    {
        [Inject]
        protected IGroupService GroupService { get; set; }

        [Compress]
        public async Task<ActionResult> Index(int id, CancellationToken cancellationToken)
        {
            var group = await GroupService.Single(id, cancellationToken);
            if (group == null || group.IsSystem && User.Identity.Name.ToLower() != "system")
            {
                return HttpNotFound();
            }
            ActionTitle = "Edit";
            var model = new GroupViewModel
            {
                Item = Mapper.Map<GroupModel>(group)
            };
            if (model.Item.Roles == null)
            {
                model.Item.Roles = "";
            }
            model.Roles = Engine.Current.Roles.ToDictionary(x => L[x.Key].ToHtmlString(), x => x.Value);
            return View("Form", model);
        }
    }
}
