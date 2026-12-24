using CasCap.Hosting;
using Serilog;
using System.Reflection;

namespace CasCap;

/// <summary>Composes and runs the Redis sample web application.</summary>
public static class AppHost
{
    /// <summary>Starts the web application host.</summary>
    /// <param name="args">Command-line arguments.</param>
    /// <param name="entryAssembly">Assembly that owns this application host.</param>
    /// <returns>Zero after normal shutdown; otherwise, one.</returns>
    public static Task<int> RunAsync(string[] args, Assembly entryAssembly) =>
        AppHostLifecycle.RunAsync(entryAssembly, async () =>
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                Args = args,
                ApplicationName = entryAssembly.GetName().Name
            });
            builder.Host.UseSerilog();
            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = "localhost:6379";
            });
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            builder.Services.AddRazorPages();

            await using var app = builder.Build();
            if (app.Environment.IsDevelopment())
                app.UseDeveloperExceptionPage();
            else
                app.UseExceptionHandler("/Error");

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();
            app.UseSession();
            app.MapRazorPages();

            await app.RunAsync();
        });
}
