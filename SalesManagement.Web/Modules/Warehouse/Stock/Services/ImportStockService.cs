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
    public class ImportStockService : StockService, IStockService
    {
        public ImportStockService(IManagerRepository<Voucher, int> repository) : base(repository)
        {
        }

        public override async Task<bool> Add(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default)
        {
            Error.Clear();
            voucher.Approved = true;
            voucher.Type = VoucherType.Import;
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
            if (entity == null || entity.Type != VoucherType.Import)
            {
                Error.Add("The record did not exist or was deleted.");
                return false;
            }
            if (entity.Approved)
            {
                Error.Add("The record did not allow modify.");
                return false;
            }

            voucher.Type = VoucherType.Import;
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

            TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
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
            if (entity == null || entity.Type != VoucherType.Import)
            {
                Error.Add("The record did not exist or was deleted.");
                return;
            }
            if (entity.Approved)
            {
                Error.Add("The record did not allow modify.");
                return;
            }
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
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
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
            // Phải thanh toán cho người bán hàng
            paymentRepository.Add(new Payment
            {
                Type = PaymentType.PaymentBuy,
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                CreatedAt = DateTime.Now,
                PersonCode = voucher.PersonCode,
                Total = voucher.TotalPrice - voucher.TotalSaleOff - voucher.TotalDiscount
            });

            // Phải thanh toán chi phí mua hàng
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
            /*
            // Phải thu tiền chiết khấu thương mại
            paymentRepository.Add(new Payment
            {
                Type = PaymentType.ReceiptDiscount,
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                CreatedAt = DateTime.Now,
                PersonCode = voucher.PersonCode,
                Total = voucher.TotalDiscount
            });
            */
            // Mua hàng về nhập kho
            journalBookRepository.Add(new JournalBook
            {
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                VoucherType = voucher.Type,
                AccountCode = "156",
                CorrespondingAccountCode = (voucher.TotalCost > 0) ? "331,335" : "331",
                Note = "Hàng hoá",
                Debt = voucher.TotalPrice + voucher.TotalCost - voucher.TotalSaleOff - voucher.TotalDiscount,
                WarehouseCode = voucher.WarehouseCode,
                CreatedAt = DateTime.Now
            });
            journalBookRepository.Add(new JournalBook
            {
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                VoucherType = voucher.Type,
                AccountCode = "331",
                CorrespondingAccountCode = "156",
                Note = "Phải trả cho người bán",
                Credit = voucher.TotalPrice - voucher.TotalSaleOff - voucher.TotalDiscount,
                PersonCode = voucher.PersonCode,
                CreatedAt = DateTime.Now
            });

            if (voucher.TotalCost > 0)
            {
                // Các khoản chi phí phát sinh trong quá trình mua hàng
                /*
                journalBookRepository.Add(new JournalBook
                {
                    VoucherCode = voucher.Code,
                    VoucherTime = voucher.CreatedTime,
                    VoucherType = voucher.Type,
                    AccountCode = "156",
                    CorrespondingAccountCode = "335",
                    Note = "Chi phí mua hàng",
                    Debt = voucher.TotalCost,
                    WarehouseCode = voucher.WarehouseCode,
                    CreatedAt = DateTime.Now
                });
                */
                journalBookRepository.Add(new JournalBook
                {
                    VoucherCode = voucher.Code,
                    VoucherTime = voucher.CreatedTime,
                    VoucherType = voucher.Type,
                    AccountCode = "335",
                    CorrespondingAccountCode = "156",
                    Note = "Chi phí phải trả",
                    Credit = voucher.TotalCost,
                    CreatedAt = DateTime.Now
                });
            }
            #region Chiết khấu thương mại
            /*
                        // Chiết khấu thương mại
                        journalBookRepository.Add(new JournalBook
                        {
                            VoucherCode = voucher.Code,
                            VoucherTime = voucher.CreatedTime,
                            VoucherType = voucher.Type,
                            AccountCode = "331",
                            CorrespondingAccountCode = "156",
                            Note = "Chiết khấu thương mại",
                            Debt = voucher.TotalDiscount,
                            PersonCode = voucher.PersonCode,
                            CreatedAt = DateTime.Now
                        });
                        journalBookRepository.Add(new JournalBook
                        {
                            VoucherCode = voucher.Code,
                            VoucherTime = voucher.CreatedTime,
                            VoucherType = voucher.Type,
                            AccountCode = "156",
                            CorrespondingAccountCode = "331",
                            Note = "Chiết khấu thương mại",
                            Credit = voucher.TotalDiscount,
                            WarehouseCode = voucher.WarehouseCode,
                            CreatedAt = DateTime.Now
                        });
                        */
            #endregion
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
