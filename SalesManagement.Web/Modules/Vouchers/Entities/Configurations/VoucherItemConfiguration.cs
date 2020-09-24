using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Vouchers.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class VoucherItemConfiguration : EntityTypeConfiguration<VoucherItem>
    {
        public VoucherItemConfiguration()
        {
            HasKey(x => new { x.VoucherCode, x.ProductCode, x.ImportUnitPrice });

            Property(x => x.VoucherCode).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.ProductCode).HasMaxLength(20).IsRequired().IsUnicode(false);

            Property(x => x.Quantity);
            Property(x => x.Weight);
            Property(x => x.ImportUnitPrice);
            Property(x => x.UnitPrice);
            Property(x => x.Price);
            Property(x => x.UnitSaleOff);
            Property(x => x.SaleOff);
            Property(x => x.Discount);
            Property(x => x.UnitDiscount);
            Property(x => x.Cost);
            Property(x => x.Amount);

            ToTable("VoucherItems", "Warehouse");
        }
    }
}
