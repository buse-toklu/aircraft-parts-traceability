using AircraftParts.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// The connection string is never stored in appsettings.json.
// Local: dotnet user-secrets. CI: ConnectionStrings__Default environment variable.
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Connection string 'Default' is missing. Set it with dotnet user-secrets or the ConnectionStrings__Default environment variable.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Returns 200 "Healthy" when the database is reachable, 503 "Unhealthy" otherwise.
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();

// Makes Program visible to WebApplicationFactory in the test project.
public partial class Program;
