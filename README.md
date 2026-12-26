# aircraft-parts-traceability
Track aircraft parts from production to retirement. Educational project; all data is fictional.

## Requirements
- .NET 10 SDK
- Docker Desktop

## Local setup
1. Create your local `.env` file from the template and choose a password:
   ```sh
   cp .env.example .env
   ```
   `.env` is ignored by git. Never commit it.
2. Start PostgreSQL:
   ```sh
   docker compose up -d
   ```
3. Store the connection string outside the repository with user-secrets
   (use the same password as in `.env`):
   ```sh
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=parts;Username=postgres;Password=<your-password>" --project src/api
   ```
4. Build and test:
   ```sh
   dotnet test AircraftParts.slnx
   ```
5. Run the API and open `http://localhost:5062/health` (expected: `Healthy`):
   ```sh
   dotnet run --project src/api --launch-profile http
   ```

## Changing the database password
PostgreSQL applies `POSTGRES_PASSWORD` only when its data volume is created for the first time.
If you change the password in `.env` later, the old password stays active. To apply a new one:
1. Update `POSTGRES_PASSWORD` in `.env`.
2. Recreate the database (this deletes all local data):
   ```sh
   docker compose down -v
   docker compose up -d
   ```
3. Update the user-secrets connection string (step 3 above) with the same password.

The password in `.env` and in user-secrets must always match, otherwise you get
`password authentication failed`.

## Running only fast tests
Tests marked `Category=Integration` need the PostgreSQL container. To skip them:
```sh
dotnet test AircraftParts.slnx --filter "Category!=Integration"
```

## Project layout
- `src/api` — ASP.NET Core Web API (EF Core, PostgreSQL)
- `tests/AircraftParts.Tests` — xUnit tests
- `.github/workflows/ci.yml` — builds and tests on every push and pull request
