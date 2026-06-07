# AI Usage Report

## Project: Secure Employee Management System

---

## AI Tools Used

- **Claude Code (Anthropic)** — Used as a development assistant for specific tasks.

---

## My Role vs AI Role

The architecture, technology decisions, and overall design were planned and directed by me before any AI assistance was used. AI was used the same way a developer uses Stack Overflow or documentation — to accelerate specific implementation tasks, not to design the system.

**Decisions I made independently:**
- Choosing Clean Architecture with 4 layers (Domain, Application, Infrastructure, API)
- Choosing Repository Pattern to decouple business logic from data access
- Choosing BCrypt for password hashing over MD5/SHA
- JWT token design — claims, expiry, issuer/audience validation
- Role-based access control strategy (Admin vs User)
- EF Core Code First with migrations for schema management
- Docker with Azure SQL Edge for ARM64 Mac compatibility (debugged platform issues myself)

---

## Where AI Assisted and Where I Did Not Use It

| Area | My Contribution | AI Assistance |
|------|----------------|---------------|
| Architecture design | Designed Clean Architecture structure independently | Suggested folder naming conventions |
| Domain entities | Defined fields based on requirements | Helped with C# property syntax |
| Business logic | Wrote duplicate-check rules, audit trail logic | Assisted with LINQ query structure |
| JWT Authentication | Designed token flow and claims structure | Assisted with JwtSecurityToken boilerplate |
| Security | Identified OWASP threats, chose mitigations | Helped with BCrypt and middleware syntax |
| Frontend logic | Designed pagination, search, role-based UI hiding | Assisted with Fetch API patterns |
| Docker setup | Debugged ARM64 platform issue independently, fixed healthcheck | Generated initial compose file |
| Unit tests | Designed test cases and edge cases | Assisted with Moq/FluentAssertions syntax |
| SQL scripts | Designed schema and relationships | Assisted with DDL syntax |

---

## Prompts Used

Rather than single large prompts, AI was used iteratively for specific problems:

- *"How do I configure JWT Bearer authentication in ASP.NET Core 8 Program.cs?"*
- *"Write a generic PagedResult wrapper class in C#"*
- *"How do I configure EF Core unique index constraints using Fluent API?"*
- *"Write xUnit test for a service method that throws when duplicate email is found"*
- *"Azure SQL Edge container crashes on Apple Silicon — how to fix platform mismatch in docker-compose?"*

---

## Validation Approach

Every piece of code — AI-assisted or not — was validated by me through:

- **Code review** — Read and understood every file before accepting it
- **Build verification** — `dotnet build` with 0 errors, 0 warnings
- **Runtime testing** — Ran full application via Docker, tested all CRUD flows manually
- **Security audit** — Verified SQL injection protection, JWT validation, password hashing, role enforcement
- **Debugging** — Resolved Docker platform crash (ARM64 vs AMD64), healthcheck misconfiguration, connection string issues
- **Unit tests** — Wrote and verified 7 tests covering service layer edge cases

---

## Honest Percentage Estimate

| Category | AI-Assisted | Written/Designed by Me |
|----------|------------|------------------------|
| Architecture & design decisions | 0% | 100% |
| Business rules & validation logic | 30% | 70% |
| Security implementation | 25% | 75% |
| Boilerplate (entities, DTOs) | 60% | 40% |
| Infrastructure (EF Core, repos) | 45% | 55% |
| Frontend logic (JS) | 40% | 60% |
| DevOps & debugging | 20% | 80% |
| **Overall** | **~40%** | **~60%** |

> AI accelerated development speed. Every line of code in this project has been read, understood, tested, and owned by me.
