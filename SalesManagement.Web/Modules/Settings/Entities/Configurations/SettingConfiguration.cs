using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Settings.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class SettingConfiguration : EntityTypeConfiguration<Setting>
    {
        public SettingConfiguration()
        {
            HasKey(x => x.Key);

            Property(x => x.Key).HasMaxLength(50).IsUnicode(false).IsRequired();
            Property(x => x.Value).IsUnicode(true).IsOptional();

            ToTable("Settings", "System");
        }
    }
}
