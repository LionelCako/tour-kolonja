
namespace Activity.Domain.Models
{
    public class CompanyActivityProviding : Entity<CompanyActivityProvidingId>
    {
        public CompanyActivityId CompanyActivityId { get; private set; } = default!;
        public ActivityNecessityId ActivityNecessityId { get; private set; } = default!;
        public bool IsProvided { get; private set; } = false;

        private CompanyActivityProviding() { }
        
        internal CompanyActivityProviding(CompanyActivityId companyActivityId, ActivityNecessityId activityNecessityId, bool isProvided)
        {
            Id = CompanyActivityProvidingId.Of(Guid.NewGuid());
            CompanyActivityId = companyActivityId;
            ActivityNecessityId = activityNecessityId;
            IsProvided = isProvided;
        }

        public void SetId(CompanyActivityProvidingId id)
        {
            Id = id;
        }

    }
}
