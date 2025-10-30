# Webshop Backend (ASP.NET Core 9)

Minimal webshop API solution with layered projects and EF Core (SQL Server).

## Projects
- Webshop.Api: ASP.NET Core Web API (minimal hosting)
- Webshop.Core: Domain and application abstractions
- Webshop.Infrastructure: EF Core, SQL Server, and DI extensions

## Prerequisites
- .NET 9 SDK
- SQL Server or LocalDB (Windows)

## Configure
Edit `Webshop.Api/appsettings.json` connection string `DefaultConnection`.

## Restore and Run
```bash
# from Backend directory
 dotnet restore
 dotnet build
 dotnet run --project Webshop.Api
```
API root endpoint: `GET /` returns basic metadata. OpenAPI is available in Development via `MapOpenApi`.

## EF Core (optional)
After adding entities and DbSets to `WebshopDbContext`:
```bash
 dotnet ef migrations add InitialCreate --project Webshop.Infrastructure --startup-project Webshop.Api
 dotnet ef database update --project Webshop.Infrastructure --startup-project Webshop.Api
```

## Notes
- No test projects scaffolded, per requirements.
- Continue feature development by adding entities in `Webshop.Core` and persistence in `Webshop.Infrastructure`.
