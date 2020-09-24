using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Products.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class ProductConfiguration : EntityTypeConfiguration<Product>
    {
        public ProductConfiguration()
        {
            HasKey(x => x.Id);
            HasIndex(x => x.Code).IsUnique();

            Property(x => x.Code).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.Title).HasMaxLength(100).IsRequired().IsUnicode();
            Property(x => x.Unit).HasMaxLength(50).IsOptional().IsUnicode();
            Property(x => x.SaleOff).IsRequired();
            Property(x => x.Discount).IsRequired();
            Property(x => x.Weight).IsRequired();
            Property(x => x.UnitPrice).IsRequired();
            Property(x => x.CategoryId).IsRequired();
            Property(x => x.CreatedAt);
            Property(x => x.CreatedBy);
            Property(x => x.UpdatedAt);
            Property(x => x.UpdatedBy);

            ToTable("Products", "Category");
        }
    }
}
