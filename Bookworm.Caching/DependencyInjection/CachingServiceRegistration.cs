using Bookworm.Caching.Implementations;
using Bookworm.Caching.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System.Security.Authentication;

namespace Bookworm.Caching.DependencyInjection
{
    public static class CachingServiceRegistration
    {
        public static IServiceCollection AddCachingServices(this IServiceCollection services, IConfiguration config)
        {
            var redisConnection = config.GetConnectionString("Redis");

            var options = ConfigurationOptions.Parse(redisConnection);

            options.User = string.IsNullOrWhiteSpace(options.User) ? "default" : options.User;
            options.Ssl = true;
            options.SslProtocols = SslProtocols.Tls12;
            options.AbortOnConnectFail = false;

            options.ConnectTimeout = 10000;
            options.SyncTimeout = 5000;
            options.KeepAlive = 180;

            services.AddStackExchangeRedisCache(o =>
            {
                o.ConfigurationOptions = options;
                o.InstanceName = "BookwormCache_";
            });

            services.AddScoped<ICacheService, RedisCacheService>();

            return services;
        }
    }
}
