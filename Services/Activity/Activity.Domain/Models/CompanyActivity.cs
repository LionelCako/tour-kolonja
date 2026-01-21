
namespace Activity.Domain.Models
{
    public class CompanyActivity : Entity<CompanyActivityId>
    {
        private readonly List<CompanyActivityProviding> _providings = new();
        public IReadOnlyList<CompanyActivityProviding> CompanyActivityProvidings => _providings.AsReadOnly();
        public CompanyId CompanyId { get; private set; } = default!;
        public ActivityId ActivityId { get; private set; } = default!;
        public LocationId? LocationId { get; private set; }
        public float? DurationInHours { get; private set; }
        public string Name { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public ActivityStatus ActivityStatus { get; private set; } = default!;

        private CompanyActivity() { }

        internal CompanyActivity(CompanyId companyId, ActivityId activityId, string name, string description, LocationId? locationId, float? durationInHours)
        {
            ArgumentNullException.ThrowIfNull(companyId);
            ArgumentNullException.ThrowIfNull(activityId);
            ArgumentNullException.ThrowIfNull(name);
            ArgumentNullException.ThrowIfNull(description);

            Id = CompanyActivityId.Of(Guid.NewGuid());
            CompanyId = companyId;
            ActivityId = activityId;
            Name = name;
            Description = description;
            LocationId = locationId;
            ActivityStatus = ActivityStatus.Pending;
            DurationInHours = durationInHours;
        }

        public CompanyActivityProviding AddProviding(ActivityNecessityId necessityId, bool isProvided)
        {
            if (_providings.Any(p => p.ActivityNecessityId == necessityId))
                throw new InvalidOperationException($"Necessity {necessityId} already defined.");

            var providing = new CompanyActivityProviding(Id, necessityId, isProvided);
            _providings.Add(providing);

            return providing;
        }

        public void RemoveProviding(ActivityNecessityId necessityId)
        {
            var providing = _providings.FirstOrDefault(p => p.ActivityNecessityId == necessityId);
            if (providing != null) _providings.Remove(providing);
        }

        public void ChangeStatus(ActivityStatus newStatus)
        {
            if (ActivityStatus == newStatus) 
                return;

            ActivityStatus = newStatus;
        }

        public void UpdateCompanyActivity(string? name, string? description, LocationId? locationId, float? durationInHours)
        {
            if(!string.IsNullOrWhiteSpace(name))
                Name = name;

            if(!string.IsNullOrWhiteSpace(description))
                Description = description;

            if(locationId != null)
                LocationId = locationId;

            if(durationInHours != null)
                DurationInHours = durationInHours;
        }

        public void SetId(CompanyActivityId id)
        {
            Id = id;
        }

    }
}
