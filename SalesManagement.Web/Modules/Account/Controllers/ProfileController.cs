using Account.Models;
using AutoMapper;
using Core.Services;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using ProfileEntity = Core.Entities.Profile;

namespace Account.Controllers
{
    [DefaultAuthorize]
    public class ProfileController : AdminController
    {
        [Inject]
        protected IProfileService profileService;

        [Compress]
        public async Task<ActionResult> Index(CancellationToken cancellationToken)
        {
            ActionTitle = "Profile";
            var profile = await profileService.Single(User.Identity.Id, cancellationToken);
            var model = new ProfileViewModel
            {
                Item = Mapper.Map<ProfileModel>(profile)
            };
            return View("Profile", model);
        }

        [HttpPost]
        public async Task<ActionResult> Save(ProfileModel model, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(model.File) == false)
            {
                var imageInfo = model.File.Split(',');
                var data = Convert.FromBase64String(imageInfo[1]);
                var path = Server.MapPath("~/assets/avatars/" + model.Id + ".png");
                System.IO.File.WriteAllBytes(path, data);
            }
            var profile = Mapper.Map<ProfileEntity>(model);
            await profileService.Update(cancellationToken, profile,
                nameof(profile.Birthday),
                nameof(profile.Address),
                nameof(profile.Mobile),
                nameof(profile.Email));

            return Json(new
            {
                Success = true
            });
        }
    }
}
