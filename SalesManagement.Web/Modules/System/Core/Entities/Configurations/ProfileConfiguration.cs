using DSoft.Data;
using SalesManagement.Web.Data;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Core.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class ProfileConfiguration : EntityTypeConfiguration<Profile>
    {
        public ProfileConfiguration()
        {
            HasKey(x => x.Id);

            Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.FirstName).HasMaxLength(100).IsRequired().IsUnicode();
            Property(x => x.LastName).HasMaxLength(100).IsRequired().IsUnicode();
            Property(x => x.Birthday);
            Property(x => x.Address).HasMaxLength(500);
            Property(x => x.Email).HasMaxLength(100);
            Property(x => x.Position).HasMaxLength(100);
            Property(x => x.Mobile).HasMaxLength(20);

            ToTable("Profiles", "System");
        }
    }
}
