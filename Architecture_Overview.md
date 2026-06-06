# Architecture Overview

## Pattern: Clean Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    EMS.API (Presentation)                │
│  Controllers │ Middleware │ wwwroot (HTML/CSS/JS)        │
└──────────────────────┬──────────────────────────────────┘
                       │ depends on
┌──────────────────────▼──────────────────────────────────┐
│               EMS.Application (Use Cases)                │
│  IEmployeeService │ IAuthService │ DTOs │ Interfaces     │
└──────────────────────┬──────────────────────────────────┘
         ┌─────────────┤ depends on
         │             │
┌────────▼──────┐  ┌───▼─────────────────────────────────┐
│  EMS.Domain   │  │    EMS.Infrastructure                │
│  Entities     │  │  EF Core │ Repositories │ AuthService│
│  (no deps)    │  │  SQL Server via DbContext             │
└───────────────┘  └─────────────────────────────────────┘
```

### Dependency Rule
Outer layers depend on inner layers. Domain has zero external dependencies.

---

## Database Design

### Employees
| Column | Type | Notes |
|--------|------|-------|
| EmployeeId | INT PK IDENTITY | |
| EmployeeCode | NVARCHAR(20) UNIQUE | Business key |
| FirstName | NVARCHAR(100) | |
| LastName | NVARCHAR(100) | |
| Email | NVARCHAR(200) UNIQUE | |
| Department | NVARCHAR(100) | |
| Designation | NVARCHAR(100) | |
| JoiningDate | DATE | |
| IsActive | BIT | Soft deactivation |
| CreatedOn | DATETIME2 | UTC |
| ModifiedOn | DATETIME2 NULL | UTC |
| CreatedBy | NVARCHAR(100) | Audit trail |
| ModifiedBy | NVARCHAR(100) NULL | Audit trail |

### Users
| Column | Type | Notes |
|--------|------|-------|
| UserId | INT PK IDENTITY | |
| Username | NVARCHAR(100) UNIQUE | |
| PasswordHash | NVARCHAR(MAX) | BCrypt |
| Role | NVARCHAR(20) | Admin / User |
| IsActive | BIT | |

---

## Security Measures

| Threat | Mitigation |
|--------|-----------|
| Brute-force login | BCrypt cost factor + standard error message (no enumeration) |
| SQL Injection | EF Core parameterized queries throughout |
| Broken Auth | JWT with expiry, issuer/audience validation |
| Unauthorized access | `[Authorize]` on all protected endpoints; `[Authorize(Roles="Admin")]` on mutations |
| XSS | Static HTML with JS templating; no raw `innerHTML` from API data |
| Sensitive data | Passwords never stored/returned in plain text |
| HTTPS | Configured in ASP.NET Core; enforced in production |

---

## Request Flow

```
Browser → Static HTML/JS
   ↓ POST /api/auth/login
   ← JWT token
   ↓ GET /api/employees  (Authorization: Bearer <token>)
   → JWT Middleware validates token
   → EmployeesController
   → IEmployeeService (Application layer)
   → IEmployeeRepository (Infrastructure layer)
   → EF Core → SQL Server
   ← JSON response
   → Rendered in table
```

---

## Bonus Features Implemented

- [x] Repository Pattern
- [x] Clean Architecture
- [x] Docker + Docker Compose
- [x] Unit Testing (xUnit + Moq + FluentAssertions)
- [x] Logging (Microsoft.Extensions.Logging via console)
- [x] Global Exception Middleware
- [x] EF Core Migrations + Auto-migrate on startup
