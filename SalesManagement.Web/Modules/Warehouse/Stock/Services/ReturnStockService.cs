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
    public class ReturnStockService : StockService
    {
        public ReturnStockService(IManagerRepository<Voucher, int> repository) : base(repository)
        {
        }

        public override async Task<bool> Add(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default)
        {
            Error.Clear();
            voucher.Approved = true;
            voucher.Type = VoucherType.Return;
            TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                Repository.Add(voucher);
                foreach (var item in items)
                {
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

        public override async Task<bool> Update(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default)
        {
            Error.Clear();
            var entity = Entities.Find(voucher.Id);
            if (entity == null || entity.Type != VoucherType.Return)
            {
                Error.Add("The record did not exist or was deleted.");
                return false;
            }
            if (entity.Approved)
            {
                Error.Add("The record did not allow modify.");
                return false;
            }

            voucher.Type = VoucherType.Return;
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
                foreach (var item in items)
                {
                    item.VoucherCode = voucher.Code;
                    item.Amount = item.Price + item.Cost - item.SaleOff - item.Discount;
                    item.ImportUnitPrice = item.Amount / item.Quantity;
                }

                bool isNegative = CheckNegativeInventory(items, voucherItems, voucher.WarehouseCode, entity.WarehouseCode);
                if (isNegative)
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
            if (entity == null || entity.Type != VoucherType.Return)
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
                if (CheckNegativeInventory(null, items, null, entity.WarehouseCode))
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
            // Trả lại tiền cho khách hàng
            paymentRepository.Add(new Payment
            {
                Type = PaymentType.PaymentReturn,
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                CreatedAt = DateTime.Now,
                PersonCode = voucher.PersonCode,
                Total = voucher.TotalPrice
            });
            // Nhập kho
            journalBookRepository.Add(new JournalBook
            {
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                VoucherType = voucher.Type,
                AccountCode = "5111",
                CorrespondingAccountCode = "131",
                Note = "Doanh thu bán hàng hoá",
                Debt = voucher.TotalPrice,
                WarehouseCode = voucher.WarehouseCode,
                CreatedAt = DateTime.Now
            });
            journalBookRepository.Add(new JournalBook
            {
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                VoucherType = voucher.Type,
                AccountCode = "131",
                CorrespondingAccountCode = "5111",
                Note = "Phải trả lại khách hàng",
                Credit = voucher.TotalPrice,
                PersonCode = voucher.PersonCode,
                CreatedAt = DateTime.Now
            });
        }

        private bool CheckNegativeInventory(IEnumerable<VoucherItem> newItems, IEnumerable<VoucherItem> oldItems, string newWarehouse, string oldWarehouse = null)
        {
            Error.Clear();
            bool isNegative = false;
            if (newWarehouse != oldWarehouse)
            {
                if (oldWarehouse != null)
                {
                    foreach (var item in oldItems)
                    {
                        isNegative = IsNegativeInventory(item.ProductCode, 0, item.Quantity, item.ImportUnitPrice, oldWarehouse);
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
                    isNegative = IsNegativeInventory(item.ProductCode, 0, item.Quantity, item.ImportUnitPrice, oldWarehouse);
                    if (isNegative)
                    {
                        Error.Add(L["Product {0} in {1} will be negative inventory, you can not modify this voucher.", item.ProductCode, oldWarehouse].ToHtmlString());
                    }
                }

                foreach (var item in updated)
                {
                    var newItem = newItems.SingleOrDefault(n => n.ProductCode == item.ProductCode);
                    isNegative = IsNegativeInventory(item.ProductCode, newItem.Quantity, item.Quantity, item.ImportUnitPrice, oldWarehouse);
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
