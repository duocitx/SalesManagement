using AutoMapper;
using DSoft;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Products.Entities;
using Products.Models;
using Products.Services;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Products.Controllers
{
    public class ProductController : AdminController
    {
        [Inject]
        protected IProductService productService;

        [DefaultAuthorize(Roles = "PRODUCT_MANAGER_ROLE")]
        [AdminLink(Icon = "fas icon-laptop", Title = "Products")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }

        [DefaultAuthorize(Roles = "PRODUCT_MANAGER_ROLE")]
        [HttpPost]
        public ActionResult List(string query, int pageIndex, int pageSize)
        {
            var items = productService.Search(x => query == null || x.Code.Contains(query) || x.Title.Contains(query));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<ProductModel>(x)));
        }

        [DefaultAuthorize(Roles = "PRODUCT_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Save(ProductModel model, CancellationToken cancellationToken)
        {
            if (productService.IsCodeExists(model.Id, model.Code))
            {
                ModelState.AddModelError("Code", L["That code is taken. Try another."].ToString());
            }
            if (false == ModelState.IsValid)
            {
                return ModelState.ToResult();
            }

            Product entity = Mapper.Map<Product>(model);
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = User.Identity.Id;

            await productService.AddOrUpdate(cancellationToken, entity,
                nameof(entity.Code),
                nameof(entity.Title),
                nameof(entity.CategoryId),
                nameof(entity.SaleOff),
                nameof(entity.Discount),
                nameof(entity.Weight),
                nameof(entity.Unit),
                nameof(entity.UnitPrice),
                nameof(entity.UpdatedAt),
                nameof(entity.UpdatedBy));

            return Json(new
            {
                Success = true
            });
        }

        [DefaultAuthorize(Roles = "PRODUCT_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await productService.Remove(id, cancellationToken);
            return Json(true);
        }

        [DefaultAuthorize]
        public ActionResult Search(string query, int pageIndex, int pageSize)
        {
            var items = productService.Search(x => query == null || x.Code.Contains(query) || x.Title.Contains(query));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<ProductModel>(x)), JsonRequestBehavior.AllowGet);
        }
    }
}
