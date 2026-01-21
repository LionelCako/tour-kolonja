

namespace Activity.Infrastructure.Data.Configurations
{
    public class ActivityNecessityConfiguration : IEntityTypeConfiguration<ActivityNecessity>
    {
        public void Configure(EntityTypeBuilder<ActivityNecessity> builder)
        {
            builder.ToTable("ActivityNecessities");

            builder.HasKey(an => an.Id);
            builder.Property(an => an.Id).HasConversion(
                activityNecessityId => activityNecessityId.Value,
                dbId => ActivityNecessityId.Of(dbId)
            );

            builder.Property(an => an.ActivityId).HasConversion(
                activityId => activityId.Value,
                dbId => ActivityId.Of(dbId)
            );

            builder.Property(an => an.Title).IsRequired().HasMaxLength(50);
            builder.Property(an => an.Description).IsRequired().HasMaxLength(200);

            builder.HasIndex(ai => new { ai.ActivityId, ai.Title }).IsUnique();
        }
    }
}
