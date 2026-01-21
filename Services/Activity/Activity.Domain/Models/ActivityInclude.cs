

namespace Activity.Domain.Models
{
    public class ActivityInclude : Entity<ActivityIncludeId>
    {
        public ActivityId ActivityId { get; private set; } = default!;
        public string Title { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public bool IsItenerary { get; private set; } = true;

        private ActivityInclude() { }
        internal ActivityInclude(ActivityId activityId, string title, string description, bool isItenerary)
        {
            ArgumentNullException.ThrowIfNull(activityId);
            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(description);
            Id = ActivityIncludeId.Of(Guid.NewGuid());
            ActivityId = activityId;
            Title = title;
            Description = description;
            IsItenerary = isItenerary;
        }

        internal ActivityInclude(ActivityIncludeId id, ActivityId activityId, string title, string description, bool isItenerary)
        {
            ArgumentNullException.ThrowIfNull(activityId);
            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(description);
            Id = id;
            ActivityId = activityId;
            Title = title;
            Description = description;
            IsItenerary = isItenerary;
        }
    }
}
