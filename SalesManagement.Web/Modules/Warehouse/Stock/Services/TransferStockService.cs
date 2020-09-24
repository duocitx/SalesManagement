using Journal.Entities;
using SalesManagement.Web.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using Vouchers;
using Vouchers.Entities;

namespace Stock.Services
{
    public class TransferStockService : StockService
    {
        public TransferStockService(IManagerRepository<Voucher, int> repository) : base(repository)
        {
        }

        public override async Task<bool> Add(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default)
        {
            Error.Clear();
            voucher.Approved = true;
            voucher.Type = VoucherType.Transfer;
            foreach (var item in items)
            {
                item.VoucherCode = voucher.Code;
                item.Amount = item.Price + item.Cost - item.SaleOff - item.Discount;
            }
            TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                if (CheckExportNegativeInventory(items, null, voucher.WarehouseCode, null))
                {
                    return false;
                }
                Repository.Add(voucher);
                foreach (var item in items)
                {
                    ItemRepository.Add(item);

                    stockRepository.Add(new Entities.Stock
                    {
                        ProductCode = item.ProductCode,
                        VoucherCode = voucher.Code,
                        Type = -1,
                        Quantity = item.Quantity,
                        UnitPrice = item.Amount / item.Quantity,
                        ImportUnitPrice = item.ImportUnitPrice,
                        WarehouseCode = voucher.WarehouseCode,
                        Amount = item.Amount,
                        CreatedAt = voucher.CreatedTime
                    });
                    stockRepository.Add(new Entities.Stock
                    {
                        ProductCode = item.ProductCode,
                        VoucherCode = voucher.Code,
                        Type = 1,
                        Quantity = item.Quantity,
                        UnitPrice = item.Amount / item.Quantity,
                        ImportUnitPrice = item.Amount / item.Quantity,
                        WarehouseCode = voucher.WarehouseCode2,
                        Amount = item.Amount,
                        CreatedAt = voucher.CreatedTime
                    });
                }

                Accounting(voucher);

                await Context.SaveChangesAsync(cancellationToken);

                transactionScope.Complete();
            }
            catch (Exception ex)
            {
                Error.Add(ex.Message);
            }
            finally
            {
                transactionScope.Dispose();
            }
            return Error.Count == 0;
        }

        public override async Task<bool> Update(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default)
        {
            Error.Clear();
            var entity = Entities.Find(voucher.Id);
            if (entity == null || entity.Type != VoucherType.Transfer)
            {
                Error.Add("The record did not exist or was deleted.");
                return false;
            }
            if (entity.Approved)
            {
                Error.Add("The record did not allow modify.");
                return false;
            }

            voucher.Type = VoucherType.Transfer;
            foreach (var item in items)
            {
                item.VoucherCode = voucher.Code;
                item.Amount = item.Price + item.Cost - item.SaleOff - item.Discount;
            }

            TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                var voucherItems = ItemRepository.Search(x => x.VoucherCode == entity.Code);
                var itemsInStock = stockRepository.Search(x => x.VoucherCode == entity.Code);
                var payments = paymentRepository.Search(x => x.VoucherCode == entity.Code);
                var journalBooks = journalBookRepository.Search(x => x.VoucherCode == entity.Code);

                bool isPayed = payments.Any(x => x.Payed > 0);
                if (isPayed)
                {
                    Error.Add("The record did not allow modify.");
                    return false;
                }

                // Kiểm tra tồn kho âm
                if (CheckExportNegativeInventory(items, voucherItems, voucher.WarehouseCode, entity.WarehouseCode))
                {
                    return false;
                }
                if (CheckImportNegativeInventory(items, voucherItems, voucher.WarehouseCode2, entity.WarehouseCode2))
                {
                    return false;
                }

                foreach (var item in journalBooks)
                {
                    journalBookRepository.Remove(item);
                }
                foreach (var item in payments)
                {
                    paymentRepository.Remove(item);
                }
                foreach (var item in itemsInStock)
                {
                    stockRepository.Remove(item);
                }
                foreach (var item in voucherItems)
                {
                    ItemRepository.Remove(item);
                }

                Repository.Update(voucher,
                      nameof(voucher.CreatedTime),
                      nameof(voucher.PersonCode),
                      nameof(voucher.StaffCode),
                      nameof(voucher.WarehouseCode),
                      nameof(voucher.UnitCost),
                      nameof(voucher.Note),
                      nameof(voucher.TotalQuantity),
                      nameof(voucher.TotalWeight),
                      nameof(voucher.TotalPrice),
                      nameof(voucher.TotalCost),
                      nameof(voucher.TotalSaleOff),
                      nameof(voucher.TotalDiscount),
                      nameof(voucher.TotalAmount),
                      nameof(voucher.UpdatedBy),
                      nameof(voucher.UpdatedAt));

                foreach (var item in items)
                {
                    if (item.Quantity <= 0)
                    {
                        continue;
                    }
                    item.VoucherCode = voucher.Code;
                    item.Amount = item.Price + item.Cost - item.SaleOff - item.Discount;
                    item.ImportUnitPrice = item.Amount / item.Quantity;

                    ItemRepository.Add(item);

                    stockRepository.Add(new Entities.Stock
                    {
                        ProductCode = item.ProductCode,
                        VoucherCode = voucher.Code,
                        Type = 1,
                        Quantity = item.Quantity,
                        UnitPrice = item.ImportUnitPrice,
                        ImportUnitPrice = item.ImportUnitPrice,
                        WarehouseCode = voucher.WarehouseCode,
                        Amount = item.Amount,
                        CreatedAt = voucher.CreatedTime
                    });
                }

                Accounting(voucher);

                await Context.SaveChangesAsync(cancellationToken);

                transactionScope.Complete();
            }
            catch (Exception ex)
            {
                Error.Add(ex.Message);
            }
            finally
            {
                transactionScope.Dispose();
            }
            return Error.Count == 0;
        }

        public override async Task Remove(Voucher entity, CancellationToken cancellationToken = default)
        {
            Error.Clear();
            if (entity == null || entity.Type != VoucherType.Transfer)
            {
                Error.Add("The record did not exist or was deleted.");
                return;
            }
            if (entity.Approved)
            {
                Error.Add("The record did not allow modify.");
                return;
            }
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var items = ItemRepository.Search(x => x.VoucherCode == entity.Code);
                var itemsInStock = stockRepository.Search(x => x.VoucherCode == entity.Code);
                var payments = paymentRepository.Search(x => x.VoucherCode == entity.Code);
                var journalBooks = journalBookRepository.Search(x => x.VoucherCode == entity.Code);

                bool isPayed = payments.Any(x => x.Payed > 0);
                if (isPayed)
                {
                    Error.Add("The record did not allow modify.");
                    return;
                }
                if (CheckImportNegativeInventory(null, items, null, entity.WarehouseCode2))
                {
                    return;
                }

                foreach (var item in journalBooks)
                {
                    journalBookRepository.Remove(item);
                }
                foreach (var item in payments)
                {
                    paymentRepository.Remove(item);
                }
                foreach (var item in itemsInStock)
                {
                    stockRepository.Remove(item);
                }
                foreach (var item in items)
                {
                    ItemRepository.Remove(item);
                }
                Repository.Remove(entity);

                await Context.SaveChangesAsync(cancellationToken);

                transactionScope.Complete();
            }
        }

        /// <summary>
        /// Hạch toán kế toán
        /// </summary>
        /// <param name="voucher"></param>
        private void Accounting(Voucher voucher)
        {
            // Nhập kho
            journalBookRepository.Add(new JournalBook
            {
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                VoucherType = voucher.Type,
                AccountCode = "156",
                CorrespondingAccountCode = "5111",
                Note = "Hàng hoá",
                Debt = voucher.TotalPrice + voucher.TotalCost,
                WarehouseCode = voucher.WarehouseCode2,
                CreatedAt = DateTime.Now
            });
            // Xuất kho 
            journalBookRepository.Add(new JournalBook
            {
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                VoucherType = voucher.Type,
                AccountCode = "5111",
                CorrespondingAccountCode = "156",
                Note = "Doanh thu bán hàng hoá",
                Credit = voucher.TotalPrice + voucher.TotalCost,
                WarehouseCode = voucher.WarehouseCode,
                CreatedAt = DateTime.Now
            });
        }

        private bool CheckExportNegativeInventory(IEnumerable<VoucherItem> newItems, IEnumerable<VoucherItem> oldItems, string newWarehouse, string oldWarehouse = null)
        {
            Error.Clear();
            bool isNegative = false;
            if (newWarehouse != oldWarehouse)
            {
                foreach (var item in newItems)
                {
                    isNegative = IsNegativeInventory(item.ProductCode, 0, item.Quantity, item.ImportUnitPrice, newWarehouse);
                    if (isNegative)
                    {
                        Error.Add(L["Product {0} in {1} will be negative inventory.", item.ProductCode, newWarehouse].ToHtmlString());
                    }
                }
            }
            else
            {
                var updated = oldItems.Where(o => newItems.Any(n => n.ProductCode == o.ProductCode && n.ImportUnitPrice == o.ImportUnitPrice));
                var added = newItems.Where(n => !oldItems.Any(o => o.ProductCode == n.ProductCode && o.ImportUnitPrice == n.ImportUnitPrice));

                foreach (var item in added)
                {
                    isNegative = IsNegativeInventory(item.ProductCode, 0, item.Quantity, item.ImportUnitPrice, newWarehouse);
                    if (isNegative)
                    {
                        Error.Add(L["Product {0} in {1} will be negative inventory, you can not modify this voucher.", item.ProductCode, oldWarehouse].ToHtmlString());
                    }
                }

                foreach (var item in updated)
                {
                    var newItem = newItems.SingleOrDefault(n => n.ProductCode == item.ProductCode && n.ImportUnitPrice == item.ImportUnitPrice);
                    isNegative = IsNegativeInventory(item.ProductCode, item.Quantity, newItem.Quantity, item.ImportUnitPrice, oldWarehouse);
                    if (isNegative)
                    {
                        Error.Add(L["Product {0} in {1} will be negative inventory, you can not modify this voucher.", item.ProductCode, oldWarehouse].ToHtmlString());
                    }
                }
            }
            return Error.Count > 0;
        }

        private bool CheckImportNegativeInventory(IEnumerable<VoucherItem> newItems, IEnumerable<VoucherItem> oldItems, string newWarehouse, string oldWarehouse = null)
        {
            Error.Clear();
            bool isNegative = false;
            if (newWarehouse != oldWarehouse)
            {
                if (oldWarehouse != null)
                {
                    foreach (var item in oldItems)
                    {
                        var importUnitPrice = item.Amount / item.Quantity;
                        isNegative = IsNegativeInventory(item.ProductCode, 0, item.Quantity, importUnitPrice, oldWarehouse);
                        if (isNegative)
                        {
                            Error.Add(L["Product {0} in {1} will be negative inventory, you can not modify this voucher.", item.ProductCode, oldWarehouse].ToHtmlString());
                        }
                    }
                }
            }
            else
            {
                var updated = oldItems.Where(o => newItems.Any(n => n.ProductCode == o.ProductCode));
                var removed = oldItems.Where(o => !newItems.Any(n => n.ProductCode == o.ProductCode));

                foreach (var item in removed)
                {
                    var importUnitPrice = item.Amount / item.Quantity;
                    isNegative = IsNegativeInventory(item.ProductCode, 0, item.Quantity, importUnitPrice, oldWarehouse);
                    if (isNegative)
                    {
                        Error.Add(L["Product {0} in {1} will be negative inventory, you can not modify this voucher.", item.ProductCode, oldWarehouse].ToHtmlString());
                    }
                }

                foreach (var item in updated)
                {
                    var newItem = newItems.SingleOrDefault(n => n.ProductCode == item.ProductCode);
                    var importUnitPrice = item.Amount / item.Quantity;
                    isNegative = IsNegativeInventory(item.ProductCode, newItem.Quantity, item.Quantity, importUnitPrice, oldWarehouse);
                    if (isNegative)
                    {
                        Error.Add(L["Product {0} in {1} will be negative inventory, you can not modify this voucher.", item.ProductCode, oldWarehouse].ToHtmlString());
                    }
                }
            }
            return Error.Count > 0;
        }
    }
}
