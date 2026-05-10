# Project Management Application

## Task Description
An ASP.NET Core MVC application for managing projects and employees,
with a multi-step wizard for project creation.

## Technologies Used
| Package | Version |
|---------|---------|
| .NET | 8.0 |
| ASP.NET Core MVC | 8.0 |
| Entity Framework Core | 8.0.x |
| Microsoft.EntityFrameworkCore.Sqlite | 8.0.x |
| Microsoft.EntityFrameworkCore.InMemory | 8.0.x (tests) |
| xUnit | 2.7.0 (tests) |
| Bootstrap | 5.x (CDN) |

## Architecture
The project follows a three-tier architecture:
- **Data Layer** — `Models/AppDbContext.cs`, EF Core Code First, SQLite database (`app.db`)
- **Business Logic Layer** — `Services/` folder (`ProjectService`, `EmployeeService` and their interfaces)
- **Presentation Layer** — `Controllers/` and `Views/` (ASP.NET Core MVC + Razor)

## How to Run
1. Install [.NET 8 SDK](https://dotnet.microsoft.com/download)
2. Open terminal in the `C#_project/` folder
3. Apply database migrations:
```bash
   dotnet ef database update
```
4. Run the application:
```bash
   dotnet run
```
5. Open browser at `https://localhost:7085` or `http://localhost:5161`

## Running Tests
```bash
cd C#_project.Tests
dotnet test
```

## Features
- Full CRUD for Projects and Employees
- 5-step wizard for project creation with AJAX employee search and drag & drop file upload
- Project list filtering by name, priority, date range
- Project list sorting by name, priority, start date
- Many-to-many: one employee can work on multiple projects
- SQLite database (file: `app.db`)