using Activity.Application.Data;
using Activity.Infrastructure.Data;
using Activity.Infrastructure.Data.Interceptors;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Activity.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices
            (this IServiceCollection services, IConfiguration configuration)
        {
            // Add infrastructure services here, e.g., database context, repositories, external services, etc.
            var connectionString = configuration.GetConnectionString("ActivityDatabase");

            services.AddScoped<ISaveChangesInterceptor, AudibleEntityInterceptor>();
            services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

            services.AddDbContext<ApplicationDbContext>((sp, options) =>
                options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>())
                    .UseSqlServer(connectionString)
            );

            services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

            return services;
        }
    }
}
