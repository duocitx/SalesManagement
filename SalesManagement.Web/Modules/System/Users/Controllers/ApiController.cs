using AutoMapper;
using Core.Entities;
using DSoft;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using Users.Models;
using Users.Services;
using Profile = Core.Entities.Profile;

namespace Users.Controllers
{
    [DefaultAuthorize(Roles = "USER_ROLE", Users = "system")]
    public class ApiController : AdminController
    {
        [Inject(Name = "UserService")]
        protected IUserService UserService { get; set; }

        [HttpPost]
        public async Task<JsonResult> List(string query, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var items = UserService.Search(x => x.Id > 1 && (query == null || x.UserName.Contains(query)));
            var model = items.Pagination(pageIndex, pageSize).ConvertTo(u => Mapper.Map<UserModel>(u));
            foreach (var item in model)
            {
                var profile = await UserService.GetProfile(item.Id, cancellationToken);
                if (profile != null)
                {
                    Mapper.Map(profile, item);
                }
                item.Groups = UserService.GetGroups(item.Id).AsEnumerable().Select(g => Mapper.Map<GroupModel>(g)).ToList();
            }
            return Json(model);
        }

        [HttpPost]
        [DefaultAuthorize(Roles = "USER_MANAGER_ROLE", Users = "system")]
        public async Task<ActionResult> Save(UserModel model, CancellationToken cancellationToken)
        {
            if (model.Id > 0 && model.Id < 2)
            {
                return Json(false);
            }

            var entity = Mapper.Map<User>(model);
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = User.Identity.Id;
            var profile = Mapper.Map<Profile>(model);

            var groups = model.Groups.Select(g => Mapper.Map<Group>(g));

            await UserService.AddOrUpdate(entity, profile, groups, cancellationToken);

            return Json(new
            {
                Success = true
            });
        }

        [HttpPost]
        [DefaultAuthorize(Roles = "USER_MANAGER_ROLE", Users = "system")]
        public async Task<ActionResult> Delete(int id)
        {
            if (id < 2)
            {
                return Json(false);
            }
            await UserService.Remove(id);
            return Json(true);
        }

        [HttpPost]
        [DefaultAuthorize(Roles = "USER_CHANGE_PASSWORD_ROLE", Users = "system")]
        public async Task<ActionResult> ResetPassword(ChangePasswordModel model, CancellationToken cancellationToken)
        {
            try
            {
                if (model.Id <= 0)
                {
                    throw new ApplicationException("User was not found.");
                }
                //if (string.IsNullOrWhiteSpace(model.CurrentPassword))
                //{
                //    throw new ApplicationException("Current password is required.");
                //}
                if (string.IsNullOrWhiteSpace(model.Password))
                {
                    throw new ApplicationException("New password is required.");
                }
                if (string.IsNullOrWhiteSpace(model.ConfirmPassword))
                {
                    throw new ApplicationException("Confirm password is required.");
                }
                if (model.ConfirmPassword != model.Password)
                {
                    throw new ApplicationException("Confirm password not equals to new password");
                }
                await UserService.ResetPassword(model.Id, model.Password, cancellationToken);
                return Json(new
                {
                    Success = true,
                    Message = L["Update the password successfully."].ToHtmlString()
                });
            }
            catch (ApplicationException ex)
            {
                return Json(new
                {
                    Success = false,
                    Message = L[ex.Message].ToHtmlString()
                });
            }
        }
    }
}
