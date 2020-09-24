using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Core.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class UserConfiguration : EntityTypeConfiguration<User>
    {
        public UserConfiguration()
        {
            HasKey(x => x.Id);
            HasIndex(x => x.UserName).IsUnique();

            Property(x => x.UserName).HasMaxLength(20).IsRequired().IsUnicode();
            Property(x => x.Password).HasMaxLength(128).IsRequired();
            Property(x => x.Activated);
            Property(x => x.CreatedAt);
            Property(x => x.CreatedBy);
            Property(x => x.UpdatedAt);
            Property(x => x.UpdatedBy);

            ToTable("Users", "System");
        }
    }
}
