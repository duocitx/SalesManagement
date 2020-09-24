using AutoMapper;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using Users.Models;
using Users.Models.ViewModels;
using Users.Services;

namespace Users.Controllers
{
    [DefaultAuthorize(Roles = "USER_MANAGER_ROLE", Users = "system")]
    public class EditController : AdminController
    {
        [Inject(Name = "UserService")]
        protected IUserService UserService { get; set; }

        [Compress]
        [DefaultAuthorize(Roles = "USER_MANAGER_ROLE", Users = "system")]
        public async Task<ActionResult> Index(int id, CancellationToken cancellationToken)
        {
            if (id < 2)
            {
                return RedirectToAction("Add");
            }
            var entity = await UserService.Single(id, cancellationToken);
            if (entity == null || entity.UserName == "system")
            {
                return HttpNotFound();
            }
            ActionTitle = "Edit";
            var model = new UserViewModel
            {
                Item = Mapper.Map<UserModel>(entity)
            };
            var profile = await UserService.GetProfile(entity.Id, cancellationToken);
            if (profile != null)
            {
                Mapper.Map(profile, model.Item);
            }
            model.Item.Groups = UserService.GetGroups(entity.Id).AsEnumerable().Select(g => Mapper.Map<GroupModel>(g)).ToList();
            model.Groups = UserService.GetGroups(0).AsEnumerable().Select(g => Mapper.Map<GroupModel>(g));
            return View("Form", model);
        }
    }
}
