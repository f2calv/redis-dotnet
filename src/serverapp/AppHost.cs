using System.Reflection;
using CasCap.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace CasCap;

/// <summary>Composes and runs the Redis publisher process.</summary>
public static class AppHost
{
    /// <summary>Starts the background-service host.</summary>
    /// <param name="args">Command-line arguments.</param>
    /// <param name="entryAssembly">Assembly that owns this application host.</param>
    /// <returns>Zero after normal shutdown; otherwise, one.</returns>
    public static async Task<int> RunAsync(string[] args, Assembly entryAssembly)
    {
        Log.Logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateLogger();

        try
        {
            Log.Information("Starting {AppName}", entryAssembly.GetName().Name);
            using var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((_, services) =>
                {
                    services.AddSingleton<IPriceGeneratorService, PriceGeneratorService>();
                    services.AddSingleton<RedisCacheService>();
                    services.AddHostedService<RedisPublisherService>();
                })
                .UseSerilog()
                .Build();

            await host.RunAsync();
            return 0;
        }
        catch (Exception exception)
        {
            Log.Fatal(exception, "{AppName} terminated unexpectedly", entryAssembly.GetName().Name);
            return 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}
