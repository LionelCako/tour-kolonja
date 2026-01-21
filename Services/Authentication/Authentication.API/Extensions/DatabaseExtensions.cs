using Authentication.API.Data;
using Microsoft.EntityFrameworkCore;

namespace Authentication.API.Extensions
{
    public static class DatabaseExtensions
    {
        public static void InitialiseDatabase(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            context.Database.MigrateAsync().GetAwaiter().GetResult();
        }
    }
}
