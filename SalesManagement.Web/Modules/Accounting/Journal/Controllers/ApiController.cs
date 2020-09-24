using AutoMapper;
using DSoft;
using DSoft.Linq.Expressions;
using DSoft.Web.Mvc.Controllers;
using DSoft.Web.Security;
using Journal.Entities;
using Journal.Models;
using Journal.Services;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Journal.Controllers
{
    public class ApiController : ApiBaseController<JournalBookModel, SearchModel, int>
    {
        [Inject]
        protected IJournalBookService journalBookService;

        [DefaultAuthorize(Roles = "ACCOUNTING_ROLE")]
        public override JsonResult Search(SearchModel model, int pageIndex, int pageSize)
        {
            var filter = FilterBuilder.New<JournalBook>();
            if (model != null)
            {
                if (!string.IsNullOrWhiteSpace(model.Account))
                {
                    filter.And(x => x.AccountCode == model.Account);
                }
                if (!string.IsNullOrWhiteSpace(model.Voucher))
                {
                    filter.And(x => x.VoucherCode.Contains(model.Voucher));
                }
                if (!string.IsNullOrWhiteSpace(model.Person))
                {
                    filter.And(x => x.PersonCode == model.Person);
                }
                if (model.From.HasValue)
                {
                    filter.And(x => x.VoucherTime >= model.From);
                }
                if (model.To.HasValue)
                {
                    filter.And(x => x.VoucherTime <= model.To);
                }
            }

            var items = journalBookService.Search(filter, x => x.OrderByDescending(c => c.VoucherTime));
            model.Items = items.ToList().Select(x => Mapper.Map<JournalBookModel>(x)).ToList();
            model.Credit = items.Select(x => x.Credit).DefaultIfEmpty(0).Sum();
            model.Debt = items.Select(x => x.Debt).DefaultIfEmpty(0).Sum();

            return Json(model);
        }

        public override JsonResult Create(JournalBookModel model)
        {
            throw new NotImplementedException();
        }

        public override JsonResult Delete(int id)
        {
            throw new NotImplementedException();
        }

        public override JsonResult Update(JournalBookModel model)
        {
            throw new NotImplementedException();
        }
    }
}
