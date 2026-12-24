using CasCap.Hosting;
using CasCap.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CasCap;

/// <summary>Composes and runs the Redis publisher process.</summary>
public static class AppHost
{
    /// <summary>Starts the background-service host.</summary>
    /// <param name="args">Command-line arguments.</param>
    /// <param name="entryAssembly">Assembly that owns this application host.</param>
    /// <returns>Zero after normal shutdown; otherwise, one.</returns>
    public static Task<int> RunAsync(string[] args, Assembly entryAssembly) =>
        AppHostLifecycle.RunServiceHostAsync(args, entryAssembly, services =>
        {
            services.AddSingleton<IPriceGeneratorService, PriceGeneratorService>();
            services.AddSingleton<RedisCacheService>();
            services.AddHostedService<RedisPublisherService>();
        });
}
