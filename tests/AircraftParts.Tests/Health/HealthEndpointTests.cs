using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace AircraftParts.Tests.Health;

// They start the API in memory and call /health.
// The real connection string comes from user-secrets (local) or
// the ConnectionStrings__Default environment variable (CI).
public class HealthEndpointTests
{
    [Fact]
    [Trait("Category", "Integration")] // Needs a running PostgreSQL (docker compose up -d).
    public async Task Health_ReturnsHealthy_WhenDatabaseIsReachable()
    {
        // Same sources the API reads in Development, so a missing setup fails with a clear message.
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .AddEnvironmentVariables()
            .Build();
        Assert.False(
            string.IsNullOrWhiteSpace(configuration.GetConnectionString("Default")),
            "Connection string 'Default' is missing. See README step 3 (dotnet user-secrets) " +
            "or set the ConnectionStrings__Default environment variable.");

        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Health_ReturnsUnhealthy_WhenDatabaseIsUnreachable()
    {
        // Port 1 has no PostgreSQL server, so the connection must fail.
        const string unreachable =
            "Host=127.0.0.1;Port=1;Database=parts;Username=postgres;Password=unused;Timeout=3";

        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseSetting("ConnectionStrings:Default", unreachable));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("Unhealthy", await response.Content.ReadAsStringAsync());
    }
}
