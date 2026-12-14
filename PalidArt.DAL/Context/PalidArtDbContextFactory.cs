using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace PalidArt.DAL.Context;

public class PalidArtDbContextFactory : IDesignTimeDbContextFactory<PalidArtDbContext>
{
    public PalidArtDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        var configurationDirectory = FindApiConfigurationDirectory();
        var configuration = new ConfigurationBuilder()
            .SetBasePath(configurationDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection konfiqurasiyada tapılmadı.");

        var options = new DbContextOptionsBuilder<PalidArtDbContext>().UseSqlServer(connectionString).Options;
        return new PalidArtDbContext(options);
    }

    private static string FindApiConfigurationDirectory()
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var candidates = new[]
        {
            currentDirectory,
            Path.Combine(currentDirectory, "PalidArt.API"),
            Path.Combine(currentDirectory, "..", "PalidArt.API"),
            AppContext.BaseDirectory
        };

        return candidates.Select(Path.GetFullPath)
            .FirstOrDefault(path => File.Exists(Path.Combine(path, "appsettings.json")))
            ?? throw new DirectoryNotFoundException("PalidArt.API/appsettings.json faylı tapılmadı.");
    }
}
