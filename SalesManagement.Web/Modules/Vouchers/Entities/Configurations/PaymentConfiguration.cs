using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Vouchers.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class PaymentConfiguration : EntityTypeConfiguration<Payment>
    {
        public PaymentConfiguration()
        {
            HasKey(x => x.Id);

            Property(x => x.Id);
            Property(x => x.VoucherCode).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.VoucherTime);
            Property(x => x.Type);

            Property(x => x.PersonCode).HasMaxLength(20).IsOptional().IsUnicode(false);

            Property(x => x.Total);
            Property(x => x.Payed);

            Property(x => x.CreatedAt);

            Ignore(x => x.Remain);
            ToTable("Payments", "Accounting");
        }
    }
}
