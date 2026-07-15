using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProductsAPI.Infrastructure.Data;

namespace ProductsAPI.API.Tests.Integration;

/// <summary>
/// Custom WebApplicationFactory that replaces SQL Server with an
/// in-memory database so integration tests run without any external dependencies.
/// </summary>
public class ProductsApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");

        builder.ConfigureServices(services =>
        {
            // Remove the real SQL Server DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            // Capture the database name ONCE so every scope shares the same InMemory database.
            // Guid.NewGuid() must NOT be called inside the lambda because DbContextOptions
            // is Scoped — each scope would otherwise resolve a different database name.
            var dbName = "IntegrationTestDb_" + Guid.NewGuid();
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase(dbName);
            });
        });
    }

    /// <summary>
    /// Called after the host is fully built and started.
    /// Use the app's own service provider to seed roles into the same
    /// InMemory database that HTTP request scopes will see.
    /// </summary>
    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
                roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
        }

        return host;
    }
}
