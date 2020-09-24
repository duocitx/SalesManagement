using Core.Entities;
using DSoft;
using DSoft.Data;
using DSoft.Web.Security;
using SalesManagement.Web.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Services
{
    public class UserService : BaseService<DataContext, User, int>, IUserService
    {
        [Inject]
        protected IManagerRepository<Profile, int> profileRepository;
        [Inject]
        protected IManagerRepository<Group, int> groupRepository;

        public UserService(IRepository<DataContext, User, int> repository) : base(repository)
        {
        }

        [Inject]
        protected IManagerRepository<UsersInGroups> UsersInGroupsRepository { get; set; }

        public User Find(string account)
        {
            return Repository.Entities.Where(x => x.UserName == account).FirstOrDefault();
        }

        public async Task<UserData> GetUserData(int id, string token)
        {
            var user = Repository.Entities.Where(x => x.Id == id && x.Password == token).FirstOrDefault();
            if (user == null)
            {
                return new UserData();
            }
            var profile = await profileRepository.Single(id);
            var uig = UsersInGroupsRepository.Search(g => g.UserId == id);
            var groups = groupRepository.Entities.Where(g => uig.Any(u => u.GroupId == g.Id)).ToList();

            return new UserData
            {
                Id = profile.Id,
                Token = user.Password,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                Name = user.UserName,
                Groups = groups.Select(g => g.Name).ToArray(),
                Roles = groups.SelectMany(g => SplitString(g.Roles)).ToArray(),
                Position = profile.Position
            };
        }

        internal static string[] SplitString(string original)
        {
            if (string.IsNullOrWhiteSpace(original))
            {
                return new string[0];
            }

            var split = from piece in original.Split(',')
                        let trimmed = piece.Trim()
                        where !string.IsNullOrEmpty(trimmed)
                        select trimmed;
            return split.ToArray();
        }
    }
}
