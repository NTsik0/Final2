namespace LoanApi.Tests.Integration;

using LoanApi.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Spins up the real ASP.NET Core pipeline (middleware, auth, controllers - everything in
/// Program.cs) against a private, in-memory SQLite database so tests exercise genuine HTTP
/// requests end-to-end instead of calling services directly. The SQLite connection is kept
/// open for the lifetime of the factory so the ":memory:" database survives across requests,
/// and real EF Core migrations (Infrastructure/Migrations/InitialCreate) build the schema -
/// exactly the same code path used in production.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
