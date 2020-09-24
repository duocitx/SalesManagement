using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Core.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class GroupConfiguration : EntityTypeConfiguration<Group>
    {
        public GroupConfiguration()
        {
            HasKey(x => x.Id);
            HasIndex(x => x.Name).IsUnique();

            Property(x => x.Name).HasMaxLength(100).IsRequired().IsUnicode();
            Property(x => x.Roles).IsUnicode(false);
            Property(x => x.IsSystem);
            Property(x => x.CreatedAt);
            Property(x => x.CreatedBy);
            Property(x => x.UpdatedAt);
            Property(x => x.UpdatedBy);

            ToTable("Groups", "System");
        }
    }
}
