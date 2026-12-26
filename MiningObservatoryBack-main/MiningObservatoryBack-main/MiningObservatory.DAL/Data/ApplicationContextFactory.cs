using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MiningObservatory.DAL.Data;

/// <summary>Design-time factory for EF Core tools (migrations list/update).</summary>
public sealed class ApplicationContextFactory : IDesignTimeDbContextFactory<ApplicationContext>
{
    public ApplicationContext CreateDbContext(string[] args)
    {
        var basePath = Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "MiningObservatory.Web"))
            ? Path.Combine(Directory.GetCurrentDirectory(), "MiningObservatory.Web")
            : Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "MiningObservatory.Web"));

        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found for design-time.");

        var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                sql.CommandTimeout(180);
            })
            .Options;

        return new ApplicationContext(options);
    }
}
