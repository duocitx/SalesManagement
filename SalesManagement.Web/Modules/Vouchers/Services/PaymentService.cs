using DSoft.Data;
using DSoft.Linq.Expressions;
using SalesManagement.Web.Data;
using System.Linq;
using Vouchers.Entities;

namespace Vouchers.Services
{
    public class PaymentService : BaseService<DataContext, Payment, int>, IPaymentService
    {
        private readonly IManagerRepository<Voucher, int> _voucherRepository;

        public PaymentService(IManagerRepository<Payment, int> repository,
            IManagerRepository<Voucher, int> voucherRepository) : base(repository)
        {
            _voucherRepository = voucherRepository;
        }

        public IQueryable<Payment> GetPayments(string person, PaymentType type)
        {
            var filter = FilterBuilder.New<Payment>();
            filter.And(p => p.Type == type);
            filter.And(p => p.Total > p.Payed);
            if (string.IsNullOrWhiteSpace(person) == false)
            {
                filter.And(p => p.PersonCode == person);
            }
            var payments = Search(filter, q => q.OrderBy(p => p.VoucherTime));
            return from p in payments
                   join v in _voucherRepository.Entities on p.VoucherCode equals v.Code
                   where v.Approved
                   select p;
        }

        public bool IsPayed(string voucherCode)
        {
            return Entities.Any(x => x.Payed > 0 && x.VoucherCode == voucherCode);
        }
    }
}
