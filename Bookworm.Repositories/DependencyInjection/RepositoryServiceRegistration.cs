using Bookworm.Repositories.Implementations;
using Bookworm.Repositories.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Bookworm.Repositories.DependencyInjection
{
    public static class RepositoryServiceRegistration
    {
        public static IServiceCollection AddRepositoryServices(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IBookRepository, BookRepository>();

            return services;
        }
    }
}
