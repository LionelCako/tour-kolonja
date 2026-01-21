
using Activity.Domain.Events.Activities;

namespace Activity.Domain.Models
{
    public class Activity : Aggregate<ActivityId>
    {
        private readonly List<ActivityInclude> _includes = new();
        public IReadOnlyList<ActivityInclude> Includes => _includes.AsReadOnly();

        private readonly List<ActivityNecessity> _necessities = new();
        public IReadOnlyList<ActivityNecessity> Necessities => _necessities.AsReadOnly();

        private readonly List<ActivityRating> _ratings = new();
        public IReadOnlyList<ActivityRating> Ratings => _ratings.AsReadOnly();

        public LocationId? LocationId { get; private set; } = default!;
        public string? ActivityPhotoUrl { get; private set; } = default!;
        public string? ActivityPhotoPublicId { get; private set; } = default!;
        public string Title { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public decimal Price { get; private set; }
        public float? DurationInHours { get; private set; }
        public ActivityStatus ActivityStatus { get; private set; } = default!;
        public static Activity Create(ActivityId id, string title, string description, LocationId? locationId, decimal price, float? durationInHours, string? activityPhotoUrl = null, string? activityPhotoPublicId = null)
        {
            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(description);

            if (price < 0) throw new ArgumentOutOfRangeException(nameof(price), "Price must be >= 0");

            var activity = new Activity()
            {
                Id = id,
                Title = title,
                Description = description,
                Price = price,
                ActivityPhotoUrl = activityPhotoUrl,
                ActivityPhotoPublicId = activityPhotoPublicId,
                ActivityStatus = ActivityStatus.Pending,
                LocationId = locationId,
                DurationInHours = durationInHours
            };

            activity.AddDomainEvent(new ActivityCreatedEvent(activity));

            return activity;
        }

        public void SetId(ActivityId id)
        {
            Id = id;
        }
        public void ClearIncludes()
        {
            _includes.Clear();
        }

        public void ClearNecessities()
        {
            _necessities.Clear();
        }
        public void ClearRatings()
        {
            _necessities.Clear();
        }

        public Activity Update(Activity activity)
        {
            if(!string.IsNullOrWhiteSpace(activity.Title))
                Title = activity.Title;

            if(!string.IsNullOrWhiteSpace(activity.Description))
                Description = activity.Description;

            if(activity.LocationId != null)
                LocationId = activity.LocationId;
            if(activity.Price >= 0)
                Price = activity.Price;

            if(activity.DurationInHours != null && activity.DurationInHours > 0)
                DurationInHours = activity.DurationInHours;

            if (activity.ActivityPhotoUrl != null)
            {
                ActivityPhotoUrl = activity.ActivityPhotoUrl;
                ActivityPhotoPublicId = activity.ActivityPhotoPublicId;
            }

            AddDomainEvent(new ActivityUpdatedEvent(activity));
            return this;
        }

        public ActivityInclude AddInclude(string title, string description, ActivityId? activityId = null, ActivityIncludeId? activityIncludeId = null, bool isItenerary = true)
        {
            ArgumentException.ThrowIfNullOrEmpty(title);
            ArgumentException.ThrowIfNullOrEmpty(description);

            ActivityInclude include;
            if (activityIncludeId?.Value == Guid.Empty || activityIncludeId is null)
            {
                include = new ActivityInclude(activityId == null ? Id : activityId, title, description, isItenerary);
            }
            else
            {
                include = new ActivityInclude(activityIncludeId, activityId == null ? Id : activityId, title, description, isItenerary);
            }
            _includes.Add(include);
            return include;
        }

        public void RemoveInclude(ActivityIncludeId includeId)
        {
            var include = _includes.FirstOrDefault(i => i.Id == includeId);
            if (include != null)
                _includes.Remove(include);
        }

        public ActivityNecessity AddNecessity(string title, string description, ActivityId? activityId = null, ActivityNecessityId? activityNecessityId = null)
        {
            ArgumentException.ThrowIfNullOrEmpty(title);
            ArgumentException.ThrowIfNullOrEmpty(description);

            ActivityNecessity necessity;

            if (activityNecessityId?.Value == Guid.Empty || activityNecessityId is null)
            {
                necessity = new ActivityNecessity(activityId == null ? Id : activityId, title, description);
            }
            else
            {
                necessity = new ActivityNecessity(activityNecessityId, activityId == null ? Id : activityId, title, description);
            }

            _necessities.Add(necessity);
            return necessity;
        }

        public void RemoveNecessity(ActivityNecessityId necessityId)
        {
            var necessity = _necessities.FirstOrDefault(n => n.Id == necessityId);
            if (necessity != null)
                _necessities.Remove(necessity);
        }

        public ActivityRating AddRating(int userId, string description, float rating, ActivityId? activityId = null, ActivityRatingId? activityRatingId = null)
        {
            ArgumentException.ThrowIfNullOrEmpty(description);

            ActivityRating ratingModel;

            if (activityRatingId?.Value == Guid.Empty || activityRatingId is null)
            {
                ratingModel = new ActivityRating(activityId == null ? Id : activityId, userId, description, rating);
            }
            else
            {
                ratingModel = new ActivityRating(activityRatingId, activityId == null ? Id : activityId, userId, description, rating);
            }

            _ratings.Add(ratingModel);
            return ratingModel;
        }

        public void RemoveRating(ActivityRatingId ratingId)
        {
            var rating = _ratings.FirstOrDefault(n => n.Id == ratingId);
            if (rating != null)
                _ratings.Remove(rating);
        }

        public void ChangeStatus(ActivityStatus newStatus)
        {
            if (ActivityStatus == newStatus) return;

            ActivityStatus = newStatus;
            
            if(newStatus == ActivityStatus.Active)
                AddDomainEvent(new ActivityActiveEvent(this));
            else if(newStatus == ActivityStatus.Rejected)
                AddDomainEvent(new ActivityRejectedEvent(this));
            else if(newStatus == ActivityStatus.Inactive)
                AddDomainEvent(new ActivityInactiveEvent(this));
        }

        public void AssignIncludes(IEnumerable<ActivityInclude> includes)
        {
            _includes.Clear();
            _includes.AddRange(includes);
        }

        public void AssignNecessities(IEnumerable<ActivityNecessity> necessities)
        {
            _necessities.Clear();
            _necessities.AddRange(necessities);
        }

        public void AssignRatings(IEnumerable<ActivityRating> ratings)
        {
            _ratings.Clear();
            _ratings.AddRange(ratings);
        }
    }
}
