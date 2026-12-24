using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System.Reflection;

namespace CasCap.Hosting;

/// <summary>Runs application hosts with the repository's common logging and process-result policy.</summary>
public static class AppHostLifecycle
{
    /// <summary>Runs an application operation and translates unexpected failures into a nonzero result.</summary>
    /// <param name="entryAssembly">Assembly that owns the application host.</param>
    /// <param name="executeAsync">Application operation to run.</param>
    /// <returns>Zero after normal shutdown; otherwise, one.</returns>
    public static async Task<int> RunAsync(Assembly entryAssembly, Func<Task> executeAsync)
    {
        Log.Logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateLogger();

        try
        {
            Log.Information("Starting {AppName}", entryAssembly.GetName().Name);
            await executeAsync();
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

    /// <summary>Builds and runs a Generic Host with application-owned service registration.</summary>
    /// <param name="args">Command-line arguments.</param>
    /// <param name="entryAssembly">Assembly that owns the application host.</param>
    /// <param name="configureServices">Application services to register.</param>
    /// <returns>Zero after normal shutdown; otherwise, one.</returns>
    public static Task<int> RunServiceHostAsync(
        string[] args,
        Assembly entryAssembly,
        Action<IServiceCollection> configureServices) =>
        RunAsync(entryAssembly, async () =>
        {
            using var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((_, services) => configureServices(services))
                .UseSerilog()
                .Build();

            await host.RunAsync();
        });
}
