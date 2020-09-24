using DSoft;
using DSoft.Data;
using DSoft.Linq.Expressions;
using People;
using People.Entities;
using Products.Entities;
using Report.Models.Sale;
using SalesManagement.Web.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using Vouchers;
using Vouchers.Entities;

namespace Report.Services
{
    public class SaleReportService : BaseService<DataContext, Voucher, int>, ISaleReportService
    {
        [Inject]
        protected IManagerRepository<Person> personRepository;
        [Inject]
        protected IManagerRepository<VoucherItem> itemRepository;
        [Inject]
        protected IManagerRepository<Product, int> productRepository;

        public SaleReportService(IRepository<DataContext, Voucher, int> repository) : base(repository)
        {
        }

        public IList<StaffViewModel> GetSaleReport(IEnumerable<string> staffCodes, DateTime? fromDate, DateTime? toDate)
        {
            var filterInvoice = FilterBuilder.New<Voucher>(v => v.Type == VoucherType.Export);
            if (fromDate.HasValue)
            {
                filterInvoice.And(s => s.CreatedTime >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                filterInvoice.And(s => s.CreatedTime <= toDate.Value);
            }
            var invoices = Repository.Search(filterInvoice);

            var filterStaff = FilterBuilder.New<Person>(p => p.Type == PersonType.Employee);
            if (staffCodes != null && staffCodes.Count() > 0)
            {
                filterStaff.And(p => staffCodes.Contains(p.Code));
            }

            var staffEntities = personRepository.Search(filterStaff);
            IList<StaffViewModel> staffs = new List<StaffViewModel>();
            foreach (var staff in staffEntities)
            {
                StaffViewModel staffViewModel = new StaffViewModel
                {
                    Id = staff.Id,
                    Code = staff.Code,
                    FullName = staff.FullName,
                    Items = new List<CustomerViewModel>()
                };

                var customerCodes = invoices.Where(x => x.StaffCode == staff.Code).Select(x => x.PersonCode).Distinct();
                foreach (var customerCode in customerCodes)
                {
                    if (string.IsNullOrWhiteSpace(customerCode))
                    {
                        continue;
                    }
                    var customer = personRepository.Entities.SingleOrDefault(p => p.Code == customerCode);
                    if (customer == default)
                    {
                        continue;
                    }
                    var customerViewModel = new CustomerViewModel
                    {
                        Id = customer.Id,
                        Code = customer.Code,
                        FullName = customer.FullName,
                        Items = new List<ProductViewModel>()
                    };
                    var invoiceCodes = invoices.Where(x => x.StaffCode == staff.Code && x.PersonCode == customerCode).Select(x => x.Code).Distinct();
                    var invoiceItems = itemRepository.Search(x => invoiceCodes.Contains(x.VoucherCode));
                    Dictionary<string, ProductViewModel> products = new Dictionary<string, ProductViewModel>();
                    foreach (var invoiceItem in invoiceItems)
                    {
                        var product = productRepository.Entities.SingleOrDefault(p => p.Code == invoiceItem.ProductCode);
                        if (product == default)
                        {
                            continue;
                        }
                        if (products.ContainsKey(invoiceItem.ProductCode))
                        {
                            products[invoiceItem.ProductCode].Weight += invoiceItem.Weight;
                            products[invoiceItem.ProductCode].Amount += invoiceItem.Amount;
                        }
                        else
                        {
                            ProductViewModel productViewModel = new ProductViewModel
                            {
                                Id = product.Id,
                                Code = product.Code,
                                Title = product.Title,
                                Weight = invoiceItem.Weight,
                                Amount = invoiceItem.Amount
                            };
                            products.Add(invoiceItem.ProductCode, productViewModel);
                        }
                    }

                    customerViewModel.Items = products.Select(x => x.Value).ToList();
                    customerViewModel.Weight = customerViewModel.Items.Sum(x => x.Weight);
                    customerViewModel.Amount = customerViewModel.Items.Sum(x => x.Amount);
                    staffViewModel.Items.Add(customerViewModel);
                }

                staffViewModel.Weight = staffViewModel.Items.Sum(x => x.Weight);
                staffViewModel.Amount = staffViewModel.Items.Sum(x => x.Amount);
                staffs.Add(staffViewModel);
            }
            return staffs;
        }
    }
}
