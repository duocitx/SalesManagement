using AutoMapper;
using DSoft;
using DSoft.Pagination;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Employees.Models;
using People;
using People.Entities;
using People.Services;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Employees.Controllers
{
    public class ApiController : AdminController
    {
        [Inject]
        protected IPersonService personService;

        [DefaultAuthorize(Roles = "EMPLOYEE_MANAGER_ROLE")]
        [HttpPost]
        public JsonResult List(string query, int pageIndex, int pageSize)
        {
            var items = personService.Search(x => x.Type == PersonType.Employee
                && (query == null || x.FullName.Contains(query) || x.Code.Contains(query) || x.Mobile.Contains(query)));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<EmployeeModel>(x)));
        }

        [DefaultAuthorize(Roles = "EMPLOYEE_MANAGER_ROLE")]
        [HttpPost]
        public async Task<JsonResult> Save(EmployeeModel model, CancellationToken cancellationToken)
        {
            Person entity = Mapper.Map<Person>(model);
            string prefix = string.Format("NV{0:yyMM}", DateTime.Now);
            entity.Code = personService.GenerateCode(prefix);
            entity.FullName = $"{entity.FirstName} {entity.LastName}";
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = User.Identity.Id;
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = User.Identity.Id;
            entity.Type = PersonType.Employee;

            await personService.AddOrUpdate(cancellationToken, entity,
                nameof(entity.FirstName),
                nameof(entity.LastName),
                nameof(entity.FullName),
                nameof(entity.Mobile),
                nameof(entity.Position),
                nameof(entity.ProvinceId),
                nameof(entity.DistrictId),
                nameof(entity.WardId),
                nameof(entity.VillageId),
                nameof(entity.Street),
                nameof(entity.UpdatedAt),
                nameof(entity.UpdatedBy));

            return Json(new
            {
                Success = true
            });
        }

        [DefaultAuthorize(Roles = "EMPLOYEE_MANAGER_ROLE")]
        [HttpPost]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var products = personService.Search(x => x.Id == id && x.Type == PersonType.Employee);
            if (products.Count() == 0)
            {
                return Json(true);
            }
            await personService.Remove(id, cancellationToken);
            return Json(true);
        }

        [DefaultAuthorize]
        public JsonResult Search(string query, int pageIndex, int pageSize)
        {
            var items = personService.Search(x => x.Type == PersonType.Employee
                && (query == null || x.FullName.Contains(query) || x.Code.Contains(query) || x.Mobile.Contains(query)));
            var model = items.Pagination(pageIndex, pageSize);
            return Json(model.ConvertTo(x => Mapper.Map<EmployeeModel>(x)));
        }
    }
}
