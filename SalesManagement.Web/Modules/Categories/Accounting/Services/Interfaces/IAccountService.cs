using Accounting.Entities;
using DSoft.Data;
using System.Linq;

namespace Accounting.Services
{
    public interface IAccountService : IService<Account, int>
    {
        IQueryable<Account> GetBankAccounts();
        IQueryable<Account> GetCashAccounts();
    }
}
