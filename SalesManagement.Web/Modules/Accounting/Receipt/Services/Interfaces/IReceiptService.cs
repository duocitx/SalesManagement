using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vouchers.Entities;
using Vouchers.Services;

namespace Receipt.Services
{
    public interface IReceiptService : IVoucherService
    {
        Task Add(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default(CancellationToken));
        Task Update(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default(CancellationToken));
        IList<VoucherItem> GetItems(string code);
    }
}
