
namespace Activity.Infrastructure.Data.Configurations
{
    public class CompanyTypeConfiguration : IEntityTypeConfiguration<CompanyType>
    {
        public void Configure(EntityTypeBuilder<CompanyType> builder)
        {
            builder.HasKey(ct => ct.Id);
            builder.Property(ct => ct.Id).HasConversion(
                companyTypeId => companyTypeId.Value,
                dbId => CompanyTypeId.Of(dbId));

            builder.Property(ct => ct.Title).IsRequired().HasMaxLength(50);

            builder.Property(ct => ct.Description).IsRequired().HasMaxLength(100);


        }
    }
}
