using Core.Entities;
using DSoft.Data;
using SalesManagement.Web.Data;

namespace Core.Services
{
    public class GroupService : BaseService<DataContext, Group, int>, IGroupService
    {
        public GroupService(IRepository<DataContext, Group, int> repository) : base(repository)
        {
        }
    }
}
