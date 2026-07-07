using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using NetEscapades.Configuration.Yaml;
using SportInMe.Data.Db;

namespace SportInMe.ApiHost.Db;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var basePath = ResolveApiHostPath();
        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddYamlFile("appsettings.yml", optional: false, reloadOnChange: false)
            .AddYamlFile("appsettings.user.yml", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        var connStr = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default not configured");

        var opt = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connStr, npg => npg.MigrationsHistoryTable("__ef_migrations", "sport"))
            .Options;

        return new AppDbContext(opt);
    }

    private static string ResolveApiHostPath()
    {
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "SportInMe.ApiHost.csproj")))
                return dir.FullName;
            dir = dir.Parent;
        }

        throw new InvalidOperationException("Could not locate SportInMe.ApiHost project directory");
    }
}
