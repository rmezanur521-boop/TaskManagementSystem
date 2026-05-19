# TaskFlow — Task Management System

A Task Management System built with **C# .NET 8 MVC** and **MS SQL Server**, structured around four architecture patterns: Layered Architecture, Clean Architecture, Repository Pattern, and Unit of Work.

---

## Tech Stack

- **Backend:** C# ASP.NET Core 8 MVC
- **Database:** MS SQL Server + Entity Framework Core 8
- **Mapping:** AutoMapper
- **Validation:** FluentValidation
- **UI:** Razor Views with Light / Dark Mode

---

## Features

- Create, Read, Update, Delete tasks
- Task status workflow: Todo → In Progress → Done → Cancelled
- Priority levels: Low, Medium, High, Critical
- Color-coded categories
- Overdue task detection
- Dashboard with live stats
- Light / Dark mode toggle

---

## Getting Started

### 1. Clone the repo

```bash
git clone https://github.com/YOUR_USERNAME/TaskManagement.git
cd TaskManagement
```

### 2. Set up the connection string

Edit `TaskManagement.Web/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TaskManagementDb;Trusted_Connection=True;"
}
```

### 3. Run migrations

```bash
dotnet ef migrations add InitialCreate --project TaskManagement.Infrastructure --startup-project TaskManagement.Web
dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.Web
```

### 4. Run the app

```bash
dotnet run --project TaskManagement.Web
```

Then open `https://localhost:5001` in your browser.

---

## Project Structure

TaskManagement.Domain          → Entities, Interfaces, Enums
TaskManagement.Application     → Services, DTOs, Validators
TaskManagement.Infrastructure  → Repositories, UnitOfWork, DbContext
TaskManagement.Web             → Controllers, Views, ViewModels

---

## License

MIT License — free to use and modify.
