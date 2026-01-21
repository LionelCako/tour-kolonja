
using Activity.Application.Data;

namespace Activity.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Activity.Domain.Models.Activity> Activities => Set<Activity.Domain.Models.Activity>();
        public DbSet<ActivityNecessity> ActivityNecessities => Set<ActivityNecessity>();
        public DbSet<ActivityInclude> ActivityIncludes => Set<ActivityInclude>();
        public DbSet<ActivityRating> ActivityRatings => Set<ActivityRating>();
        public DbSet<Company> Companies => Set<Company>();
        public DbSet<CompanyActivity> CompanyActivities => Set<CompanyActivity>();
        public DbSet<CompanyActivityProviding> CompanyActivityProvidings => Set<CompanyActivityProviding>();
        public DbSet<CompanyType> CompanyTypes => Set<CompanyType>();
        public DbSet<CompanyTypeRel> CompanyTypeRels => Set<CompanyTypeRel>();
        public DbSet<Location> Locations => Set<Location>();
        public DbSet<LocationType> LocationTypes => Set<LocationType>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
