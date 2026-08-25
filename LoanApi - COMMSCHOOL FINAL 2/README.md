# Loan API

A JWT-secured ASP.NET Core 8 Web API for managing loan applications, built for the
*Introduction to Programming* final project. It implements two roles — **Accountant**
and **User** — with role-based authorization, and covers the full lifecycle of a loan
application: submission, review, approval/rejection, and user blocking.

## Contents

- [Architecture](#architecture)
- [Tech stack](#tech-stack)
- [Project structure](#project-structure)
- [Getting started](#getting-started)
- [Default accountant account](#default-accountant-account)
- [Authentication](#authentication)
- [API reference](#api-reference)
- [Business rules recap](#business-rules-recap)
- [Error handling & responses](#error-handling--responses)
- [Logging](#logging)
- [Database & normalization](#database--normalization)
- [Running the tests](#running-the-tests)
- [Continuous Integration](#continuous-integration)
- [Manual testing](#manual-testing)
- [Design decisions / trade-offs](#design-decisions--trade-offs)

## Architecture

The solution follows **Clean Architecture** with strict one-way dependencies:

```
LoanApi.Domain          <-  no dependencies (entities, enums)
LoanApi.Application     <-  depends on Domain only (DTOs, interfaces, services, validators)
LoanApi.Infrastructure  <-  depends on Application + Domain (EF Core, JWT, hashing, logging)
LoanApi.Api             <-  depends on Application + Infrastructure (controllers, middleware, DI wiring)
LoanApi.Tests           <-  depends on all of the above (unit tests)
```

- **Controllers contain no business logic.** They only map HTTP <-> DTOs and call an
  `I...Service` interface.
- **Services** hold all business rules (ownership checks, blocking rules, status
  transitions) and depend only on **interfaces** (`IUnitOfWork`, `ICurrentUserService`,
  `ITokenService`, `IPasswordHasher`, `IAppLogger`) — never on EF Core or ASP.NET types.
  This is Dependency Inversion (the "D" in SOLID) in practice: `Application` defines the
  contracts, `Infrastructure` implements them.
- **Single-responsibility** interfaces/classes: one repository per aggregate, one
  validator per DTO, one exception type per HTTP-error category.
- **Open/closed**: adding a new loan rule means editing `LoanService` only; adding a new
  persistence provider means swapping `AddInfrastructure`'s `UseSqlite(...)` call — no
  other layer changes.

## Tech stack

| Concern              | Choice                                             |
|-----------------------|-----------------------------------------------------|
| Framework             | ASP.NET Core 8 Web API                             |
| ORM                   | Entity Framework Core 8 (SQLite provider by default) |
| Auth                  | JWT Bearer tokens, role-based `[Authorize(Roles=...)]` |
| Password hashing       | BCrypt.Net-Next                                    |
| Validation             | FluentValidation                                   |
| Logging                | Serilog (console + rolling file) **and** a DB-backed `IAppLogger` (writes to the `Logs` table) |
| API docs               | Swashbuckle / Swagger (OpenAPI 3), with a built-in "Authorize" button for JWTs |
| Tests                  | xUnit + Moq + EF Core InMemory provider            |

## Project structure

```
LoanApi.sln
src/
  LoanApi.Domain/
    Entities/            User, Accountant, Loan, LogEntry
    Enums/                UserRole, LoanType, LoanStatus, Currency
  LoanApi.Application/
    DTOs/                 Request/response models
    Interfaces/           Repository & service contracts
    Services/             AuthService, UserService, LoanService (business logic)
    Validators/            FluentValidation rules per DTO
    Common/Exceptions/     NotFoundException, ValidationAppException, ForbiddenAppException,
                           UnauthorizedAppException, ConflictAppException
  LoanApi.Infrastructure/
    Persistence/           AppDbContext, EF entity configurations, DbSeeder
    Repositories/          EF Core repository implementations + UnitOfWork
    Security/               JwtTokenService, BCryptPasswordHasher
    Logging/                AppLogger (DB-backed)
  LoanApi.Api/
    Controllers/            AuthController, UsersController, LoansController
    Middleware/              ExceptionHandlingMiddleware (global exception -> HTTP status mapping)
    Services/                 CurrentUserService (reads JWT claims)
    Program.cs
tests/
  LoanApi.Tests/            Unit tests for services + validators
```

## Getting started

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
# from the solution root
dotnet restore
dotnet build

# run the API (SQLite DB file + Logs are created automatically on first run)
dotnet run --project src/LoanApi.Api
```

The API starts at `http://localhost:5080` (see `src/LoanApi.Api/Properties/launchSettings.json`)
and opens **Swagger UI** at `http://localhost:5080/swagger` — from there you can register a
user, log in, click "Authorize", paste the returned token, and call every endpoint
interactively.

No external database server is required — the app uses a local SQLite file
(`loanapi.db`, created next to the executable) and creates its schema automatically on
startup (`DbSeeder.SeedAsync`). To use SQL Server instead, change the connection string
in `appsettings.json` and swap `UseSqlite(...)` for `UseSqlServer(...)` in
`LoanApi.Infrastructure/DependencyInjection.cs`.

**Note on the JWT signing key:** `appsettings.json` ships with a placeholder
`Jwt:SigningKey` for convenience while grading. For any real deployment, replace it (e.g.
via `dotnet user-secrets` or an environment variable) — never commit a real secret key.

## Default accountant account

The spec only requires **User** self-registration; Accountants are an internal role, so
one is seeded automatically the first time the app runs:

| Field    | Value             |
|----------|-------------------|
| Username | `accountant`      |
| Password | `Accountant123!`  |

Log in with these credentials via `POST /api/auth/login` to obtain an Accountant JWT and
exercise the Accountant-only endpoints.

## Authentication

1. `POST /api/auth/register` — creates a **User** and returns a JWT immediately.
2. `POST /api/auth/login` — works for **both** Users and Accountants (it checks the
   `Users` table, then the `Accountants` table) and returns a JWT.
3. Send the token on every subsequent request:
   `Authorization: Bearer <token>`

The JWT carries three claims: the caller's id (`sub` / `NameIdentifier`), `username`
(`Name`), and `role` (`Role` = `User` or `Accountant`), which `[Authorize(Roles = "...")]`
and the internal `ICurrentUserService` both read.

## API reference

All routes are prefixed with `/api`. Full request/response schemas are in Swagger; this
is the quick-reference summary. Enum fields (`loanType`, `currency`, `status`) are sent
and received as readable strings — e.g. `"loanType": "QuickLoan"`, `"currency": "GEL"`,
`"status": "Approved"` — not raw integers.

### Auth (`/api/auth`) — no token required

| Method | Route              | Description                                   |
|--------|--------------------|------------------------------------------------|
| POST   | `/auth/register`   | Register a new User. Body: first/last name, username, age, email, monthly income, password. Returns a JWT. |
| POST   | `/auth/login`      | Log in as a User or Accountant. Body: username, password. Returns a JWT. |

### Users (`/api/user`) — token required

| Method | Route                | Roles           | Description |
|--------|-----------------------|-----------------|--------------|
| GET    | `/user`               | Accountant      | List every registered user. |
| GET    | `/user/{id}`          | User (self only) / Accountant (any) | Get a user's profile by id. |
| PUT    | `/user/{id}`          | User (self only) | Update the caller's own profile (name, age, email, monthly income). |
| PATCH  | `/user/{id}/block`    | Accountant      | Block or unblock a user. Body: `isBlocked` (bool), optional `blockDurationHours` (int) for a time-boxed block that auto-lifts on the user's next login or loan request. |

### Loans (`/api/loan`) — token required

| Method | Route                  | Roles                | Description |
|--------|-------------------------|-----------------------|--------------|
| POST   | `/loan`                 | User                  | Submit a new loan application. Rejected with `403` if the caller is currently blocked. New loans start with status `Processing`. |
| GET    | `/loan`                 | Accountant             | List every loan in the system. |
| GET    | `/loan/mine`            | User                   | List the caller's own loans. |
| GET    | `/loan/{id}`            | User (own only) / Accountant (any) | Get a single loan by id. |
| PUT    | `/loan/{id}`            | User (own, only while `Processing`) / Accountant (any, any status) | Update a loan's type/amount/currency/period. |
| DELETE | `/loan/{id}`            | User (own, only while `Processing`) / Accountant (any, any status) | Delete a loan. |
| PATCH  | `/loan/{id}/status`     | Accountant              | Approve/reject/reset a loan's status. Users can never change a loan's status themselves. |

## Business rules recap

- A brand-new `User.IsBlocked` defaults to `false`.
- Only an **Accountant** can block/unblock a user, optionally for a fixed number of hours
  (`SetUserBlockedDto.BlockDurationHours`) — the block auto-expires and is lifted the next
  time that user logs in or attempts to create a loan.
- A **blocked** user cannot submit new loan requests (`403 Forbidden`).
- A **User** can view/update/delete only their **own** loans, and only while the loan's
  status is still `Processing`.
- A **User** can never change a loan's `Status` — only an **Accountant** can, via
  `PATCH /loan/{id}/status`.
- An **Accountant** can view, edit, or delete **any** user's loan regardless of its
  status.
- Unauthenticated requests to any endpoint other than `/auth/register` and `/auth/login`
  are rejected with `401 Unauthorized`.

## Error handling & responses

Every exception is caught centrally by `ExceptionHandlingMiddleware` — the API never
leaks a raw exception or stack trace to the client. Custom exception types map to
specific status codes:

| Exception                  | HTTP status |
|------------------------------|-------------|
| `ValidationAppException`     | 400 Bad Request (includes a field -> error-messages map) |
| `UnauthorizedAppException`   | 401 Unauthorized |
| `ForbiddenAppException`      | 403 Forbidden |
| `NotFoundException`          | 404 Not Found |
| `ConflictAppException`       | 409 Conflict |
| anything else (unexpected)   | 500 Internal Server Error, with only a generic message returned to the client (the real exception is logged, not exposed) |

Every error response has the shape:

```json
{
  "title": "Validation failed",
  "status": 400,
  "errors": { "Amount": ["'Amount' must be greater than '0'."] },
  "detail": "One or more validation errors occurred.",
  "traceId": "0HN..."
}
```

## Logging

Two complementary layers, both wired up automatically:

1. **Serilog** — structured request/infrastructure logs to console and a rolling file
   under `logs/`.
2. **`IAppLogger` (DB-backed)** — meaningful business events (registrations, logins,
   loan created/updated/deleted, status changes, blocking) are written to the `Logs`
   table, satisfying the "store logs in the database" requirement. Errors caught by the
   global middleware are logged here too, with the exception detail attached.

## Database & normalization

`User`, `Accountant`, and `Loan` are stored as three separate, properly related tables
(`Loan.UserId` is a foreign key into `Users`) — a user's profile is never duplicated onto
loan rows, satisfying the normalization requirement. `Logs` is a fourth, independent
table. See `LoanApi.Infrastructure/Persistence/Configurations` for the exact EF Core
mapping (unique indexes on `Username`/`Email`, `decimal(18,2)` for money columns, enums
stored as strings for readability).

## Running the tests

```bash
dotnet test
```

The suite has three layers:

1. **Service unit tests** (`Services/`) — `AuthService`, `UserService`, `LoanService`
   exercised against a real `AppDbContext` backed by EF Core's InMemory provider, so
   repository + business-rule logic run together. Covers registration/login success &
   failure, ownership checks, "blocked user can't request a loan", "User can only edit
   while Processing" vs. "Accountant can always edit", and "only an Accountant can
   change status".
2. **Security unit tests** (`Security/`) — `JwtTokenService` (correct claims, issuer,
   expiry, unique `jti` per call) and `BCryptPasswordHasher` (hash/verify round-trip,
   salting, wrong-password rejection).
3. **HTTP integration tests** (`Integration/`) — `CustomWebApplicationFactory` boots the
   *real* `Program.cs` pipeline (middleware, JWT auth, controllers, exception handling)
   against a private in-memory SQLite database, migrated with the actual
   `InitialCreate` migration. Tests send genuine HTTP requests via `HttpClient` and
   assert on status codes end-to-end: register → login → create loan → accountant
   approves → owner can no longer edit → accountant still can; 401 with no token; 403
   for cross-role and cross-user access; blocking a user then confirming they can't
   apply for a loan; etc.

Validators also have dedicated tests (`Validators/`).

## Continuous Integration

`.github/workflows/ci.yml` restores, builds, and runs the full test suite on every push
and pull request via GitHub Actions.

## Manual testing

`requests.http` at the repo root has ready-to-run requests (register, login, create
loan, approve, block a user, ...) for VS Code's **REST Client** extension, as an
alternative to Swagger UI.

## Design decisions / trade-offs

- **SQLite by default** instead of SQL Server, so the project runs with zero external
  setup (`dotnet run` just works). Swapping to SQL Server is a one-line provider change
  (see [Getting started](#getting-started)).
- **Real EF Core migrations** (`Infrastructure/Migrations/InitialCreate`) are applied via
  `Database.MigrateAsync()` on startup — no manual `dotnet ef database update` step
  needed to run the app. If you add or change an entity, generate the next migration the
  normal way: `dotnet ef migrations add <Name> -p src/LoanApi.Infrastructure -s src/LoanApi.Api`.
- **Hand-written mapping** (`MappingExtensions`) instead of AutoMapper, to keep the
  dependency list small — entities are simple enough that reflection-based mapping isn't
  needed.
- **Accountant login without self-registration**: the spec doesn't ask for an Accountant
  registration endpoint, so one Accountant is seeded on first run (see
  [Default accountant account](#default-accountant-account)); `POST /api/auth/login`
  checks both tables transparently.
