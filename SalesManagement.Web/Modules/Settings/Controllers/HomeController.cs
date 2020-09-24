using DSoft.Configuration;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Settings.Models;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Settings.Controllers
{
    [DefaultAuthorize(Roles = "SYSTEM_CONFIGURATION_MANAGER")]
    public class HomeController : AdminController
    {
        [AdminLink(Icon = "fas icon-cogs", Category = "System", Title = "Settings", Weight = 1)]
        public ActionResult Index()
        {
            ConfigurationModel model = new ConfigurationModel
            {
                Languages = new List<LanguageModel>(),
                Company = CompanyConfiguration.Default.GetCompany()
            };
            foreach (var language in ApplicationConfiguration.Default.SupportLanguages)
            {
                model.Languages.Add(new LanguageModel
                {
                    Code = language.Key,
                    Title = language.Value
                });
            }
            return View(model);
        }

        [HttpPost]
        public ActionResult Index(ConfigurationModel model)
        {
            var result = CompanyConfiguration.Default.Write(model.Company);
            return Json(new { Success = result, Messages = CompanyConfiguration.Default.ErrorMessage });
        }
    }
}
