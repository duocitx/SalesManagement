using Core.Entities;
using DSoft.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Users.Services
{
    public interface IUserService : IService<User, int>
    {
        Task AddOrUpdate(User user, Profile profile, IEnumerable<Group> groups, CancellationToken cancellationToken);
        IQueryable<Group> GetGroups(int id = 0);
        Task<Profile> GetProfile(int id, CancellationToken cancellationToken);
        Task ResetPassword(int id, string newPassword, CancellationToken cancellationToken);
        Task ChangePassword(int id, string currentPassword, string newPassword, CancellationToken cancellationToken);
    }
}
