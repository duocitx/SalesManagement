using AutoMapper;
using DSoft;
using DSoft.Linq.Expressions;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Mvc.Controllers;
using DSoft.Web.Security;
using People.Entities;
using PriceLists.Entities;
using PriceLists.Models;
using PriceLists.Models.ViewModels;
using PriceLists.Services;
using Products.Entities;
using Products.Models;
using Products.Services;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using PriceListsEntity = PriceLists.Entities.PriceLists;

namespace PriceLists.Controllers
{
    [DefaultAuthorize(Roles = "PRICE_LISTS_MANAGER_ROLE")]
    public class ApiController : AsyncApiBaseController<PriceListsViewModel, PriceListsSearchViewModel, int>
    {
        [Inject]
        protected IPriceListsService baseService;
        [Inject]
        protected IProductService productService;

        [DefaultAuthorize]
        public ActionResult SearchProducts(string query, string[] excludes, int pageIndex, int pageSize)
        {
            FilterExpression<Product> filter = FilterBuilder.New<Product>(true);
            if (string.IsNullOrEmpty(query) == false)
            {
                filter.And(x => x.Code.Contains(query) || x.Title.Contains(query));
            }
            if (excludes != null && excludes.Count() > 0)
            {
                filter.And(x => excludes.Contains(x.Code) == false);
            }
            var items = productService.Search(filter, x => x.OrderBy(s => s.Code));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<ProductModel>(x)), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public override Task<JsonResult> Search(PriceListsSearchViewModel filter, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            FilterExpression<PriceListsEntity> filterExpression = FilterBuilder.New<PriceListsEntity>(true);
            if (string.IsNullOrWhiteSpace(filter.Query) == false)
            {
                filterExpression.And(x => x.Code.Contains(filter.Query) || x.Title.Contains(filter.Query));
            }
            switch (filter.Status)
            {
                case 1:
                    filterExpression.And(x => x.Activated == false);
                    break;
                case 2:
                    filterExpression.And(x => x.Activated == true);
                    break;
                default:
                    break;
            }
            var items = baseService.Search(filterExpression);
            var model = items.Pagination(pageIndex, pageSize);
            var json = Json(model.ConvertTo(x => Mapper.Map<PriceListsModel>(x)));
            return Task.FromResult(json);
        }

        [HttpPost]
        public override async Task<JsonResult> Create(PriceListsViewModel model, CancellationToken cancellationToken)
        {
            var entity = Mapper.Map<PriceListsEntity>(model);
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = User.Identity.Id;
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            var products = model.Products?.Select(x => Mapper.Map<PriceListsItem>(x));
            var customers = model.Customers?.Select(x => Mapper.Map<Person>(x));
            await baseService.Add(entity, products, customers, cancellationToken);

            return Json(new JsonObjectResult
            {
                Success = true
            });
        }

        [HttpPost]
        public override async Task<JsonResult> Update(PriceListsViewModel model, CancellationToken cancellationToken)
        {
            var entity = Mapper.Map<PriceListsEntity>(model);
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            var products = model.Products?.Select(x => Mapper.Map<PriceListsItem>(x));
            var customers = model.Customers?.Select(x => Mapper.Map<Person>(x));
            await baseService.Update(entity, products, customers, cancellationToken);

            return Json(new JsonObjectResult
            {
                Success = true
            });
        }

        [HttpPost]
        public override async Task<JsonResult> Delete(int id, CancellationToken cancellationToken)
        {
            await baseService.Remove(id, cancellationToken);

            return Json(new JsonObjectResult
            {
                Success = true
            });
        }
    }
}
