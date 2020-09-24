using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Journal.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class JournalBookConfiguration : EntityTypeConfiguration<JournalBook>
    {
        public JournalBookConfiguration()
        {
            HasKey(x => x.Id);

            Property(x => x.Id);
            Property(x => x.VoucherCode).HasMaxLength(20).IsOptional().IsUnicode(false);
            Property(x => x.VoucherTime);
            Property(x => x.VoucherType);
            Property(x => x.AccountCode).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.CorrespondingAccountCode).HasMaxLength(20).IsOptional().IsUnicode(false);
            Property(x => x.PersonCode).HasMaxLength(20).IsOptional().IsUnicode(false);
            Property(x => x.WarehouseCode).HasMaxLength(20).IsOptional().IsUnicode(false);
            Property(x => x.Note).HasMaxLength(500).IsOptional().IsUnicode();
            Property(x => x.Credit);
            Property(x => x.Debt);

            Property(x => x.CreatedAt);

            ToTable("JournalBook", "Accounting");
        }
    }
}
