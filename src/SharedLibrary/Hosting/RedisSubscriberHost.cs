using CasCap.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CasCap.Hosting;

/// <summary>Composes the shared Redis subscriber client host.</summary>
public static class RedisSubscriberHost
{
    /// <summary>Starts the Redis subscriber host.</summary>
    /// <param name="args">Command-line arguments.</param>
    /// <param name="entryAssembly">Assembly that owns the application host.</param>
    /// <returns>Zero after normal shutdown; otherwise, one.</returns>
    public static Task<int> RunAsync(string[] args, Assembly entryAssembly) =>
        AppHostLifecycle.RunServiceHostAsync(args, entryAssembly, services =>
        {
            services.AddSingleton<RedisCacheService>();
            services.AddHostedService<RedisSubscriberService>();
        });
}
