using AutoMapper;
using DSoft;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Products.Entities;
using Products.Models;
using Products.Services;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Products.Controllers
{
    public class CategoryController : AdminController
    {
        [Inject]
        protected IProductCategoryService categoryService;
        [Inject]
        protected IProductService productService;

        [DefaultAuthorize(Roles = "PRODUCT_CATEGORY_MANAGER_ROLE")]
        [AdminLink(Icon = "fas icon-tags", Title = "Product categories")]
        [Compress]
        public ActionResult Index()
        {
            return View();
        }

        [DefaultAuthorize(Roles = "PRODUCT_CATEGORY_MANAGER_ROLE")]
        [HttpPost]
        public ActionResult List(string query, int pageIndex, int pageSize)
        {
            var items = categoryService.Search(x => query == null || x.Title.Contains(query));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<ProductCategoryModel>(x)));
        }

        [DefaultAuthorize(Roles = "PRODUCT_CATEGORY_MANAGER_ROLE")]
        [HttpPost]
        public async Task<JsonResult> Save(ProductCategoryModel model, CancellationToken cancellationToken)
        {
            ProductCategory entity = Mapper.Map<ProductCategory>(model);
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = User.Identity.Id;

            await categoryService.AddOrUpdate(cancellationToken, entity, nameof(entity.Title), nameof(entity.UpdatedAt), nameof(entity.UpdatedBy));

            return Json(new
            {
                Success = true
            });
        }

        [DefaultAuthorize(Roles = "PRODUCT_CATEGORY_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var products = productService.Search(x => x.CategoryId == id);
            if (products.Count() > 0)
            {
                return Json(false);
            }
            await categoryService.Remove(id, cancellationToken);
            return Json(true);
        }

        [DefaultAuthorize]
        public ActionResult Search(string query, int pageIndex, int pageSize)
        {
            var items = categoryService.Search(x => query == null || x.Title.Contains(query));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<ProductCategoryModel>(x)));
        }
    }
}
