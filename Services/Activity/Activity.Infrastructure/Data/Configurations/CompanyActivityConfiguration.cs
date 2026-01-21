
namespace Activity.Infrastructure.Data.Configurations
{
    public class CompanyActivityConfiguration : IEntityTypeConfiguration<CompanyActivity>
    {
        public void Configure(EntityTypeBuilder<CompanyActivity> builder)
        {
            builder.HasKey(ca => ca.Id);
            builder.Property(ca => ca.Id).HasConversion(
                companyActivityId => companyActivityId.Value,
                dbId => CompanyActivityId.Of(dbId));

            builder.Property(ca => ca.CompanyId).HasConversion(
                companyId => companyId.Value,
                dbId => CompanyId.Of(dbId));

            builder.Property(ca => ca.ActivityId).HasConversion(
                activityId => activityId.Value,
                dbId => ActivityId.Of(dbId));

            builder.Property(ca => ca.LocationId).HasConversion(
                locationId => locationId != null ? locationId.Value : (Guid?)null,
                dbId => dbId != null ? LocationId.Of(dbId.Value) : null);

            builder.Property(builder => builder.ActivityStatus)
                .HasDefaultValue(ActivityStatus.Pending)
                .HasConversion(
                    status => status.ToString(),
                    dbStatus => (ActivityStatus)Enum.Parse(typeof(ActivityStatus), dbStatus));

            builder.Property(ca => ca.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(ca => ca.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasMany(ca => ca.CompanyActivityProvidings)
                .WithOne()
                .HasForeignKey(cap => cap.CompanyActivityId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
