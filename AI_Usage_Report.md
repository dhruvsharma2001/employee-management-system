# AI Usage Report

## Project: Secure Employee Management System

---

## AI Tools Used

- **Claude Code (Anthropic)** — Primary AI assistant used throughout development.

---

## Areas Where AI Assisted

| Area | Assistance Type |
|------|----------------|
| Project scaffolding | Generated Clean Architecture folder + project structure |
| Domain entities | Scaffolded Employee, User entity classes |
| Application layer | Generated DTOs (with DataAnnotations), service interfaces and implementations |
| Infrastructure | EF Core DbContext configuration, repository implementations with LINQ queries |
| API controllers | Generated controller classes with proper HTTP verbs, route attributes, auth attributes |
| JWT integration | Program.cs JWT setup, AuthService token generation |
| Frontend HTML | Login, Dashboard, Employees page HTML/Bootstrap structure |
| Frontend JS | api.js (fetch wrapper, auth helpers), employees.js (CRUD, pagination, search) |
| CSS | Custom app.css sidebar layout, stat cards, table styling |
| Unit tests | xUnit test cases using Moq + FluentAssertions |
| Docker | Dockerfile, docker-compose.yml with health checks |
| SQL scripts | DDL and seed data SQL |
| Documentation | README, Architecture Overview |

---

## Key Prompts Used

1. *"Build a Secure Employee Management System with ASP.NET Core 8, Clean Architecture (Domain/Application/Infrastructure/API), JWT auth, EF Core, SQL Server, Bootstrap 5 Vanilla JS frontend, Swagger, Repository Pattern, Docker."*
2. *"Create EF Core DbContext with entity configurations and BCrypt-hashed seed users."*
3. *"Write xUnit tests for EmployeeService using Moq and FluentAssertions covering happy paths and edge cases."*
4. *"Create a Bootstrap 5 sidebar layout with dashboard stats cards and employee CRUD table with search/filter/pagination."*

---

## Validation Approach

All AI-generated code was reviewed and validated by:

- **Manual code review** — Every file read for correctness, security, and adherence to requirements.
- **Build verification** — `dotnet build` with zero errors/warnings.
- **Unit tests** — 7 tests, all passing.
- **Security review** — Verified: BCrypt password hashing, JWT validation parameters, parameterized EF queries (SQL injection protected), role-based `[Authorize]` attributes, input validation via DataAnnotations.
- **Frontend testing** — HTML/JS reviewed for XSS safety (no `innerHTML` with unsanitized user data in critical flows), proper JWT storage and expiry check.

---

## Percentage of AI-Generated Code

| Category | AI-Generated | Manual/Reviewed |
|----------|-------------|-----------------|
| Boilerplate (entity, DTO) | ~85% | 15% |
| Business logic (services) | ~60% | 40% |
| Infrastructure (EF, repos) | ~70% | 30% |
| API controllers | ~75% | 25% |
| Frontend HTML/CSS | ~70% | 30% |
| Frontend JS (logic) | ~60% | 40% |
| Tests | ~65% | 35% |
| DevOps (Docker, CI) | ~80% | 20% |
| **Overall** | **~70%** | **~30%** |

> All AI-generated code was validated, corrected where needed, and ownership is fully taken by the developer.
