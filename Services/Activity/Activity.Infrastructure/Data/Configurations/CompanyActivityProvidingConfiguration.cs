
namespace Activity.Infrastructure.Data.Configurations
{
    public class CompanyActivityProvidingConfiguration : IEntityTypeConfiguration<CompanyActivityProviding>
    {
        public void Configure(EntityTypeBuilder<CompanyActivityProviding> builder)
        {
            builder.ToTable("CompanyActivityProvidings");

            builder.HasKey(cap => cap.Id);
            builder.Property(cap => cap.Id).HasConversion(
                id => id.Value,
                dbId => CompanyActivityProvidingId.Of(dbId));

            builder.Property(cap => cap.CompanyActivityId).HasConversion(
                companyActivityId => companyActivityId.Value,
                dbId => CompanyActivityId.Of(dbId));

            builder.Property(cap => cap.ActivityNecessityId).HasConversion(
                activityNecessityId => activityNecessityId.Value,
                dbId => ActivityNecessityId.Of(dbId));
        }
    }
}
