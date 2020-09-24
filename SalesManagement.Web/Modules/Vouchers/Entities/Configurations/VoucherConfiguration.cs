using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Vouchers.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class VoucherConfiguration : EntityTypeConfiguration<Voucher>
    {
        public VoucherConfiguration()
        {
            HasKey(x => x.Id);
            HasIndex(x => x.Code).IsUnique();

            Property(x => x.Id);
            Property(x => x.Code).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.Type);
            Property(x => x.PaymentType);
            Property(x => x.CreditAccountCode).HasMaxLength(50).IsOptional().IsUnicode(false);
            Property(x => x.DebtAccountCode).HasMaxLength(50).IsOptional().IsUnicode(false);

            Property(x => x.CreatedTime);
            Property(x => x.PersonCode).HasMaxLength(20).IsOptional().IsUnicode(false);
            Property(x => x.StaffCode).HasMaxLength(20).IsOptional().IsUnicode(false);
            Property(x => x.WarehouseCode).HasMaxLength(20).IsOptional().IsUnicode(false);
            Property(x => x.WarehouseCode2).HasMaxLength(20).IsOptional().IsUnicode(false);
            Property(x => x.UnitCost);
            Property(x => x.Note).HasMaxLength(500).IsOptional().IsUnicode();

            Property(x => x.TotalQuantity);
            Property(x => x.TotalWeight);
            Property(x => x.TotalPrice);
            Property(x => x.TotalCost);
            Property(x => x.TotalSaleOff);
            Property(x => x.TotalDiscount);
            Property(x => x.TotalAmount);

            Property(x => x.Approved);

            Property(x => x.CreatedAt);
            Property(x => x.CreatedBy);
            Property(x => x.UpdatedAt);
            Property(x => x.UpdatedBy);

            ToTable("Vouchers", "Warehouse");
        }
    }
}
