using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Accounting.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class AccountConfiguration : EntityTypeConfiguration<Account>
    {
        public AccountConfiguration()
        {
            HasKey(x => x.Id);
            HasIndex(x => x.Code).IsUnique();

            Property(x => x.Id);
            Property(x => x.Code).HasMaxLength(50).IsRequired().IsUnicode(false);
            Property(x => x.Title).HasMaxLength(255).IsRequired().IsUnicode();
            Property(x => x.ParentCode).HasMaxLength(50).IsOptional().IsUnicode(false);
            Property(x => x.WarehouseCode).HasMaxLength(20).IsOptional().IsUnicode(false);
            Property(x => x.IsSystem);

            Property(x => x.CreatedAt);
            Property(x => x.CreatedBy);
            Property(x => x.UpdatedAt);
            Property(x => x.UpdatedBy);

            ToTable("Accounts", "Accounting");
        }
    }
}
