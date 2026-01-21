
namespace Activity.Domain.Models
{
    public class ActivityNecessity : Entity<ActivityNecessityId>
    {
        public ActivityId ActivityId { get; private set; } = default!;
        public string Title { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        private ActivityNecessity() { }
        internal ActivityNecessity(ActivityId activityId, string title, string description)
        {
            ArgumentNullException.ThrowIfNull(activityId);
            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(description);
            Id = ActivityNecessityId.Of(Guid.NewGuid());
            ActivityId = activityId;
            Title = title;
            Description = description;
        }

        internal ActivityNecessity(ActivityNecessityId id, ActivityId activityId, string title, string description)
        {
            ArgumentNullException.ThrowIfNull(activityId);
            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(description);
            Id = id;
            ActivityId = activityId;
            Title = title;
            Description = description;
        }

        public void SetId(ActivityNecessityId id)
        {
            Id = id;
        }

    }
}
