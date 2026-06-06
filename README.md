# Secure Employee Management System

A production-quality web application built with **ASP.NET Core 8**, **Bootstrap 5**, **SQL Server**, **JWT Authentication**, and **Clean Architecture**.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core 8 Web API |
| Frontend | HTML5, CSS3, Bootstrap 5, Vanilla JavaScript |
| Database | SQL Server (2022) |
| ORM | Entity Framework Core 8 |
| Auth | JWT Bearer Tokens |
| Docs | Swagger / OpenAPI |
| Tests | xUnit, Moq, FluentAssertions |
| Container | Docker + Docker Compose |

---

## Architecture

```
EmployeeManagementSystem/
├── src/
│   ├── EMS.Domain/           Domain entities (Employee, User)
│   ├── EMS.Application/      DTOs, Interfaces, Business Services
│   ├── EMS.Infrastructure/   EF Core, Repositories, JWT AuthService
│   └── EMS.API/              Controllers, Middleware, Frontend (wwwroot)
├── tests/
│   └── EMS.Tests/            Unit tests (xUnit)
├── sql/                      Raw SQL scripts (alternative to EF migrations)
├── docker-compose.yml
├── Dockerfile
└── README.md
```

---

## Quick Start

### Option A — Docker (Recommended, no SQL Server install needed)

**Prerequisites:** Docker Desktop installed and running.

```bash
# 1. Clone / extract the project
cd EmployeeManagementSystem

# 2. Start everything
docker compose up --build

# 3. Open the app
open http://localhost:8080
```

That's it. Docker starts SQL Server 2022, runs EF migrations automatically, and seeds demo users.

---

### Option B — Local Development (SQL Server required)

**Prerequisites:**
- .NET 8 SDK
- SQL Server (local install or Azure SQL)
- dotnet-ef CLI tool

```bash
# 1. Install EF CLI (if not already installed)
dotnet tool install --global dotnet-ef --version 8.0.0

# 2. Update connection string
#    Edit: src/EMS.API/appsettings.json
#    Change DefaultConnection to point to your SQL Server instance

# 3. Apply migrations (creates DB + tables + seed data automatically)
dotnet ef database update \
  --project src/EMS.Infrastructure \
  --startup-project src/EMS.API

# 4. Run the API
dotnet run --project src/EMS.API

# 5. Open the app
open https://localhost:7xxx    # (port shown in terminal output)
```

---

## Default Credentials

| Role  | Username | Password  |
|-------|----------|-----------|
| Admin | admin    | Admin@123 |
| User  | user     | User@123  |

> Admin can Add / Edit / Delete employees.
> User can View and Search employees only.

---

## API Endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | /api/auth/login | Public | Login, returns JWT |
| GET | /api/dashboard | Any role | Dashboard stats |
| GET | /api/employees | Any role | List/search employees |
| GET | /api/employees/{id} | Any role | Employee details |
| POST | /api/employees | Admin | Create employee |
| PUT | /api/employees/{id} | Admin | Update employee |
| DELETE | /api/employees/{id} | Admin | Delete employee |
| GET | /api/employees/departments | Any role | Department list |

Swagger UI: `http://localhost:8080/swagger`

---

## Running Tests

```bash
dotnet test
```

---

## Connection String Reference

**Local SQL Server:**
```json
"DefaultConnection": "Server=localhost;Database=EmployeeManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

**SQL Server with credentials:**
```json
"DefaultConnection": "Server=localhost,1433;Database=EmployeeManagementDB;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;"
```

**Azure SQL:**
```json
"DefaultConnection": "Server=yourserver.database.windows.net;Database=EmployeeManagementDB;User Id=youruser;Password=yourpassword;Encrypt=True;"
```
