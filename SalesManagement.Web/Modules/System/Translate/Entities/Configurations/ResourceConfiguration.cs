using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Translate.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class ResourceConfiguration : EntityTypeConfiguration<Resource>
    {
        public ResourceConfiguration()
        {
            HasKey(x => new { x.Culture, x.Name });

            Property(x => x.Culture).HasMaxLength(5).IsRequired().IsUnicode(false);
            Property(x => x.Name).HasMaxLength(255).IsRequired().IsUnicode();
            Property(x => x.Value).IsRequired().IsUnicode();

            ToTable("Resources");
        }
    }
}
