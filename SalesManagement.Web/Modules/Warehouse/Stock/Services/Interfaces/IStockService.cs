using DSoft.Pagination;
using Stock.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vouchers.Entities;
using Vouchers.Services;

namespace Stock.Services
{
    public interface IStockService : IVoucherService
    {
        IList<string> Error { get; }
        Task<bool> Add(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default(CancellationToken));
        Task<bool> Update(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default(CancellationToken));
        new Task<bool> Remove(int id, CancellationToken cancellationToken = default(CancellationToken));

        PagedList<InventoryInStock> GetProductsInWarehouse(string customerCode, string warehouseCode, string voucherCode, DateTime toDate, string query, int pageIndex, int pageSize);
        IList<InventoryInStock> GetProductsInWarehouse(string warehouseCode, string voucherCode, DateTime toDate);
    }
}
