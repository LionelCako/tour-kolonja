
using Activity.Domain.Events.Companies;

namespace Activity.Domain.Models
{
    public class Company : Aggregate<CompanyId>
    {
        private readonly List<CompanyTypeRel> _companyTypes = new();
        public IReadOnlyList<CompanyTypeRel> CompanyTypes => _companyTypes.AsReadOnly();
        private readonly List<CompanyActivity> _companyActivities = new();
        public IReadOnlyList<CompanyActivity> CompanyActivities => _companyActivities.AsReadOnly();
        public string Name { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public string Logo { get; private set; } = default!;
        public string ContactEmail { get; private set; } = string.Empty;
        public string ContactPhone { get; private set; } = string.Empty;
        public string ContactWebsite { get; private set; } = string.Empty;

        public static Company Create(CompanyId id, string name, string description, string logo, string contactEmail = "", string contactPhone = "", string contactWebsite = "")
        {
            ArgumentNullException.ThrowIfNull(name);
            ArgumentNullException.ThrowIfNull(description);
            var company = new Company()
            {
                Id = id,
                Name = name,
                Description = description,
                Logo = logo,
                ContactEmail = contactEmail,
                ContactPhone = contactPhone,
                ContactWebsite = contactWebsite
            };

            company.AddDomainEvent(new CompanyCreatedEvent(company));

            return company;
        }

        public void UpdateCompany(string name, string description, string contactEmail, string contactPhone, string contactWebsite, string logo)
        {
            if(!string.IsNullOrWhiteSpace(name))
                Name = name;
            if(!string.IsNullOrWhiteSpace(description))
                Description = description;
            if(!string.IsNullOrWhiteSpace(contactEmail))
                ContactEmail = contactEmail;
            if(!string.IsNullOrWhiteSpace(contactPhone))
                ContactPhone = contactPhone;
            if(!string.IsNullOrWhiteSpace(contactWebsite))
                ContactWebsite = contactWebsite;
            if(!string.IsNullOrWhiteSpace(logo))
                Logo = logo;

            AddDomainEvent(new CompanyUpdatedEvent(this));
        }

        public CompanyTypeRel AddCompanyType(CompanyTypeId companyTypeId)
        {
            if (_companyTypes.Any(ct => ct.CompanyTypeId == companyTypeId))
                throw new InvalidOperationException($"CompanyType {companyTypeId} already defined.");
            
            var companyTypeRel = new CompanyTypeRel(Id, companyTypeId);
            _companyTypes.Add(companyTypeRel);
            
            return companyTypeRel;
        }

        public void RemoveCompanyType(CompanyTypeId companyTypeId)
        {
            var companyType = _companyTypes.FirstOrDefault(ct => ct.CompanyTypeId == companyTypeId);
            if (companyType != null)
                _companyTypes.Remove(companyType);
        }

        public CompanyActivity AddCompanyActivity(ActivityId activityId, string name, string description, LocationId? locationId = null, float? durationInHours = null)
        {
            if (_companyActivities.Any(ca => ca.ActivityId == activityId))
                throw new InvalidOperationException($"Activity {activityId} already registered for this company.");

            var activity = new CompanyActivity(Id, activityId, name, description, locationId, durationInHours);
            _companyActivities.Add(activity);

            return activity;
        }

        public void RemoveCompanyActivity(CompanyActivityId companyActivityId)
        {
            if (companyActivityId is null)
                throw new ArgumentNullException(nameof(companyActivityId));

            var companyActivity = _companyActivities.FirstOrDefault(ca => ca.Id == companyActivityId);
            if (companyActivity != null)
                _companyActivities.Remove(companyActivity);
        }

        public void SetId(CompanyId id)
        {
            Id = id;
        }

    }
}
