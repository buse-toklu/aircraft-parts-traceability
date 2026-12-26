using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AircraftParts.Tests.Health;

// Integration tests: they start the API in memory and call /health.
// The real connection string comes from user-secrets (local) or
// the ConnectionStrings__Default environment variable (CI).
public class HealthEndpointTests
{
    [Fact]
    public async Task Health_ReturnsHealthy_WhenDatabaseIsReachable()
    {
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
