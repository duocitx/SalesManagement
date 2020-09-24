using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace Address.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class LocationConfiguration : EntityTypeConfiguration<Location>
    {
        public LocationConfiguration()
        {
            HasKey(x => x.Id);

            Property(x => x.Title).HasMaxLength(100).IsRequired().IsUnicode();
            Property(x => x.Type);
            Property(x => x.ProvinceId);
            Property(x => x.DistrictId);
            Property(x => x.WardId);
            Property(x => x.CreatedAt);
            Property(x => x.CreatedBy);
            Property(x => x.UpdatedAt);
            Property(x => x.UpdatedBy);

            ToTable("Locations", "Category");
        }
    }
}
