namespace QuickBite.Api.Persistence;

/// <summary>Creates the EF Core context for migration commands without starting the web host.</summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder().SetBasePath(Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "Api")) ? Path.Combine(Directory.GetCurrentDirectory(), "Api") : Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: true).AddUserSecrets<DesignTimeDbContextFactory>(optional: true).AddEnvironmentVariables().Build();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(configuration.GetConnectionString("Default")).Options;
        return new AppDbContext(options);
    }
}
