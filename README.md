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

# Sign in as the first Admin
The first Admin is created from user secrets, so no password is stored in the repository.
The project already has a `UserSecretsId`, so you only need to set the two values before the first run:

```powershell
dotnet user-secrets set "Seed:AdminEmail" "admin@library.test" --project src/LibrarySystem.Web
dotnet user-secrets set "Seed:AdminPassword" "<choose-a-strong-password>" --project src/LibrarySystem.Web
```

The password needs at least 8 characters, an uppercase letter, a lowercase letter, a digit and a symbol.
On startup the app creates the roles (Admin, Librarian, Borrower) and the Admin account if it does not exist yet. Then sign in at `/Account/Login` with those values. Self-registration always creates a Borrower.

