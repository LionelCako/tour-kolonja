
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Activity.Infrastructure.Data;

namespace Activity.Infrastructure.Extensions
{
    public static class DatabaseExtensions
    {
        public static async Task InitialiseDatabaseAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            context.Database.MigrateAsync().GetAwaiter().GetResult();

            await SeedAsync(context);
        }

        private static async Task SeedAsync(ApplicationDbContext context)
        {
            // Activity seed
            await SeedActivityDataAsync(context);
        }

        private static async Task SeedActivityDataAsync(ApplicationDbContext context)
        {
            // Location Types
            if (!await context.LocationTypes.AnyAsync())
            {
                await context.LocationTypes.AddRangeAsync(InitialData.LocationTypes);
                await context.SaveChangesAsync();
            }

            // Locations
            if (!await context.Locations.AnyAsync())
            {
                await context.Locations.AddRangeAsync(InitialData.Locations);
                await context.SaveChangesAsync();
            }

            // Activities
            if (!await context.Activities.AnyAsync())
            {
                await context.Activities.AddRangeAsync(InitialData.Activities);
                await context.SaveChangesAsync();
            }

            // Activity Necessities
            var necessities = InitialData.FillNecessities();
            if (necessities.Any() && !await context.ActivityNecessities.AnyAsync())
            {
                await context.ActivityNecessities.AddRangeAsync(necessities);
                await context.SaveChangesAsync();
            }

            // Activity Includes
            var includes = InitialData.FillIncludes();
            if (includes.Any() && !await context.ActivityIncludes.AnyAsync())
            {
                await context.ActivityIncludes.AddRangeAsync(includes);
                await context.SaveChangesAsync();
            }

            // Company Types
            if (!await context.CompanyTypes.AnyAsync())
            {
                await context.CompanyTypes.AddRangeAsync(InitialData.CompanyTypes);
                await context.SaveChangesAsync();
            }

            // Companies
            if (!await context.Companies.AnyAsync())
            {
                await context.Companies.AddRangeAsync(InitialData.Companies);
                await context.SaveChangesAsync();
            }

            // Company Type Relations
            var companyTypeRels = InitialData.FillCompanyTypes();
            if (companyTypeRels.Any() && !await context.CompanyTypeRels.AnyAsync())
            {
                await context.CompanyTypeRels.AddRangeAsync(companyTypeRels);
                await context.SaveChangesAsync();
            }

            // Company Activities
            var companyActivities = InitialData.FillCompanyActivities();
            if (companyActivities.Any() && !await context.CompanyActivities.AnyAsync())
            {
                await context.CompanyActivities.AddRangeAsync(companyActivities);
                await context.SaveChangesAsync();
            }
        }
    }
}
