using AutoMapper;
using DSoft;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using PriceLists.Models;
using PriceLists.Models.ViewModels;
using Products.Models;
using Products.Services;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace PriceLists.Controllers
{
    [DefaultAuthorize(Roles = "PRICE_LISTS_MANAGER_ROLE")]
    public class AddController : AdminController
    {
        [Inject]
        protected IProductService productService;

        public ActionResult Index()
        {
            ActionTitle = "Add";

            var products = productService.Search(x => true, q => q.OrderBy(x => x.Code)).ToList()
                .Select(x => new PriceListsItemModel
                {
                    Product = Mapper.Map<ProductModel>(x)
                }).ToList();
            return View("Form", new PriceListsViewModel
            {
                Activated = true,
                Products = products,
                Customers = new List<CustomerModel>()
            });
        }
    }
}
