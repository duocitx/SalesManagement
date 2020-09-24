using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace PriceLists.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class PriceListsConfiguration : EntityTypeConfiguration<PriceLists>
    {
        public PriceListsConfiguration()
        {
            HasKey(x => x.Id);
            HasIndex(x => x.Code).IsUnique();

            Property(x => x.Id);
            Property(x => x.Code).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.Title).HasMaxLength(255).IsRequired().IsUnicode();
            Property(x => x.Activated);

            Property(x => x.CreatedAt);
            Property(x => x.CreatedBy);
            Property(x => x.UpdatedAt);
            Property(x => x.UpdatedBy);

            ToTable("PriceLists", "Category");
        }
    }
}
