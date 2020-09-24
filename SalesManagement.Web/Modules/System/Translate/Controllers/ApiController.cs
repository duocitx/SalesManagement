using AutoMapper;
using DSoft;
using DSoft.Globalization;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using Translate.Entities;
using Translate.Models.ViewModels;
using Translate.Services;

namespace Translate.Controllers
{
    public class ApiController : AdminController
    {
        [Inject]
        protected IResourceService resourceService;
        [Inject]
        protected IResourceProvider resourceProvider;

        [DefaultAuthorize(Users = "system")]
        [HttpPost]
        public async Task<ActionResult> List(string query, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var resources = await resourceService.Search(query, cancellationToken);
            var items = resources.GroupBy(r => r.Name).AsEnumerable().Select(g => new TranslateViewModel
            {
                Name = g.Key,
                Values = g.ToDictionary(x => x.Culture, x => x.Value)
            });
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model);
        }

        [DefaultAuthorize(Users = "system")]
        [HttpPost]
        public async Task<JsonResult> Update(ResourceViewModel model, CancellationToken cancellationToken)
        {
            var entity = Mapper.Map<Resource>(model);
            await resourceService.Update(entity, cancellationToken);
            resourceProvider.Refresh();
            return Json(true);
        }

        [DefaultAuthorize(Users = "system")]
        [HttpPost]
        public async Task<JsonResult> Delete(string name, CancellationToken cancellationToken)
        {
            await resourceService.Remove(name, cancellationToken);
            resourceProvider.Refresh();
            return Json(true);
        }

        [AllowAnonymous]
        public ActionResult Find(string culture, string name)
        {
            return Content(resourceProvider.GetResource(name, culture) as string, "text");
        }
    }
}
