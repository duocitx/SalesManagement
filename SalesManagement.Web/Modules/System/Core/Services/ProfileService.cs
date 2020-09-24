using Core.Entities;
using DSoft.Data;
using SalesManagement.Web.Data;

namespace Core.Services
{
    public class ProfileService : BaseService<DataContext, Profile, int>, IProfileService
    {
        public ProfileService(IRepository<DataContext, Profile, int> repository) : base(repository)
        {
        }
    }
}
