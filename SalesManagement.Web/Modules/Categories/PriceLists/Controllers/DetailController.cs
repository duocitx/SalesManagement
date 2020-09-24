using AutoMapper;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using People.Services;
using PriceLists.Models;
using PriceLists.Models.ViewModels;
using PriceLists.Services;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PriceLists.Controllers
{
    [DefaultAuthorize(Roles = "PRICE_LISTS_MANAGER_ROLE")]
    public class DetailController : AdminController
    {
        [Inject]
        protected IPriceListsService priceListsService;
        [Inject]
        protected IPersonService personService;

        public async Task<ActionResult> Index(int id, CancellationToken cancellationToken)
        {
            ActionTitle = "Detail";

            var entity = await priceListsService.Single(id, cancellationToken);
            if (entity == null)
            {
                return Redirect("/categories/pricelists");
            }

            var model = Mapper.Map<PriceListsViewModel>(entity);
            model.Customers = personService.Search(x => x.PriceListsCode == entity.Code).ToList()
                .Select(x => Mapper.Map<CustomerModel>(x)).ToList();
            model.Products = priceListsService.GetItems(entity.Code).Select(x => Mapper.Map<PriceListsItemModel>(x)).ToList();

            return View("Detail", model);
        }
    }
}
