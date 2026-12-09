# Library System

## Purpose
A web app to manage a library: books, authors, categories, loans and stock.

## How to run
Requires the .NET 10 SDK and SQL Server Express (`localhost\SQLEXPRESS`).

```powershell
dotnet tool restore
dotnet ef database update -p src/LibrarySystem.Infrastructure -s src/LibrarySystem.Web
dotnet run --project src/LibrarySystem.Web
```

## Project layers
- **Domain**: entities and business rules. References nothing.
- **Application**: use cases and interfaces. References Domain.
- **Infrastructure**: database access (`LibraryDbContext`, migrations). References Application.
- **Web**: the MVC app. References Application and Infrastructure.
