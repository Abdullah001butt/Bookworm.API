using Bookworm.Services.Implementations;
using Bookworm.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Bookworm.Services.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddServiceLayer(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IBookService, BookService>();
            services.AddSingleton<ITokenBlacklistService, InMemoryTokenBlacklistService>();

            return services;
        }
    }
}
