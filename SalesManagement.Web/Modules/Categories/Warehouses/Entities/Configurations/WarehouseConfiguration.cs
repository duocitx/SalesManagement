using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Warehouses.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class WarehouseConfiguration : EntityTypeConfiguration<Warehouse>
    {
        public WarehouseConfiguration()
        {
            HasKey(x => x.Id);
            HasIndex(x => x.Code).IsUnique();

            Property(x => x.Id);

            Property(x => x.Code).HasMaxLength(20).IsRequired().IsUnicode(false);
            Property(x => x.Title).HasMaxLength(255).IsRequired().IsUnicode();

            Property(x => x.ProvinceId);
            Property(x => x.DistrictId);
            Property(x => x.WardId);
            Property(x => x.VillageId);
            Property(x => x.Street).HasMaxLength(100).IsOptional().IsUnicode();

            Property(x => x.CreatedAt);
            Property(x => x.CreatedBy);
            Property(x => x.UpdatedAt);
            Property(x => x.UpdatedBy);

            ToTable("Warehouses", "Category");
        }
    }
}
