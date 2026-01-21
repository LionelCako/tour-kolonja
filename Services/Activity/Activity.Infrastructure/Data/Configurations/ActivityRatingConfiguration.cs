

namespace Activity.Infrastructure.Data.Configurations
{
    public class ActivityRatingConfiguration : IEntityTypeConfiguration<ActivityRating>
    {
        public void Configure(EntityTypeBuilder<ActivityRating> builder)
        {
            builder.ToTable("ActivityRatings");

            builder.HasKey(an => an.Id);
            builder.Property(an => an.Id).HasConversion(
                activityRatingId => activityRatingId.Value,
                dbId => ActivityRatingId.Of(dbId)
            );

            builder.Property(an => an.ActivityId).HasConversion(
                activityId => activityId.Value,
                dbId => ActivityId.Of(dbId)
            );

            builder.Property(an => an.Description).IsRequired().HasMaxLength(400);

            builder.HasIndex(ai => new { ai.UserId, ai.ActivityId }).IsUnique();
        }
    }
}
