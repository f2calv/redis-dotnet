using System.Reflection;
using CasCap.Services;
using Microsoft.OpenApi;
using Serilog;

namespace CasCap;

/// <summary>Composes and runs the Redis sample API.</summary>
public static class AppHost
{
    /// <summary>Starts the API host.</summary>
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
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                Args = args,
                ApplicationName = entryAssembly.GetName().Name
            });
            builder.Host.UseSerilog();
            builder.Services.AddSingleton<RedisCacheService>();
            builder.Services.AddControllers();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "webapi", Version = "v1" });
            });

            await using var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "webapi v1"));
            }

            app.UseRouting();
            app.UseAuthorization();
            app.MapControllers();

            await app.RunAsync();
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
