using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace PriceLists.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class PriceListsItemConfiguration : EntityTypeConfiguration<PriceListsItem>
    {
        public PriceListsItemConfiguration()
        {
            HasKey(x => new { x.PriceListsCode, x.ProductCode });

            Property(x => x.PriceListsCode).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.ProductCode).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.SaleOff);
            Property(x => x.Discount);
            Property(x => x.UnitPrice);

            ToTable("PriceListsItems", "Category");
        }
    }
}
