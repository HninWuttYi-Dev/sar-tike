using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SarTike.Database;

namespace SarTike.IntegrationTests;

/// <summary>
/// Custom WebApplicationFactory backed by a single open in-memory SQLite connection.
/// WHY: SQLite :memory: databases are destroyed as soon as the last connection closes,
/// so we keep one SqliteConnection open for the lifetime of the test factory.
/// </summary>
public class SarTikeWebApplicationFactory(Action<IServiceCollection>? configureExtraServices = null)
    : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = CreateOpenConnection();

    private static SqliteConnection CreateOpenConnection()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        return conn;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(_connection));

            configureExtraServices?.Invoke(services);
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
