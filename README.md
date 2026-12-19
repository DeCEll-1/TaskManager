# TaskManager (Görev Yöneticisi)

A small ASP.NET Core Web API application that records and reports a user's daily, weekly and monthly tasks. It logs every task the user performs — day‑by‑day, week‑by‑week or month‑by‑month — and produces a report for the selected period.

**Stack**: ASP.NET Core Web API (`.NET 8` / net10.0), PostgreSQL 16 + Npgsql + Entity Framework Core Code‑First, xUnit + NSubstitute

## Functional Features

1. User registration & login → on success a **JWT access token** is issued.
2. Logged‑in user can **create, update, list** and **delete** own tasks; only their own tasks are visible.
3. Each task has at least: headline, description, period (Günlük / Haftalık / Aylık), status (Bekliyor / Devam Ediyor / Tamamlandı) and start date.
4. Pagination of the task list by period/status/date range; filters applied per page.
5. **Report endpoint** – for a chosen period returns total tasks, completed count and completion rate.
6. Refresh token support, password hashing (PBKDF2‑SHA256 salted), audit columns (`created_at`, `updated_at`, `expires_at`, `revoked_at`), soft delete.

## Architecture

Project is organized as **Clean/Onion architecture** across four source projects and a unit test project:

```text
TaskManager/
 ├─ TaskManager.API/          # ASP.NET Core Web API (controllers, MVC)
 │   ├─ Program.cs
 │   ├─ Controllers/UserTasksController.cs, AuthController.cs
 │   └─ Middleware/GlobalExceptionMiddleware.cs
 ├─ TaskManager.Application/  # Application layer: DTOs, mappers, services, results, constants
 │   ├─ TaskManager.Application.csproj
 │   ├─ Services/UserTaskService.cs, AuthService.cs, TaskReportCalculator.cs
 │   ├─ DTOs/ (CreateTaskDto, UpdateTaskDto, TaskDto, LoginDto, RegisterDto,
 │   │            PagedResultDto, TaskFilterDto, ...)
 │   ├─ Mappers/TaskMapper.cs
 │   ├─ Results/Result.cs, ErrorType.cs, ResultT.cs
 │   └─ Constants/..., Options/...
 ├─ TaskManager.Application.Tests/ # xUnit + NSubstitute unit tests for application services
 │   └─ Services/AuthServiceTests.cs, UserTaskServiceTests.cs
 ├─ TaskManager.Domain/       # Domain layer: entities, enums, validation, exceptions
 │   ├─ TaskManager.Domain.csproj
 │   ├─ Entities/UserTask.cs, User.cs, RefreshToken.cs,
 │   ├─ Enums/UserTaskStatus.cs, UserTaskPeriod.cs
 │   └─ Exceptions/
 └─ TaskManager.Infrastructure/  # Infrastructure / persistence: EF Core DbContext,
                                     repositories, security tokens (JWT, password hash, refresh token)
     ├─ TaskManager.Infrastructure.csproj
     ├─ Persistence/TaskManagerDbContext.cs (partial class DbContext)
     ├─ Repositories/UserRepository.cs, UserTaskRepository.cs,
     │         RefreshTokenRepository.cs
     ├─ Security/JwtTokenGenerator.cs, PasswordHasher.cs,
     │         RefreshTokenGenerator.cs
     └─ Options/DatabaseOptions.cs, JwtOptions.cs
```

### Why this layering?

- **Domain has no EF or ASP.NET references** – only entities and validation.
- **Application depends on Domain + its DTOs/mappers; Infrastructure depends on Application interfaces & Domain entities.** No circular dependencies.
- **Controller = thin router** – e.g. `UserTasksController.CreateAsync` → `_taskService.CreateAsync(...)`. No business logic inside controllers.
- **Data access via repository interfaces** (`ITaskRepository`, `IUserRepository`, …); the service layer never touches a `DbContext` or raw SQL.
- **Options Pattern** for configuration: JWT options and database options are bound from `appsettings.json` sections (`Jwt`, `Database`) through `.AddOptions<...>().Bind(...)`.
- **Serilog + global exception middleware** centralise structured logging and catch domain/application exceptions into JSON status codes.
- **Result pattern** (`Result<T>`, `ErrorType`) replaces try/catch in controllers.

## Getting Started

### Prerequisites

- .NET 8 SDK (or the `.NET 10` toolchain installed)
- PostgreSQL 16+ running or via Docker
- Docker Compose

### Build & Run

```bash
# Restore, build, and run unit tests
dotnet test

# Build API project
dotnet build TaskManager.API/TaskManager.API.csproj

# OR start API + PostgreSQL with one command
docker compose up
```

The `api` service will start on **<http://localhost:8080>** and the PostgreSQL container on **postgres:16-alpine**.

| Endpoint | Purpose |
| --- | --- |
| `GET http://localhost:8080/api/tasks?...` | Task list (paginated) for current user |
| `POST http://localhost:8080/api/tasks` | Create a task (`CreateTaskDto`) |
| `GET http://localhost:8080/api/tasks/{id}` | Get one task (`UserTaskDto`) |
| `PUT /api/tasks/{id}` | Update task (`UpdateTaskDto`) |
| `DELETE /api/tasks/{id}` | Soft delete task |
| `GET http://localhost:8080/api/tasks/user/{id}/report?period=day\|week\|month` | Report for a period (`TaskReportDto`: total, completed, pending, completion rate) |
| `POST http://localhost:8080/api/auth/register` | User registration (`RegisterDto`) |
| `POST http://localhost:8080/api/auth/login` | Login → returns access token + refresh token (JWT Bearer) |
| `POST http://localhost:8080/api/auth/refresh` | Refresh access token using a refresh token |
| `/health/live` / `/health/ready` | Health check endpoints (PostgreSQL readiness tag) |

Swagger UI is available at **<http://localhost:8080/swagger>** (the app auto‑redirects there).

## Testing

Unit tests live in `TaskManager.Application.Tests` using **xUnit** and **NSubstitute**:

```bash
dotnet test TaskManager.Application.Tests/TaskManager.Application.Tests.csproj
```

- **`AuthServiceTests`**: Registration conflict handling, email normalization, password hashing, login failure/success flows, and refresh token revocation/rotation.
- **`UserTaskServiceTests`**: Field normalization, domain exception propagation on invalid titles, soft-delete visibility, ownership checks (`NotFound` / `Forbidden`), update/delete persistence, and pagination clamping/page-count math.
- **Current scope / trade-offs**: Tests mock repositories and token generators rather than exercising EF Core migrations or HTTP routing; refresh token rotation is not yet wrapped in a transactional unit-of-work boundary.

## Docker Setup

- **db** – `postgres:16-alpine`, volume `pgdata`, health check `pg_isready`.
- **api** – built image from `Dockerfile`, depends on `db` (`condition: service_healthy`), ports 8080 → 8080.
- One command:

```bash
docker compose up        # PostgreSQL + API container
```

The `Dockerfile` builds the API with Release profile, then copies it into a final ASP.NET Core runtime image.

## Project Structure Overview

| Layer | Responsibility |
| --- | --- |
| **Domain** (`TaskManager.Domain`) | Entities: `User`, `UserTask`, `RefreshToken`; enums (`Status`, `Period`); validation rules; exceptions. |
| **Application** (`TaskManager.Application`) | DTOs (CRUD + report), mappers, services, results, constants, options binding from appsettings. |
| **Application Tests** (`TaskManager.Application.Tests`) | xUnit + NSubstitute unit tests for `AuthService` and `UserTaskService`. |
| **Infrastructure** (`TaskManager.Infrastructure`) | EF Core `DbContext`, repositories, security tokens (`JwtTokenGenerator`, `PasswordHasher`, `RefreshTokenGenerator`), DB/auth options, DI wiring. |
| **API** (`TaskManager.API`) | ASP.NET Core MVC controllers (`UserTasksController`, `AuthController`), Swagger/OpenAPI, JWT auth, health checks, global exception middleware. |

## Database (PostgreSQL)

- EF Core **Code‑First** migrations stored in `Infrastructure\Persistence\Migrations/` (`20261216144501_InitialCreate.cs`, snapshot).
- Entity IDs are `Guid`.
- Tables and columns use snake_case via `ApplySnakeCaseNaming`.
- Per‑entity configuration classes exist: `BaseEntityConfiguration`, `UserTaskConfiguration`, etc.
- Audit fields: `created_at`, `updated_at` on tasks; `expires_at`, `revoked_at` on refresh tokens.
- Soft delete: `UserTask.SetDeleted(true)` in `DeleteAsync`; `RefreshToken.Revoke()` sets `RevokedAt`.
- Performance: `.AsNoTracking()` on all reads; single filtered query with skip/take (no N+1).

## API Contracts

| Contract | Interface / Record |
| --- | --- |
| Auth | `IAuthService`, `AuthResponseDto`, `LoginDto`, `RegisterDto`, `RefreshTokenRequestDto` |
| Tasks | `ITaskRepository`, `IUserRepository`, `UserTaskRepository`, `ITaskService` (`CreateAsync`, `GetByIdAsync`, `GetPagedAsync`, …) |
| Refresh tokens | `IRefreshTokenRepository`, `IRefreshTokenGenerator`, `RefreshTokenRepository` |
| Health check responses | `HealthCheckResponse`, `HealthCheckEntryResponse` |

## AI Disclaimer

AI tools were used during the development of this project for:

- **Learning & research** (exploring Clean/Onion architecture, EF Core Code-First patterns, and JWT/refresh token flows).
- **Project structure & organization** (layering across Domain, Application, Infrastructure, and API).
- **Boilerplate & documentation** (scaffolding repetitive code, DTOs, configuration setups, test scaffolding, and drafting this README).

**Models used:**

- `Gemini`, learning, researching, help with project structure and creating boilerplate
- `LFM3-1.7B` README creation and project wide sanity check

All business logic, design decisions, tests, and final implementations were reviewed, adapted, and verified by me.

---
