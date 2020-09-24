using Accounting.Entities;
using DSoft.Data;
using SalesManagement.Web.Data;
using System.Linq;

namespace Accounting.Services
{
    public class AccountService : BaseService<DataContext, Account, int>, IAccountService
    {
        public AccountService(IRepository<DataContext, Account, int> repository) : base(repository)
        {
        }

        public IQueryable<Account> GetBankAccounts()
        {
            return Search(x => x.ParentCode == "1121" && x.IsSystem == false);
        }

        public IQueryable<Account> GetCashAccounts()
        {
            return Search(x => x.ParentCode == "1111" && x.IsSystem == false);
        }
    }
}
