using DSoft.Data;
using System.Linq;
using Vouchers.Entities;

namespace Vouchers.Services
{
    public interface IPaymentService : IService<Payment, int>
    {
        IQueryable<Payment> GetPayments(string person, PaymentType type);

        bool IsPayed(string voucherCode);
    }
}
