using AutoMapper;
using DSoft;
using DSoft.Linq.Expressions;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Journal.Entities;
using Journal.Services;
using People;
using People.Services;
using Report.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Report.Controllers
{
    [DefaultAuthorize(Roles = "REPORT_DEBT_ROLE")]
    public class DebtController : AdminController
    {
        [Inject]
        protected IJournalBookService journalBookService;
        [Inject]
        protected IPersonService personService;

        [AdminLink(Title = "Debt report", Category = "Report", Icon = "fab icon-amazon-pay", Weight = 2)]
        public ActionResult Index()
        {
            DebtReportSearchModel model = new DebtReportSearchModel
            {
                People = personService.Search(x => x.Type != PersonType.None).Select(x => new PersonItem
                {
                    Id = x.Code,
                    Title = x.FullName
                }).ToList(),
                Credit = new DebtReportModel(),
                Debt = new DebtReportModel(),
                Items = new List<PersonReportModel>()
            };
            return View(model);
        }

        public ActionResult Detail(DebtReportSearchModel model)
        {
            var filter = FilterBuilder.New<JournalBook>();
            filter.And(x => x.AccountCode == "331" || x.AccountCode == "131");
            if (model != null)
            {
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
            var journalBookItems = journalBookService.Search(filter, q => q.OrderBy(x => x.VoucherTime));
            return View();
        }

        public JsonResult Search(DebtReportSearchModel model)
        {
            var filter = FilterBuilder.New<JournalBook>();
            filter.And(x => x.AccountCode == "331" || x.AccountCode == "131");
            if (model != null)
            {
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

            var journalBookItems = journalBookService.Search(filter);

            var groups = journalBookItems.ToList().GroupBy(x => x.PersonCode);
            model.Credit = new DebtReportModel();
            model.Debt = new DebtReportModel();
            model.Items = new List<PersonReportModel>();

            foreach (var group in groups)
            {
                var entity = personService.Search(x => x.Code == group.Key).FirstOrDefault();
                if (entity == null)
                {
                    continue;
                }
                PersonReportModel reportItem = new PersonReportModel
                {
                    Debt = new DebtReportModel(),
                    Credit = new DebtReportModel(),
                    Person = Mapper.Map<PersonModel>(entity)
                };
                var items = group.GroupBy(x => x.AccountCode);
                foreach (var item in items)
                {
                    switch (item.Key)
                    {
                        case "331":
                            reportItem.Debt.Total = item.Select(x => x.Credit).DefaultIfEmpty(0).Sum();
                            reportItem.Debt.Payed = item.Select(x => x.Debt).DefaultIfEmpty(0).Sum();
                            break;
                        case "131":
                            reportItem.Credit.Total = item.Select(x => x.Debt).DefaultIfEmpty(0).Sum();
                            reportItem.Credit.Payed = item.Select(x => x.Credit).DefaultIfEmpty(0).Sum();
                            break;
                        default:
                            break;
                    }
                }
                model.Items.Add(reportItem);
            }
            model.Items = model.Items.Where(x => x.Credit.Remain != 0 || x.Debt.Remain != 0).OrderByDescending(x => x.Credit.Remain).ToList();
            model.Credit.Total = model.Items.Select(x => x.Credit).Select(x => x.Total).DefaultIfEmpty(0).Sum();
            model.Credit.Payed = model.Items.Select(x => x.Credit).Select(x => x.Payed).DefaultIfEmpty(0).Sum();
            model.Debt.Total = model.Items.Select(x => x.Debt).Select(x => x.Total).DefaultIfEmpty(0).Sum();
            model.Debt.Payed = model.Items.Select(x => x.Debt).Select(x => x.Payed).DefaultIfEmpty(0).Sum();
            return Json(model);
        }
    }
}
