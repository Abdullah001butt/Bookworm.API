using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bookworm.Context.DependencyInjection
{
    public static class ContextServiceRegistration
    {
        public static IServiceCollection AddContextServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<BookwormDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

            return services;
        }
    }
}
