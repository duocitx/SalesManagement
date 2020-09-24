using DSoft;
using DSoft.Web.Mvc.Globalization;
using Journal.Entities;
using People.Entities;
using PriceLists.Entities;
using Products.Entities;
using SalesManagement.Web.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vouchers.Entities;
using Vouchers.Services;

namespace Stock.Services
{
    public partial class StockService : VoucherService, IStockService
    {
        public IList<string> Error { get; private set; }

        [Inject]
        protected IManagerRepository<Entities.Stock, int> stockRepository;
        [Inject]
        protected IManagerRepository<JournalBook, int> journalBookRepository;
        [Inject]
        protected IManagerRepository<Product, int> productRepository;
        [Inject]
        protected IManagerRepository<Payment, int> paymentRepository;
        [Inject]
        protected IManagerRepository<Person> personRepository;
        [Inject]
        protected IManagerRepository<PriceListsItem> priceListsRepository;
        [Inject]
        public IMvcLocalization L { get; protected set; }

        public StockService(IManagerRepository<Voucher, int> repository) : base(repository)
        {
            Error = new List<string>();
        }

        public virtual Task<bool> Add(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public virtual Task<bool> Update(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public new virtual async Task<bool> Remove(int id, CancellationToken cancellationToken)
        {
            await base.Remove(id, cancellationToken);
            return Error.Count == 0;
        }
    }
}
