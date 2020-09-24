using DSoft;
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
using Vouchers.Services;

namespace Receipt.Services
{
    public class ReceiptService : VoucherService, IReceiptService
    {
        [Inject]
        protected IManagerRepository<VoucherItem> itemRepository;
        [Inject]
        protected IManagerRepository<JournalBook, int> journalBookRepository;
        [Inject]
        protected IManagerRepository<Payment, int> paymentRepository;

        public ReceiptService(IManagerRepository<Voucher, int> repository) : base(repository)
        {
        }

        public async Task Add(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default(CancellationToken))
        {
            Payment payment;
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                voucher.Approved = true;
                Repository.Add(voucher);

                foreach (var item in items)
                {
                    if (item.Amount == 0)
                    {
                        continue;
                    }
                    item.VoucherCode = voucher.Code;
                    itemRepository.Add(item);
                    payment = null;
                    if (voucher.PaymentType == PaymentType.ReceiptSell || voucher.PaymentType == PaymentType.ReceiptDiscount)
                    {
                        payment = paymentRepository.Search(x => x.VoucherCode == item.ProductCode && x.PersonCode == voucher.PersonCode && x.Type == voucher.PaymentType).FirstOrDefault();
                    }
                    if (payment != null)
                    {
                        payment.Payed += item.Amount;
                    }
                }

                Accounting(voucher);

                await Context.SaveChangesAsync(cancellationToken);

                transactionScope.Complete();
            }
        }

        public async Task Update(Voucher voucher, IEnumerable<VoucherItem> items, CancellationToken cancellationToken = default(CancellationToken))
        {
            var entity = Entities.Find(voucher.Id);
            if (entity == null)
            {
                throw new ApplicationException("The record did not exist or was deleted.");
            }
            if (entity.Approved)
            {
                return;
            }
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var voucherItems = itemRepository.Search(x => x.VoucherCode == entity.Code);
                var journalBooks = journalBookRepository.Search(x => x.VoucherCode == entity.Code);
                Payment payment;

                foreach (var item in journalBooks)
                {
                    journalBookRepository.Remove(item);
                }
                foreach (var item in voucherItems)
                {
                    itemRepository.Remove(item);
                    payment = null;
                    if (voucher.PaymentType == PaymentType.ReceiptSell || voucher.PaymentType == PaymentType.ReceiptDiscount)
                    {
                        payment = paymentRepository.Search(x => x.VoucherCode == item.ProductCode && x.PersonCode == voucher.PersonCode && x.Type == voucher.PaymentType).FirstOrDefault();
                    }
                    if (payment != null)
                    {
                        payment.Payed -= item.Amount;
                    }
                }

                Repository.Update(voucher,
                      nameof(voucher.CreatedTime),
                      nameof(voucher.PersonCode),
                      nameof(voucher.DebtAccountCode),
                      nameof(voucher.Note),
                      nameof(voucher.TotalAmount),
                      nameof(voucher.UpdatedBy),
                      nameof(voucher.UpdatedAt));

                foreach (var item in items)
                {
                    if (item.Amount == 0)
                    {
                        continue;
                    }
                    item.VoucherCode = voucher.Code;
                    itemRepository.Add(item);
                    payment = null;
                    if (voucher.PaymentType == PaymentType.ReceiptSell || voucher.PaymentType == PaymentType.ReceiptDiscount)
                    {
                        payment = paymentRepository.Search(x => x.VoucherCode == item.ProductCode && x.PersonCode == voucher.PersonCode && x.Type == voucher.PaymentType).FirstOrDefault();
                    }
                    if (payment != null)
                    {
                        payment.Payed += item.Amount;
                    }
                }

                Accounting(voucher);

                await Context.SaveChangesAsync(cancellationToken);

                transactionScope.Complete();
            }
        }

        public override async Task Remove(Voucher entity, CancellationToken cancellationToken = default)
        {
            if (entity == null || entity.Approved)
            {
                return;
            }
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var items = itemRepository.Search(x => x.VoucherCode == entity.Code);
                var journalBooks = journalBookRepository.Search(x => x.VoucherCode == entity.Code);

                foreach (var item in journalBooks)
                {
                    journalBookRepository.Remove(item);
                }
                Payment payment;
                foreach (var item in items)
                {
                    itemRepository.Remove(item);
                    payment = null;
                    if (entity.PaymentType == PaymentType.ReceiptSell || entity.PaymentType == PaymentType.ReceiptDiscount)
                    {
                        payment = paymentRepository.Search(x => x.VoucherCode == item.ProductCode && x.PersonCode == entity.PersonCode && x.Type == entity.PaymentType).FirstOrDefault();
                    }
                    if (payment != null)
                    {
                        payment.Payed -= item.Amount;
                    }
                }
                Repository.Remove(entity);

                await Context.SaveChangesAsync(cancellationToken);

                transactionScope.Complete();
            }
        }

        public IList<VoucherItem> GetItems(string code)
        {
            var items = itemRepository.Search(x => x.VoucherCode == code);
            return items.ToList();
        }

        /// <summary>
        /// Hạch toán kế toán
        /// </summary>
        /// <param name="voucher"></param>
        private void Accounting(Voucher voucher)
        {
            if (string.IsNullOrWhiteSpace(voucher.DebtAccountCode))
            {
                return;
            }

            switch (voucher.PaymentType)
            {
                case PaymentType.ReceiptSell:
                    journalBookRepository.Add(new JournalBook
                    {
                        VoucherCode = voucher.Code,
                        VoucherTime = voucher.CreatedTime,
                        VoucherType = voucher.Type,
                        AccountCode = voucher.DebtAccountCode,
                        CorrespondingAccountCode = "131",
                        Note = voucher.Note,
                        Debt = voucher.TotalAmount,
                        PersonCode = voucher.PersonCode,
                        CreatedAt = DateTime.Now
                    });
                    journalBookRepository.Add(new JournalBook
                    {
                        VoucherCode = voucher.Code,
                        VoucherTime = voucher.CreatedTime,
                        VoucherType = voucher.Type,
                        AccountCode = "131",
                        CorrespondingAccountCode = voucher.DebtAccountCode,
                        Note = voucher.Note,
                        Credit = voucher.TotalAmount,
                        PersonCode = voucher.PersonCode,
                        CreatedAt = DateTime.Now
                    });
                    break;
                case PaymentType.ReceiptDiscount:
                    journalBookRepository.Add(new JournalBook
                    {
                        VoucherCode = voucher.Code,
                        VoucherTime = voucher.CreatedTime,
                        VoucherType = voucher.Type,
                        AccountCode = voucher.DebtAccountCode,
                        CorrespondingAccountCode = "331",
                        Note = voucher.Note,
                        Debt = voucher.TotalAmount,
                        PersonCode = voucher.PersonCode,
                        CreatedAt = DateTime.Now
                    });
                    journalBookRepository.Add(new JournalBook
                    {
                        VoucherCode = voucher.Code,
                        VoucherTime = voucher.CreatedTime,
                        VoucherType = voucher.Type,
                        AccountCode = "331",
                        CorrespondingAccountCode = voucher.DebtAccountCode,
                        Note = voucher.Note,
                        Credit = voucher.TotalAmount,
                        PersonCode = voucher.PersonCode,
                        CreatedAt = DateTime.Now
                    });
                    break;
                case PaymentType.ReceiptOther:
                    journalBookRepository.Add(new JournalBook
                    {
                        VoucherCode = voucher.Code,
                        VoucherTime = voucher.CreatedTime,
                        VoucherType = voucher.Type,
                        AccountCode = voucher.DebtAccountCode,
                        CorrespondingAccountCode = "1388",
                        Note = voucher.Note,
                        Debt = voucher.TotalAmount,
                        PersonCode = voucher.PersonCode,
                        CreatedAt = DateTime.Now
                    });
                    journalBookRepository.Add(new JournalBook
                    {
                        VoucherCode = voucher.Code,
                        VoucherTime = voucher.CreatedTime,
                        VoucherType = voucher.Type,
                        AccountCode = "1388",
                        CorrespondingAccountCode = voucher.DebtAccountCode,
                        Note = voucher.Note,
                        Credit = voucher.TotalAmount,
                        PersonCode = voucher.PersonCode,
                        CreatedAt = DateTime.Now
                    });
                    break;
            }
        }
    }
}
