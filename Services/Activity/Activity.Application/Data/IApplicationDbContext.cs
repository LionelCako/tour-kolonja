
using Activity.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Activity.Application.Data
{
    public interface IApplicationDbContext
    {
        public DbSet<Activity.Domain.Models.Activity> Activities { get; }
        public DbSet<ActivityNecessity> ActivityNecessities { get; }
        public DbSet<ActivityInclude> ActivityIncludes { get; }
        public DbSet<ActivityRating> ActivityRatings { get; }
        public DbSet<Company> Companies { get; }
        public DbSet<CompanyActivity> CompanyActivities { get; }
        public DbSet<CompanyActivityProviding> CompanyActivityProvidings { get; }
        public DbSet<CompanyType> CompanyTypes { get; }
        public DbSet<CompanyTypeRel> CompanyTypeRels { get; }
        public DbSet<Location> Locations { get; }
        public DbSet<LocationType> LocationTypes { get; }
        EntityEntry Entry(object entity);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
        
    }
}
