
namespace Activity.Infrastructure.Extensions
{
    public static class InitialData
    {
        public static List<LocationType> LocationTypes = new()
        {
            LocationType.Create(LocationTypeId.Of(Guid.NewGuid()),"City Center", "Central area of the city"),
            LocationType.Create(LocationTypeId.Of(Guid.NewGuid()),"Beach", "Coastal area for leisure"),
            LocationType.Create(LocationTypeId.Of(Guid.NewGuid()),"Mountain", "High altitude outdoor locations")
        };

        public static List<Location> Locations = new()
        {
            Location.Create(LocationId.Of(Guid.NewGuid()), "Central Park", 40.785091m, 63.968285m, LocationTypes[0].Id),
            Location.Create(LocationId.Of(Guid.NewGuid()), "Sunny Beach", 42.6950m, 27.7100m, LocationTypes[1].Id),
            Location.Create(LocationId.Of(Guid.NewGuid()), "Rocky Mountain", 39.7392m, 44.9903m, LocationTypes[2].Id),
        };

        public static List<Domain.Models.Activity> Activities = new()
        {
            Domain.Models.Activity.Create(ActivityId.Of(Guid.NewGuid()), "City Walking Tour", "Explore the city center on foot", Locations[0].Id, 49.99m, 0),
            Domain.Models.Activity.Create(ActivityId.Of(Guid.NewGuid()), "Beach Volleyball", "Fun and competitive beach volleyball", Locations[1].Id, 19.99m, 2),
            Domain.Models.Activity.Create(ActivityId.Of(Guid.NewGuid()), "Mountain Hiking", "Guided hiking tour in the mountains", Locations[2].Id, 59.99m, 1.5f),
        };

        public static List<ActivityNecessity> FillNecessities()
        {
            foreach (var activity in Activities)
            {
                activity.AddNecessity("Water Bottle", "Bring your own water bottle");
                activity.AddNecessity("Sunscreen", "Protect yourself from the sun");
            }

            return Activities.SelectMany(a => a.Necessities).ToList();
        }

        public static List<ActivityInclude> FillIncludes()
        {
            foreach (var activity in Activities)
            {
                activity.AddInclude("Guide", "Professional guide included");
                activity.AddInclude("Snacks", "Light snacks provided");
            }

            return Activities.SelectMany(a => a.Includes).ToList();
        }

        public static List<CompanyType> CompanyTypes = new()
        {
            CompanyType.Create(CompanyTypeId.Of(Guid.NewGuid()), "Tour Operator", "Companies organizing tours"),
            CompanyType.Create(CompanyTypeId.Of(Guid.NewGuid()), "Adventure", "Adventure-based companies"),
        };

        public static List<Company> Companies = new()
        {
            Company.Create(CompanyId.Of(Guid.NewGuid()), "Alpha Tours", "Leading city tours", "logo", contactEmail: "contact@alphatours.com"),
            Company.Create(CompanyId.Of(Guid.NewGuid()), "Beach Fun Co", "Beach and leisure activities", "logo", contactEmail: "hello@beachfun.com"),
        };

        public static List<CompanyTypeRel> FillCompanyTypes()
        {
            var rels = new List<CompanyTypeRel>();
            rels.Add(Companies[0].AddCompanyType(CompanyTypes[0].Id));
            rels.Add(Companies[1].AddCompanyType(CompanyTypes[1].Id));
            return rels;
        }

        public static List<CompanyActivity> FillCompanyActivities()
        {
            var companyActivities = new List<CompanyActivity>();
            companyActivities.Add(Companies[0].AddCompanyActivity(Activities[0].Id, "City Walking Tour - Alpha", "Private tour for Alpha Tours customers", Locations[0].Id, 2.5f));
            companyActivities.Add(Companies[1].AddCompanyActivity(Activities[1].Id, "Beach Volleyball Fun", "Organized by Beach Fun Co", Locations[1].Id, 1.5f));
            return companyActivities;
        }

        public static void SeedAll()
        {
            FillNecessities();
            FillIncludes();
            FillCompanyTypes();
            FillCompanyActivities();
        }
    }
}