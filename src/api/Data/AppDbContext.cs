using Microsoft.EntityFrameworkCore;

namespace AircraftParts.Api.Data;

// Entry point to the PostgreSQL database.
// Entities (parts, aircraft, history) will be added in later phases.
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
