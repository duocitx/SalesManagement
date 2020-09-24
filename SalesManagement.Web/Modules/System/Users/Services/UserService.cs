using Core.Entities;
using DSoft;
using DSoft.Data;
using DSoft.Web.Security;
using SalesManagement.Web.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace Users.Services
{
    public class UserService : BaseService<DataContext, User, int>, IUserService
    {
        [Inject]
        protected IManagerRepository<Profile, int> profileRepository;
        [Inject]
        protected IManagerRepository<UsersInGroups> userInGroupRepository;
        [Inject]
        protected IManagerRepository<Group, int> groupRepository;
        [Inject]
        protected IPasswordHasher passwordHasher;

        public UserService(IRepository<DataContext, User, int> repository) : base(repository)
        {
        }

        public async Task AddOrUpdate(User user, Profile profile, IEnumerable<Group> groups, CancellationToken cancellationToken)
        {
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                if (user.Id > 0)
                {
                    var userInGroups = userInGroupRepository.Search(x => x.UserId == user.Id);
                    foreach (var userInGroup in userInGroups)
                    {
                        userInGroupRepository.Remove(userInGroup);
                    }
                    await userInGroupRepository.Save(cancellationToken);
                }
                else
                {
                    user.Password = passwordHasher.Hash(user.Password);
                }

                await Repository.AddOrUpdate(cancellationToken, user,
                    nameof(user.UserName),
                    nameof(user.Activated),
                    nameof(user.UpdatedAt),
                    nameof(user.UpdatedBy));

                await Repository.Save(cancellationToken);

                profile.Id = user.Id;

                await profileRepository.AddOrUpdate(cancellationToken, profile,
                    nameof(profile.FirstName),
                    nameof(profile.LastName),
                    nameof(profile.Birthday),
                    nameof(profile.Address),
                    nameof(profile.Position),
                    nameof(profile.Email),
                    nameof(profile.Mobile));

                await profileRepository.Save(cancellationToken);

                foreach (var group in groups)
                {
                    userInGroupRepository.Add(new UsersInGroups
                    {
                        UserId = user.Id,
                        GroupId = group.Id
                    });
                }

                await userInGroupRepository.Save(cancellationToken);

                transactionScope.Complete();
            }
        }

        public override async Task Remove(int id, CancellationToken cancellationToken = default)
        {
            var user = await Single(id);
            if (user != null)
            {
                await Remove(user, cancellationToken);
            }
        }

        public override async Task Remove(User entity, CancellationToken cancellationToken = default)
        {
            using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                profileRepository.Remove(entity.Id);
                Repository.Remove(entity);
                await profileRepository.Save(cancellationToken);
                await Repository.Save(cancellationToken);
                transactionScope.Complete();
            }
        }

        public IQueryable<Group> GetGroups(int id = 0)
        {
            if (id == 0)
            {
                return groupRepository.Search(x => x.IsSystem == false);
            }
            var groupIndices = userInGroupRepository.Search(x => x.UserId == id).Select(x => x.GroupId);
            return groupRepository.Search(x => groupIndices.Contains(x.Id));
        }

        public Task<Profile> GetProfile(int id, CancellationToken cancellationToken)
        {
            return profileRepository.Single(id, cancellationToken);
        }

        public async Task ChangePassword(int id, string currentPassword, string newPassword, CancellationToken cancellationToken)
        {
            var user = await Single(id);
            if (user == null)
            {
                throw new ApplicationException("User was not found.");
            }
            if (!passwordHasher.VerifyHashedPassword(user.Password, currentPassword))
            {
                throw new ApplicationException("Current password is incorrect.");
            }
            user.Password = passwordHasher.Hash(newPassword);
            Repository.Update(user, nameof(user.Password));
            await Repository.Save(cancellationToken);
        }

        public async Task ResetPassword(int id, string newPassword, CancellationToken cancellationToken)
        {
            var user = await Single(id);
            if (user == null)
            {
                throw new ApplicationException("User was not found.");
            }
            user.Password = passwordHasher.Hash(newPassword);
            Repository.Update(user, nameof(user.Password));
            await Repository.Save(cancellationToken);
        }
    }
}
