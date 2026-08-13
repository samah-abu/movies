using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace Movies.EfCore.Tests;

public class MovieApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbFilePath =
        Path.Combine(Path.GetTempPath(), $"movies_efcore_test_{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:MoviesDb"] = $"Data Source={_dbFilePath}",
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        SqliteConnection.ClearAllPools();
        try
        {
            if (File.Exists(_dbFilePath))
            {
                File.Delete(_dbFilePath);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup; a lingering pooled handle on Windows shouldn't fail the test run.
        }
    }
}
