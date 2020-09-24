using DSoft.Data;
using System.Collections.Generic;
using Vouchers.Entities;

namespace Vouchers.Services
{
    public interface IVoucherService : IService<Voucher, int>
    {
        IList<VoucherItem> GetItems(string code);
        string GenerateCode(string prefix);
    }
}
