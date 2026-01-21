

namespace Activity.Infrastructure.Data.Configurations
{
    public class ActivityInculdeConfiguration : IEntityTypeConfiguration<ActivityInclude>
    {
        public void Configure(EntityTypeBuilder<ActivityInclude> builder)
        {
            builder.ToTable("ActivityIncludes");

            builder.HasKey(ai => ai.Id);

            builder.Property(ai => ai.Id).HasConversion(
                activtyIncudeId => activtyIncudeId.Value,
                dbId => ActivityIncludeId.Of(dbId)
            );

            builder.Property(an => an.ActivityId).HasConversion(
                activityId => activityId.Value,
                dbId => ActivityId.Of(dbId)
            );

            builder.Property(an => an.Title).IsRequired().HasMaxLength(50);
            builder.Property(an => an.Description).IsRequired().HasMaxLength(200);

            builder.HasIndex(ai => new { ai.ActivityId, ai.Title, ai.IsItenerary }).IsUnique();
        }
    }
}
