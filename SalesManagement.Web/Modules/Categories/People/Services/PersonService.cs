using DSoft.Data;
using People.Entities;
using SalesManagement.Web.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace People.Services
{
    public class PersonService : BaseService<DataContext, Person, int>, IPersonService
    {
        public PersonService(IRepository<DataContext, Person, int> repository) : base(repository)
        {
        }

        public string GenerateCode(string prefix)
        {
            var lastIndex = Entities.Where(x => x.Code.StartsWith(prefix))
                .OrderByDescending(x => x.Code)
                .FirstOrDefault();
            if (lastIndex == default(Person))
            {
                return $"{prefix}00001";
            }
            int index = int.Parse(lastIndex.Code.Replace(prefix, string.Empty)) + 1;
            return $"{prefix}{index:D5}";
        }

        public Person GetSaleStaff(int parentId)
        {
            return Entities.Where(x => x.ParentId == parentId).FirstOrDefault();
        }

        public async Task RemoveSaleStaff(int parentId, CancellationToken cancellationToken)
        {
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var people = Entities.Where(x => x.ParentId == parentId);
                foreach (var person in people)
                {
                    await Remove(person, cancellationToken);
                }
                await Context.SaveChangesAsync(cancellationToken);
                transaction.Complete();
            }
        }
    }
}
