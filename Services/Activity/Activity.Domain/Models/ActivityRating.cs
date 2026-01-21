
namespace Activity.Domain.Models
{
    public class ActivityRating : Entity<ActivityRatingId>
    {
        public ActivityId ActivityId { get; private set; } = default!;
        public int UserId { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public float Rating { get; private set; } = default!;
        private ActivityRating() { }
        internal ActivityRating(ActivityId activityId, int userId, string description, float rating)
        {
            ArgumentNullException.ThrowIfNull(activityId);
            ArgumentNullException.ThrowIfNull(description);
            Id = ActivityRatingId.Of(Guid.NewGuid());
            ActivityId = activityId;
            UserId = userId;
            Description = description;
            Rating = rating;
        }

        internal ActivityRating(ActivityRatingId id, ActivityId activityId, int userId, string description, float rating)
        {
            ArgumentNullException.ThrowIfNull(activityId);
            ArgumentNullException.ThrowIfNull(userId);
            ArgumentNullException.ThrowIfNull(description);
            Id = id;
            ActivityId = activityId;
            UserId = userId;
            Description = description;
            Rating = rating;
        }

        public void SetId(ActivityRatingId id)
        {
            Id = id;
        }

    }
}
