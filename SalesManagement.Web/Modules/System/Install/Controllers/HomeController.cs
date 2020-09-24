using Core.Entities;
using Core.Services;
using DSoft;
using DSoft.Web.Mvc;
using SalesManagement.Web.Data;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Install.Controllers
{
    public class HomeController : AdminController
    {
        [Inject(Name = "UserService")]
        protected Users.Services.IUserService userService;
        [Inject]
        protected IGroupService groupService;

        public async Task<JsonResult> Index(CancellationToken cancellationToken)
        {
            DataContext context = new DataContext();
            context.Database.CreateIfNotExists();

            await groupService.AddOrUpdate(cancellationToken, new Group
            {
                Id = 1,
                Name = "Hệ thống",
                IsSystem = true,
                Roles = string.Join(",", Engine.Current.Roles.Values.SelectMany(x => x).Select(x => x.Value)),
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            }, "Name", "Roles", "IsSystem", "UpdatedAt");

            await userService.AddOrUpdate(new User
            {
                Id = 1,
                Activated = true,
                Password = "HP@u7c@@",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                UserName = "system"
            }, new Profile
            {
                Position = "Quản trị hệ thống",
                Id = 1,
                FirstName = "Nguyễn",
                LastName = "Hữu được"
            }, new Group[] {
                new Group { Id = 1 }
            }, cancellationToken);

            return Json(new
            {
                Success = true
            });
        }
    }
}
