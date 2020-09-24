using DSoft;
using Journal.Entities;
using SalesManagement.Web.Data;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using Vouchers.Entities;
using Vouchers.Services;

namespace TransferMoney.Services
{
    public class TransferMoneyService : VoucherService, ITransferMoneyService
    {
        [Inject]
        protected IManagerRepository<JournalBook, int> journalBookRepository;

        public TransferMoneyService(IManagerRepository<Voucher, int> repository) : base(repository)
        {
        }


        public override async Task Add(Voucher voucher, CancellationToken cancellationToken = default)
        {
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                Repository.Add(voucher);

                Accounting(voucher);

                await Context.SaveChangesAsync(cancellationToken);

                transactionScope.Complete();
            }
        }

        public async Task Update(Voucher voucher, CancellationToken cancellationToken = default)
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
                var journalBooks = journalBookRepository.Search(x => x.VoucherCode == entity.Code);

                foreach (var item in journalBooks)
                {
                    journalBookRepository.Remove(item);
                }

                Repository.Update(voucher,
                      nameof(voucher.CreatedTime),
                      nameof(voucher.DebtAccountCode),
                      nameof(voucher.CreditAccountCode),
                      nameof(voucher.Note),
                      nameof(voucher.TotalAmount),
                      nameof(voucher.UpdatedBy),
                      nameof(voucher.UpdatedAt));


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
                var journalBooks = journalBookRepository.Search(x => x.VoucherCode == entity.Code);

                foreach (var item in journalBooks)
                {
                    journalBookRepository.Remove(item);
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
            if (string.IsNullOrWhiteSpace(voucher.DebtAccountCode) || string.IsNullOrWhiteSpace(voucher.CreditAccountCode))
            {
                return;
            }

            journalBookRepository.Add(new JournalBook
            {
                VoucherCode = voucher.Code,
                VoucherTime = voucher.CreatedTime,
                VoucherType = voucher.Type,
                AccountCode = voucher.DebtAccountCode,
                CorrespondingAccountCode = voucher.CreditAccountCode,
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
                AccountCode = voucher.CreditAccountCode,
                CorrespondingAccountCode = voucher.DebtAccountCode,
                Note = voucher.Note,
                Credit = voucher.TotalAmount,
                PersonCode = voucher.PersonCode,
                CreatedAt = DateTime.Now
            });
        }
    }
}
