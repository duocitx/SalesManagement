using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Products.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class ProductCategoryConfiguration : EntityTypeConfiguration<ProductCategory>
    {
        public ProductCategoryConfiguration()
        {
            HasKey(x => x.Id);
            HasIndex(x => x.Title).IsUnique();

            Property(x => x.Title).HasMaxLength(100).IsRequired().IsUnicode();
            Property(x => x.CreatedAt);
            Property(x => x.CreatedBy);
            Property(x => x.UpdatedAt);
            Property(x => x.UpdatedBy);

            ToTable("ProductCategories", "Category");
        }
    }
}
