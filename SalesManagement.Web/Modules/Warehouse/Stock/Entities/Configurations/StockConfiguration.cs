using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Stock.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class StockConfiguration : EntityTypeConfiguration<Stock>
    {
        public StockConfiguration()
        {
            HasKey(x => x.Id);

            Property(x => x.Id);

            Property(x => x.VoucherCode).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.WarehouseCode).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.ProductCode).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.Type);
            Property(x => x.Quantity);
            Property(x => x.ImportUnitPrice);
            Property(x => x.UnitPrice);
            Property(x => x.Amount);

            Property(x => x.CreatedAt);

            ToTable("Stock", "Warehouse");
        }
    }
}
