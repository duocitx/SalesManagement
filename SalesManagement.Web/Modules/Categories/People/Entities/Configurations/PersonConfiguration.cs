using DSoft.Data;
using SalesManagement.Web.Data;
using System.Data.Entity.ModelConfiguration;

namespace People.Entities.Configurations
{
    [DatabaseContext(Type = typeof(DataContext))]
    public class PersonConfiguration : EntityTypeConfiguration<Person>
    {
        public PersonConfiguration()
        {
            HasKey(x => x.Id);
            HasIndex(x => x.Code).IsUnique();

            Property(x => x.Id);
            Property(x => x.Type);

            Property(x => x.Code).HasMaxLength(20).IsOptional().IsUnicode(false);
            Property(x => x.FirstName).HasMaxLength(100).IsOptional().IsUnicode();
            Property(x => x.LastName).HasMaxLength(100).IsOptional().IsUnicode();
            Property(x => x.FullName).HasMaxLength(255).IsRequired().IsUnicode();
            Property(x => x.Position).HasMaxLength(100).IsOptional().IsUnicode();
            Property(x => x.Mobile).HasMaxLength(20).IsOptional().IsUnicode(false);

            Property(x => x.ProvinceId);
            Property(x => x.DistrictId);
            Property(x => x.WardId);
            Property(x => x.VillageId);
            Property(x => x.Street).HasMaxLength(100).IsOptional().IsUnicode();

            Property(x => x.ParentId);
            Property(x => x.PriceListsCode).HasMaxLength(20).IsOptional().IsUnicode(false);

            Property(x => x.CreatedAt);
            Property(x => x.CreatedBy);
            Property(x => x.UpdatedAt);
            Property(x => x.UpdatedBy);

            ToTable("People", "Category");
        }
    }
}
