

namespace Activity.Infrastructure.Data.Configurations
{
    public class ActivityConfiguration : IEntityTypeConfiguration<Activity.Domain.Models.Activity>
    {
        public void Configure(EntityTypeBuilder<Domain.Models.Activity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasConversion(
                activityId => activityId.Value,
                dbId => ActivityId.Of(dbId)
            );

            builder.HasMany(x => x.Necessities)
                .WithOne()
                .HasForeignKey(n => n.ActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Includes)
                .WithOne()
                .HasForeignKey(n => n.ActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Ratings)
                .WithOne()
                .HasForeignKey(n => n.ActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(ca => ca.LocationId).HasConversion(
                locationId => locationId != null ? locationId.Value : (Guid?)null,
                dbId => dbId != null ? LocationId.Of(dbId.Value) : null);

            builder.Property(builder => builder.ActivityStatus)
                .HasDefaultValue(ActivityStatus.Pending)
                .HasConversion(
                    status => status.ToString(),
                    dbStatus => (ActivityStatus)Enum.Parse(typeof(ActivityStatus), dbStatus));

            builder.Property(ca => ca.Title)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(ca => ca.Description)
                .IsRequired()
                .HasMaxLength(500);

        }
    }
}
