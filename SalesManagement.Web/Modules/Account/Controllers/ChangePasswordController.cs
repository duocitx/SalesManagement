using Core.Entities;
using Core.Services;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Account.Controllers
{
    [DefaultAuthorize]
    public class ChangePasswordController : AdminController
    {
        [Inject]
        private ISignInManager SignInManager { get; set; }
        [Inject]
        private IUserService UserService { get; set; }
        [Inject]
        private IPasswordHasher PasswordHasher { get; set; }

        public ActionResult Index()
        {
            ActionTitle = "Change your password";
            return View("ChangePassword");
        }

        [HttpPost]
        public async Task<JsonResult> Index(string currentPassword, string newPassword, string confirmPassword, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                return Json(new JsonObjectResult
                {
                    Success = false,
                    Data = L["New password is invalid."].ToHtmlString()
                });
            }
            if (newPassword != confirmPassword)
            {
                return Json(new JsonObjectResult
                {
                    Success = false,
                    Data = L["Password not match."].ToHtmlString()
                });
            }
            User user = UserService.Find(User.Identity.Name);
            if (user == null || PasswordHasher.VerifyHashedPassword(user.Password, currentPassword) == false)
            {
                return Json(new JsonObjectResult
                {
                    Success = false,
                    Data = L["Current password is incorrect."].ToHtmlString()
                });
            }
            user.Password = PasswordHasher.Hash(newPassword);
            await UserService.Update(cancellationToken, user, nameof(user.Password));
            return Json(new JsonObjectResult
            {
                Success = true,
                Data = L["Your password has been changed."].ToHtmlString()
            });
        }
    }
}
