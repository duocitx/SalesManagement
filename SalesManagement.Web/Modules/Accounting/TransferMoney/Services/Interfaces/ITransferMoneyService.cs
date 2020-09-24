using System.Threading;
using System.Threading.Tasks;
using Vouchers.Entities;
using Vouchers.Services;

namespace TransferMoney.Services
{
    public interface ITransferMoneyService : IVoucherService
    {
        Task Add(Voucher voucher, CancellationToken cancellationToken = default(CancellationToken));
        Task Update(Voucher voucher, CancellationToken cancellationToken = default(CancellationToken));
    }
}
