# Library System

Library System is a web application I developed as part of my software development internship. Its purpose is to make library management easier by organizing books, authors, categories, and borrowing activities in one place.

The application allows librarians to manage books and stock, issue and return loans, and track overdue books. Borrowers can also log in to view their borrowing history.

I built this project using C#, ASP.NET Core MVC, Entity Framework Core, and SQL Server.

The application supports three languages: English, French, and Arabic. It also includes a right-to-left (RTL) layout for Arabic.

## Main Features

The application provides the following features:

- Add and manage books, authors, and categories
- Manage book stock and available copies
- Issue and return books
- Track active and overdue loans
- View borrowing history
- Search and filter books
- Navigate through book and loan lists using pagination
- View library statistics on a dashboard
- Manage access based on user roles
- Switch between English, French, and Arabic

## Technologies Used

The project was developed using:

- C# and .NET 10
- ASP.NET Core MVC
- Entity Framework Core 10
- SQL Server Express
- ASP.NET Core Identity
- Bootstrap
- xUnit for unit and integration testing

## Project Structure

I organized the project into separate layers to keep the code clear and easier to maintain.

- **Domain:** Contains the main entities and business rules.
- **Application:** Contains the services, interfaces, and application logic.
- **Infrastructure:** Handles database operations, repositories, migrations, and user identity.
- **Web:** Contains the controllers, views, and user interface.
- **Tests:** Contains unit and integration tests.

This structure helps separate responsibilities and makes the project easier to understand and update.

---

# English - How to Run the Project

This guide explains how to download, configure, and run Library System on your computer.

## 1. Requirements

Before starting, make sure you have the following installed:

- .NET 10 SDK
- SQL Server Express
- Visual Studio with .NET 10 support, or another compatible development environment
- Git
- Entity Framework Core CLI tools

## 2. Download the Project

Open a terminal and run:

```powershell
git clone https://github.com/rayanzaatari/library-pascal.git
cd library-pascal
```

These commands download the project from GitHub and open its folder.

## 3. Configure the Database

The application uses SQL Server to store information about books, users, loans, and stock.

Open the following file:

`src/LibrarySystem.Web/appsettings.json`

The default connection string is:

```json
{
  "ConnectionStrings": {
    "LibraryDb": "Server=localhost\\SQLEXPRESS;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

If your SQL Server instance has a different name, update the connection string.

The default configuration uses Windows Authentication.

## 4. Set Up the Administrator Account

Before running the application for the first time, you need to configure an administrator account.

The project uses .NET User Secrets to store the administrator's email and password without including them directly in the source code.

Run:

```powershell
dotnet user-secrets set "Seed:AdminEmail" "admin@library.test" --project src/LibrarySystem.Web
dotnet user-secrets set "Seed:AdminPassword" "<choose-a-strong-password>" --project src/LibrarySystem.Web
```

Replace the password placeholder with your own secure password.

The password must contain:

- At least 8 characters
- One uppercase letter
- One lowercase letter
- One number
- One special character

When the application starts, it creates the Admin, Librarian, and Borrower roles if they do not already exist.

It also creates the first administrator account if the configured email is not already registered.

## 5. Prepare the Database

From the main project folder, run:

```powershell
dotnet tool restore
dotnet ef database update -p src/LibrarySystem.Infrastructure -s src/LibrarySystem.Web
```

The first command restores the project's .NET tools.

The second command applies the existing Entity Framework Core migrations to the database.

## 6. Run the Application

Start the application using:

```powershell
dotnet run --project src/LibrarySystem.Web
```

Once the application starts, open the local URL displayed in the terminal.

You can then sign in using the administrator account you configured earlier.

## 7. Run the Tests

To run the project's tests, use:

```powershell
dotnet test
```

This command runs the unit and integration tests to check the functionality covered by the test suite.

## 8. Demo Data

I added a small amount of demo data to make it easier to explore the application.

When the application runs in Development mode and the Books table is empty, it creates:

- **Author:** George Orwell
- **Category:** Fiction
- **Book:** 1984
- **ISBN:** 9780451524935
- **Number of copies:** 5

If the database already contains books, the demo seeder skips adding the sample book.

Demo data is only enabled in the Development environment.

For testing, it is recommended to use a separate development database.

---

# Français - Guide d'installation

Cette section explique comment télécharger, configurer et lancer Library System sur votre ordinateur.

## 1. Prérequis

Avant de commencer, assurez-vous d'avoir installé :

