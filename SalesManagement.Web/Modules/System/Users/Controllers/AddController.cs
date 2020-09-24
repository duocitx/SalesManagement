using AutoMapper;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Users.Models;
using Users.Models.ViewModels;
using Users.Services;

namespace Users.Controllers
{
    [DefaultAuthorize(Roles = "USER_MANAGER_ROLE", Users = "system")]
    public class AddController : AdminController
    {
        [Inject(Name = "UserService")]
        protected IUserService UserService { get; set; }

        [Compress]
        public ActionResult Index()
        {
            ActionTitle = "Add new";
            return View("Form", new UserViewModel
            {
                Item = new UserModel(),
                Groups = UserService.GetGroups(0).AsEnumerable().Select(g => Mapper.Map<GroupModel>(g))
            });
        }
    }
}
