using AutoMapper;
using Customers.Models;
using DSoft;
using DSoft.Linq.Expressions;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using People;
using People.Entities;
using People.Services;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Customers.Controllers
{
    public class ApiController : AdminController
    {
        [Inject]
        protected IPersonService personService;

        [DefaultAuthorize(Roles = "CUSTOMER_MANAGER_ROLE")]
        [HttpPost]
        public JsonResult List(string query, int pageIndex, int pageSize)
        {
            var items = personService.Search(x => x.Type == PersonType.Customer
                && (query == null || x.FullName.Contains(query) || x.Code.Contains(query) || x.Mobile.Contains(query)));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<CustomerModel>(x)));
        }

        [DefaultAuthorize(Roles = "CUSTOMER_MANAGER_ROLE")]
        [HttpPost]
        public async Task<JsonResult> Save(CustomerModel model, CancellationToken cancellationToken)
        {
            // Thêm mới hoặc cập nhật thông tin khách hàng
            Person entity = Mapper.Map<Person>(model);
            string prefix = string.Format("KH{0:yyMM}", DateTime.Now);
            entity.Code = personService.GenerateCode(prefix);
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = User.Identity.Id;
            entity.Type = PersonType.Customer;
            await personService.AddOrUpdate(cancellationToken, entity,
                nameof(entity.FullName),
                nameof(entity.Mobile),
                nameof(entity.ProvinceId),
                nameof(entity.DistrictId),
                nameof(entity.WardId),
                nameof(entity.VillageId),
                nameof(entity.Street),
                nameof(entity.ParentId),
                nameof(entity.PriceListsCode),
                nameof(entity.UpdatedAt),
                nameof(entity.UpdatedBy));

            return Json(new
            {
                Success = true
            });
        }

        [DefaultAuthorize(Roles = "CUSTOMER_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var products = personService.Search(x => x.Id == id && x.Type == PersonType.Customer);
            if (products.Count() == 0)
            {
                return Json(true);
            }
            await personService.Remove(id, cancellationToken);
            return Json(true);
        }

        [DefaultAuthorize]
        public JsonResult Search(string query, int pageIndex, int pageSize, string[] excludes = null)
        {
            FilterExpression<Person> filter = FilterBuilder.New<Person>(x => x.Type == PersonType.Customer);
            if (string.IsNullOrEmpty(query) == false)
            {
                filter.And(x => x.FullName.Contains(query) || x.Code.Contains(query) || x.Mobile.Contains(query));
            }
            if (excludes != null && excludes.Length > 0)
            {
                filter.And(x => excludes.Contains(x.Code) == false);
            }
            var items = personService.Search(filter);
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<CustomerModel>(x)));
        }
    }
}
