using DSoft.Data;
using Journal.Entities;
using SalesManagement.Web.Data;

namespace Journal.Services
{
    public class JournalBookService : BaseService<DataContext, JournalBook, int>, IJournalBookService
    {
        public JournalBookService(IRepository<DataContext, JournalBook, int> repository) : base(repository)
        {
        }
    }
}
