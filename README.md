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

## Project Structure

TaskManagement.Domain          → Entities, Interfaces, Enums
TaskManagement.Application     → Services, DTOs, Validators
TaskManagement.Infrastructure  → Repositories, UnitOfWork, DbContext
TaskManagement.Web             → Controllers, Views, ViewModels

---

## License

MIT License — free to use and modify.
