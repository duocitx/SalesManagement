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
    public class ExportStockService : StockService
    {
        public ExportStockService(IManagerRepository<Voucher, int> repository) : base(repository)
        {
        }

        public override async Task<bool> Add(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default)
        {
            Error.Clear();
            voucher.Approved = true;
            voucher.Type = VoucherType.Export;
            TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                if (CheckNegativeInventory(items, null, voucher.WarehouseCode, null))
                {
                    return false;
                }
                Repository.Add(voucher);
                foreach (var item in items)
                {
                    item.VoucherCode = voucher.Code;
                    item.Amount = item.Price + item.Cost - item.SaleOff - item.Discount;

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
                }

                Accounting(voucher);
                if (Error.Count == 0)
                {

                    await Context.SaveChangesAsync(cancellationToken);

                    transactionScope.Complete();
                }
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
            if (entity == null || entity.Type != VoucherType.Export)
            {
                Error.Add("The record did not exist or was deleted.");
                return false;
            }
            if (entity.Approved)
            {
                Error.Add("The record did not allow modify.");
                return false;
            }

            voucher.Type = VoucherType.Export;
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

                if (CheckNegativeInventory(items, voucherItems, voucher.WarehouseCode, entity.WarehouseCode))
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

                await Context.SaveChangesAsync(cancellationToken);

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
                    //item.ImportUnitPrice = item.Amount / item.Quantity;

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
            if (entity == null || entity.Type != VoucherType.Export)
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
            // Phải thu của khách hàng
            paymentRepository.Add(new Payment
            {
                Type = PaymentType.ReceiptSell,
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                CreatedAt = DateTime.Now,
                PersonCode = voucher.PersonCode,
                Total = voucher.TotalPrice - voucher.TotalSaleOff
            });

            // Phải thanh toán chi phí bán hàng
            if (voucher.TotalCost > 0)
            {
                paymentRepository.Add(new Payment
                {
                    Type = PaymentType.PaymentCost,
                    VoucherCode = voucher.Code,
                    VoucherTime = voucher.CreatedTime,
                    CreatedAt = DateTime.Now,
                    Total = voucher.TotalCost
                });
            }

            // Xuất kho bán hàng 
            journalBookRepository.Add(new JournalBook
            {
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                VoucherType = voucher.Type,
                AccountCode = "131",
                CorrespondingAccountCode = "5111",
                Note = "Phải thu của khách hàng",
                Debt = voucher.TotalPrice - voucher.TotalSaleOff,
                PersonCode = voucher.PersonCode,
                CreatedAt = DateTime.Now
            });
            journalBookRepository.Add(new JournalBook
            {
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                VoucherType = voucher.Type,
                AccountCode = "5111",
                CorrespondingAccountCode = "131",
                Note = "Doanh thu bán hàng hoá",
                Credit = voucher.TotalPrice - voucher.TotalSaleOff,
                WarehouseCode = voucher.WarehouseCode,
                CreatedAt = DateTime.Now
            });

            if (voucher.TotalCost > 0)
            {
                // Các khoản chi phí phát sinh trong quá trình bán hàng
                journalBookRepository.Add(new JournalBook
                {
                    VoucherCode = voucher.Code,
                    VoucherTime = voucher.CreatedTime,
                    VoucherType = voucher.Type,
                    AccountCode = "6421",
                    CorrespondingAccountCode = "335",
                    Note = "Chi phí bán hàng",
                    Debt = voucher.TotalCost,
                    WarehouseCode = voucher.WarehouseCode,
                    CreatedAt = DateTime.Now
                });
                journalBookRepository.Add(new JournalBook
                {
                    VoucherCode = voucher.Code,
                    VoucherTime = voucher.CreatedTime,
                    VoucherType = voucher.Type,
                    AccountCode = "335",
                    CorrespondingAccountCode = "6421",
                    Note = "Chi phí bán hàng phải trả",
                    Credit = voucher.TotalCost,
                    CreatedAt = DateTime.Now
                });
            }
        }

        private bool CheckNegativeInventory(IEnumerable<VoucherItem> newItems, IEnumerable<VoucherItem> oldItems, string newWarehouse, string oldWarehouse = null)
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
    }
}
