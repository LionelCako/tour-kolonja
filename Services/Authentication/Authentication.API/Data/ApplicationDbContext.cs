
using Microsoft.EntityFrameworkCore;

namespace Authentication.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        // Define DbSets for your entities here
         public DbSet<User> Users { get; set; } = default!;
    }
}
