using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Reputaly.API.Infrastructure.Multitenancy;

namespace Reputaly.API.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Lee la cadena de los mismos sitios que la API: appsettings.json,
        // user-secrets y variables de entorno. Ninguno es obligatorio, porque en
        // GitHub Actions no hay appsettings.json: allí la cadena llega con
        // "dotnet ef database update --connection".
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddUserSecrets<AppDbContextFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = config.GetConnectionString("DefaultConnection");

        var builder = new DbContextOptionsBuilder<AppDbContext>();
        if (string.IsNullOrWhiteSpace(connectionString))
            builder.UseNpgsql(); // la cadena se asigna después (--connection)
        else
            builder.UseNpgsql(connectionString);

        var options = builder.Options;

        return new AppDbContext(options, new MigrationTenantContext());
    }
}