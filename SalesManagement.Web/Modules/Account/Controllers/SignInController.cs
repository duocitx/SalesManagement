using Account.Models;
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
    public class SignInController : AdminController
    {
        [Inject]
        private ISignInManager SignInManager { get; set; }
        [Inject]
        private IUserService UserService { get; set; }
        [Inject]
        private IPasswordHasher PasswordHasher { get; set; }

        [Compress]
        public ActionResult Index(string r)
        {
            ActionTitle = "Sign in";
            return View("SignIn", "_Site", new LoginViewModel
            {
                R = r
            });
        }

        [HttpPost]
        public async Task<ActionResult> Index(LoginViewModel model, CancellationToken cancellationToken)
        {
            if (false == ModelState.IsValid)
            {
                return ModelState.ToResult();
            }
            User user = UserService.Find(model.Account);
            if (user == null || PasswordHasher.VerifyHashedPassword(user.Password, model.Token) == false)
            {
                return Json(new JsonObjectResult
                {
                    Success = false,
                    Data = L["Account or token is incorrect."].ToHtmlString()
                });
            }
            var userData = await UserService.GetUserData(user.Id, user.Password);
            SignInManager.SignIn(model.Account, userData);
            return Json(new JsonObjectResult
            {
                Success = true,
                Data = model.R ?? "/account/profile"
            });
        }
    }
}
