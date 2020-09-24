using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Core.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class UsersInGroupsConfiguration : EntityTypeConfiguration<UsersInGroups>
    {
        public UsersInGroupsConfiguration()
        {
            HasKey(x => new { x.UserId, x.GroupId });

            Property(x => x.UserId);
            Property(x => x.GroupId);

            ToTable("UsersInGroups", "System");
        }
    }
}
