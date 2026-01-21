

namespace Activity.Infrastructure.Data.Configurations
{
    public class CompanyTypeRelConfiguration : IEntityTypeConfiguration<CompanyTypeRel>
    {
        public void Configure(EntityTypeBuilder<CompanyTypeRel> builder)
        {
            builder.ToTable("CompanyTypeRels");

            builder.HasKey(lt => lt.Id);

            builder.Property(lt => lt.Id).HasConversion(
                companyTypeRelId => companyTypeRelId.Value,
                dbId => CompanyTypeRelId.Of(dbId));

            builder.Property(lt => lt.CompanyId).HasConversion(
                companyId => companyId.Value,
                dbId => CompanyId.Of(dbId));

            builder.Property(lt => lt.CompanyTypeId).HasConversion(
                companyTypeId => companyTypeId.Value,
                dbId => CompanyTypeId.Of(dbId));

            builder.HasIndex(r => new { r.CompanyId, r.CompanyTypeId }).IsUnique();
        }
    }
}
