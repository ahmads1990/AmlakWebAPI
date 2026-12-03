# 🏢 Amlak Web API — Property Management & Real Estate Operations

<div align="center">

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server%202022-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Scalar](https://img.shields.io/badge/Scalar-OpenAPI%203.1-000000?style=for-the-badge&logo=openapiinitiative&logoColor=white)
![Tests](https://img.shields.io/badge/Tests-211%20Passing-brightgreen?style=for-the-badge)

**A real estate and property operations Web API built with .NET 10, Clean Architecture, EF Core, SQL Server 2022, and Scalar OpenAPI.**

🌐 **[Live API Docs (Scalar)](https://amlak.runasp.net/scalar/v1)** • 🖥️ **[Live Frontend (AmlakReact)](https://amlak.ahmadkhaled.online/)**

[Overview](#-overview) • [Features](#-features) • [Architecture](#-architecture) • [Tech Stack](#-tech-stack) • [Database](#-database) • [Getting Started](#-getting-started) • [API Documentation](#-api-documentation) • [Authentication Flow](#-authentication-flow) • [Testing](#-testing)

</div>

---

## 📖 Overview

**Amlak Web API** powers end-to-end property portfolio operations: multi-currency building and unit tracking, tenant dossiers, lease lifecycle management with 1-click renewals, monthly rent roll ledgers, vendor dispatch and maintenance ticketing, operating expense and Net Operating Income (NOI) tracking, public rental application intake, and an executive analytics dashboard normalized to USD.

- 🌐 **Live API Docs (Scalar)**: [https://amlak.runasp.net/scalar/v1](https://amlak.runasp.net/scalar/v1)
- 🖥️ **Live Frontend**: [https://amlak.ahmadkhaled.online/](https://amlak.ahmadkhaled.online/)
- 🔗 **Frontend Companion**: Built to pair with [AmlakReact](https://github.com/ahmads1990/AmlakReact).

### 🌟 Key Highlights

- 🏛️ **Clean Architecture (4 Projects)** — `Amlak.Domain` (zero external dependencies) → `Amlak.Application` → `Amlak.Infrastructure` → `Amlak.API` (`13` concrete REST controllers), plus `Amlak.UnitTests`.
- 🗄️ **Isolated SQL Server Schema** — All `12` domain entity tables (`amlak.*`) and `amlak.__EFMigrationsHistory` are isolated under the dedicated **`amlak`** schema via `AppDbContext.Schema`.
- 📑 **Lease Lifecycle & 1-Click Renewal** — Overlapping active-lease protection, early termination with unit status transitions, and 1-click lease renewal supporting percentage escalation or custom rent amounts.
- 💰 **Rent Roll Ledger & Partial Payments** — Installment tracking (`Pending`, `Paid`, `PartiallyPaid`, `Overdue`, `Cancelled`), receipt generation, collection rate summaries, and batch overdue auditing.
- 🔧 **Automated Maintenance-to-Expense Pipeline** — Resolving a maintenance work order with an actual cost automatically creates or updates a linked `PropertyExpense` under `MaintenanceRepair`.
- 📋 **Public Intake & 1-Click Application Approval** — Unauthenticated applicant submission (`POST /api/public/applications`) paired with an admin review workflow and 1-click approval that creates/links the `Tenant`, generates an active `Lease` with its monthly `RentPayment` schedule, and marks the `Unit` as `Occupied`.
- 💱 **Multi-Currency Normalization (USD Base)** — Supports native property currencies (`AED`, `GBP`, `EUR`, `SAR`, `EGP`, `KWD`, `QAR`, `BHD`, `OMR`, `USD`) with direct, inverse, and USD cross-rate lookup.
- 📊 **Executive Dashboard & Property Health Scorecards** — Action Radar (overdue payments, 30/60-day expiring leases, emergency/unassigned tickets, vacant/turnover units), USD-normalized cash flow trends, daily vacancy-loss tracking, and 0–100 (`A`/`B`/`C`/`F`) property scorecards.
- 🐳 **Container Ready** — Multi-stage `.NET 10` `Dockerfile` and `docker-compose.yml` orchestrating SQL Server 2022 (with healthcheck gating) and automatic startup migrations/demo seeding.
- 🧪 **Automated Testing** — `211` passing unit tests covering services, FluentValidation validators, security helpers, and domain invariants.

---

## 📑 Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Architecture](#-architecture)
- [Tech Stack](#-tech-stack)
- [Database](#-database)
- [Getting Started](#-getting-started)
  - [Prerequisites](#prerequisites)
  - [Running with Docker Compose (Recommended)](#running-with-docker-compose-recommended)
  - [Local CLI Development](#local-cli-development)
  - [Default Demo Credentials](#-default-demo-credentials)
- [API Documentation](#-api-documentation)
- [Authentication Flow](#-authentication-flow)
- [Configuration](#-configuration)
- [Project Structure](#-project-structure)
- [Testing](#-testing)
- [Contributing](#-contributing)
- [Author](#-author)

---

## ✨ Features [🔼](#-table-of-contents)

### 🏢 Property & Unit Portfolio
- Multi-property management across residential apartments, commercial retail, single-family homes, mixed-use developments, villas, office buildings, and industrial warehouses.
- Unit inventory tracking with statuses (`Available`, `Occupied`, `Turnover`, `UnderMaintenance`), floor plans, bedrooms/bathrooms, square footage, asking rent, and `VacantSince` timestamps.
- Deep-dive unit drawer metrics (`GET /api/units/{id}/drawer`) calculating cumulative vacancy loss.

### 📄 Lease Lifecycle & 1-Click Renewal
- Lease agreements linking units and tenants with overlap validation for active date ranges.
- Automatic transition of leased units to `Occupied` on activation, and configurable unit status (`Turnover`, `Available`, etc.) upon termination.
- **1-Click Renewal (`POST /api/leases/{id}/renew`)**: Marks the prior lease `Renewed` and creates a consecutive `Active` lease using either `EscalationPercentage` or an explicit `NewMonthlyRent`.

### 💰 Rent Roll & Operating Expenses
- Queryable rent roll ledger filtered by property, unit, tenant, lease, status, and due-date range.
- Partial and full payment settlement (`POST /api/rentroll/payments`) with balance recalculation and receipt references.
- Operating expense tracking across 10 categories (`MaintenanceRepair`, `Utilities`, `PropertyTax`, `Insurance`, `ManagementFee`, `MarketingAdvertising`, `LegalProfessional`, `CleaningTurnover`, `CapitalImprovement`, `Other`) plus NOI calculation (`GET /api/expenses/noi`).

### 🔧 Maintenance & Vendor Directory
- Contractor directory segmented by trade specialty (`Plumbing`, `Electrical`, `HVAC`, `Carpentry`, `Painting`, `Cleaning`, `Roofing`, `ApplianceRepair`, `PestControl`, `GeneralContractor`, `Other`) and ratings.
- Maintenance work orders with priority levels (`Low`, `Medium`, `High`, `Emergency`) and status workflow (`Reported` → `Assigned` → `InProgress` / `OnHold` → `Resolved` / `Closed` / `Cancelled`).
- Resolving a ticket with `actualCost > 0` automatically records or updates the corresponding `PropertyExpense`.

### 📋 Public Applications & Executive Analytics
- Public submission endpoint (`POST /api/public/applications`) for vacant or turnover units.
- Admin review pipeline (`GET /api/applications`, `PUT /api/applications/{id}/status`, `POST /api/applications/{id}/approve`, `POST /api/applications/{id}/reject`).
- Executive KPIs across `/api/dashboard/overview`, `/action-radar`, `/cashflow`, `/vacancy-loss`, and `/scorecards`.

---

## 🏛️ Architecture [🔼](#-table-of-contents)

Amlak Web API follows **Clean Architecture** with strict inward dependency flow and a **Pure Result Pattern** (`ServiceEnums` mapped to `ApiErrorCode` via `ServiceResultExtensions`) instead of throwing exceptions for expected business-rule failures.

```
┌─────────────────────────────────────────────────────────────────────────┐
│                                Amlak.API                                │  Presentation Layer
│   13 REST Controllers • GlobalExceptionHandlerMiddleware                │
│   TransactionMiddleware • Scalar OpenAPI 3.1 • Serilog • CORS           │
└────────────────────────────────────┬────────────────────────────────────┘
                                     │ depends on
┌────────────────────────────────────▼────────────────────────────────────┐
│                            Amlak.Application                            │  Application Layer
│   Service Interfaces • DTOs • FluentValidation Validators               │
│   Mapster MappingConfig • Operation Result Enums                        │
└────────────────────────────────────┬────────────────────────────────────┘
                                     │ depends on
┌────────────────────────────────────▼────────────────────────────────────┐
│                              Amlak.Domain                               │  Core Domain Layer
│   BaseModel • 12 Domain Entities • Enumeration & Role/Policy Constants  │
│                    (Zero External NuGet Dependencies)                   │
└────────────────────────────────────▲────────────────────────────────────┘
                                     │ implemented by
┌────────────────────────────────────┴────────────────────────────────────┐
│                          Amlak.Infrastructure                           │  Data & External Services
│   AppDbContext (Schema: "amlak") • Fluent Configurations • Migrations   │
│   AppDbSeeder • Domain Services • BCrypt PasswordHelper • JWT TokenHelper│
└─────────────────────────────────────────────────────────────────────────┘
```

| Layer | Responsibility | Dependencies |
| :--- | :--- | :--- |
| **`Amlak.Domain`** | Core entities (`12` entities), `BaseModel` audit/soft-delete fields, domain enums, role/policy constants | *None (Pristine Core)* |
| **`Amlak.Application`** | Service contracts (`I*Service`), request/response DTOs, `MappingConfig`, FluentValidation validators, result enums | `Amlak.Domain` |
| **`Amlak.Infrastructure`** | `AppDbContext` (isolated `amlak` schema, global soft-delete filters & audit tracking), EF Core migrations, `AppDbSeeder`, concrete services, `PasswordHelper` (BCrypt), `TokenHelper` (JWT + refresh tokens) | `Amlak.Application`, `Amlak.Domain` |
| **`Amlak.API`** | `13` REST controllers + `BaseController`, `ApiResponse<T>` envelopes, `TransactionMiddleware`, `GlobalExceptionHandlerMiddleware`, Serilog, CORS, Scalar OpenAPI | `Amlak.Application`, `Amlak.Infrastructure` |
| **`Amlak.UnitTests`** | `211` automated unit tests covering services, validators, security helpers, and domain invariants | All 4 projects |

### 🔄 Request Pipeline (`Amlak.API/Program.cs`)
1. `GlobalExceptionHandlerMiddleware` — Catches unhandled exceptions and returns a standardized JSON `ErrorResponse<object>`.
2. `UseSerilogRequestLogging` — Structured console request logging.
3. `MapOpenApi` & `MapScalarApiReference` — Serves OpenAPI spec and Scalar UI at `/scalar/v1` (with `/` and `/scalar` redirecting to `/scalar/v1`).
4. `UseHttpsRedirection` & `UseCors("FrontendPolicy")` — Applies configured `AllowedOrigins`.
5. `UseAuthentication` & `UseAuthorization` — Validates JWT bearer tokens.
6. `TransactionMiddleware` — Wraps mutating requests (`POST`, `PUT`, `DELETE`, `PATCH`) in a database transaction that commits on `2xx` and rolls back on non-`2xx` or exceptions.

---

## 💻 Tech Stack [🔼](#-table-of-contents)

| Technology | Version | Purpose |
| :--- | :--- | :--- |
| **.NET / ASP.NET Core** | `10.0` | Web API runtime & hosting framework |
| **C#** | `14` | Primary strongly-typed language |
| **Entity Framework Core & SQL Server** | `10.0.11` / `2022` | ORM, code-first migrations (`amlak` schema), global soft-delete filters |
| **Scalar.AspNetCore & OpenAPI** | `2.16.20` / `10.0.11` | Interactive OpenAPI 3.1 documentation (`/scalar/v1`) |
| **Serilog.AspNetCore** | `10.0.0` | Structured request & application console logging |
| **JWT Bearer & `System.IdentityModel.Tokens.Jwt`** | `10.0.11` / `8.22.0` | Stateless HMAC-SHA256 access tokens & rotating refresh tokens |
| **BCrypt.Net-Next** | `4.2.0` | Password hashing (work factor `12`) |
| **Mapster** | `10.0.11` | Object-to-object DTO projection & mapping |
| **FluentValidation** | `12.1.1` | Declarative request DTO validation rules |
| **xUnit, NSubstitute, FluentAssertions** | `2.9.3` / `6.2.0` / `8.10.0` | `211` unit tests with EF Core InMemory (`10.0.11`) |
| **Docker & Docker Compose** | Multi-stage | Containerized build/runtime and SQL Server 2022 orchestration |

---

## 🗄️ Database [🔼](#-table-of-contents)

EF Core manages **12 domain entities** with code-first migrations under `Amlak.Infrastructure/Migrations/`, global soft-delete query filters (`!Deleted`), and automatic UTC `CreatedDate`/`UpdatedDate` tracking on every `BaseModel` entity.

### Isolated `amlak` SQL Server Schema
All application tables and EF Core's migration history are isolated in the dedicated **`amlak`** schema so Amlak can safely coexist alongside other applications on a shared SQL Server instance:
- **`AppDbContext.Schema = "amlak"`** (`Amlak.Infrastructure/Data/AppDbContext.cs`): Configures `modelBuilder.HasDefaultSchema(Schema)` so every entity table resolves as `amlak.*` (`amlak.Properties`, `amlak.Units`, `amlak.Leases`, `amlak.Users`, `amlak.RefreshTokens`, etc.).
- **Migration History Table** (`Amlak.Infrastructure/Extensions/ServiceExtensions.cs`): Configures `sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", AppDbContext.Schema)` so EF Core tracks applied migrations in `amlak.__EFMigrationsHistory`.

```mermaid
erDiagram
    AppUser {
        int Id PK
        string FullName
        string Email
        string PasswordHash
        string Role
        string PhoneNumber
        bool IsActive
        bool Deleted
    }
    RefreshToken {
        int Id PK
        int UserId FK
        string Token
        datetime ExpiryDate
        bool IsRevoked
        string ReplacedByToken
    }
    Property {
        int Id PK
        string Name
        string Code
        int Type
        string NativeCurrency
        string Address
        string City
        string Country
        int TotalUnitsCount
    }
    Unit {
        int Id PK
        int PropertyId FK
        string UnitNumber
        int Type
        int Status
        int Floor
        decimal SizeSqFt
        int Bedrooms
        int Bathrooms
        decimal AskingRent
        datetime VacantSince
    }
    Tenant {
        int Id PK
        string FirstName
        string LastName
        string Email
        string PhoneNumber
        string NationalId
        int Status
    }
    Lease {
        int Id PK
        int UnitId FK
        int TenantId FK
        datetime StartDate
        datetime EndDate
        decimal MonthlyRent
        decimal SecurityDeposit
        int PaymentDueDay
        int Status
    }
    RentPayment {
        int Id PK
        int LeaseId FK
        datetime BillingPeriodStart
        datetime BillingPeriodEnd
        datetime DueDate
        decimal ExpectedAmount
        decimal PaidAmount
        decimal Balance
        datetime PaymentDate
        int Status
        int PaymentMethod
    }
    Vendor {
        int Id PK
        string CompanyName
        string ContactPerson
        string Email
        string PhoneNumber
        int Specialty
        decimal Rating
        bool IsActive
    }
    MaintenanceTicket {
        int Id PK
        int PropertyId FK
        int UnitId FK
        int TenantId FK
        int AssignedVendorId FK
        string Title
        int Category
        int Priority
        int Status
        decimal EstimatedCost
        decimal ActualCost
        datetime ReportedDate
        datetime ResolutionDate
    }
    PropertyExpense {
        int Id PK
        int PropertyId FK
        int UnitId FK
        int MaintenanceTicketId FK
        int VendorId FK
        string Title
        int Category
        decimal Amount
        datetime ExpenseDate
    }
    RentalApplication {
        int Id PK
        int PropertyId FK
        int UnitId FK
        string ApplicantFirstName
        string ApplicantLastName
        string Email
        decimal AnnualIncome
        datetime PreferredMoveInDate
        int LeaseTermMonths
        int Status
        int GeneratedTenantId FK
        int GeneratedLeaseId FK
    }
    CurrencyRate {
        int Id PK
        string SourceCurrency
        string TargetCurrency
        decimal ExchangeRate
        datetime EffectiveDate
    }

    AppUser ||--o{ RefreshToken : owns
    Property ||--o{ Unit : contains
    Property ||--o{ MaintenanceTicket : logs
    Property ||--o{ PropertyExpense : incurs
    Property ||--o{ RentalApplication : receives
    Unit ||--o{ Lease : associates
    Unit ||--o{ MaintenanceTicket : reports
    Unit ||--o{ PropertyExpense : attributes
    Unit ||--o{ RentalApplication : targets
    Tenant ||--o{ Lease : signs
    Tenant ||--o{ MaintenanceTicket : submits
    Lease ||--o{ RentPayment : schedules
    Vendor ||--o{ MaintenanceTicket : assigned_to
    Vendor ||--o{ PropertyExpense : billed_by
    MaintenanceTicket ||--o| PropertyExpense : generates
    RentalApplication ||--o| Tenant : converts_to
    RentalApplication ||--o| Lease : creates
```

---

## 🚀 Getting Started [🔼](#-table-of-contents)

### Prerequisites

| Tool | Version | Notes |
| :--- | :--- | :--- |
| **[.NET SDK](https://dotnet.microsoft.com/download)** | `10.0` | Required for local CLI build, run, and tests |
| **[Docker Desktop](https://www.docker.com/products/docker-desktop)** | Compose v2 | *(Recommended)* Spins up the API and SQL Server 2022 together |
| **[SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)** | `2022` / LocalDB / Express | Required only for non-Docker local runs |

---

### Running with Docker Compose (Recommended)

`docker-compose.yml` builds the 3-stage `.NET 10` image (`Dockerfile`) and starts SQL Server 2022 (`sqlserver` on port `1433`, healthcheck-gated) alongside `Amlak.API` (`api` on port `5000`):

```bash
git clone https://github.com/ahmads1990/AmlakWebAPI.git
cd AmlakWebAPI
docker compose up -d --build
```

What happens on startup:
1. `sqlserver` initializes and passes its `sqlcmd` healthcheck (`SELECT 1`).
2. `api` starts on `http://localhost:5000` with `ASPNETCORE_ENVIRONMENT=Development` and connects to `Server=sqlserver,1433;Database=AmlakDB`.
3. `AppDbSeeder` automatically applies all pending EF Core migrations into the `amlak` schema and seeds demo data across 3 properties (`Sunset Heights` in Dubai `AED`, `Mayfair Court` in London `GBP`, `Nile Plaza` in Cairo `USD`), 32 units, tenants, leases, rent roll installments, vendors, maintenance tickets, expenses, currency rates, and rental applications.

Verify the running stack:
- **Interactive Scalar API UI**: [http://localhost:5000/scalar/v1](http://localhost:5000/scalar/v1)
- **OpenAPI JSON Specification**: [http://localhost:5000/openapi/v1.json](http://localhost:5000/openapi/v1.json)
- **Root Redirect**: [http://localhost:5000/](http://localhost:5000/) redirects to `/scalar/v1`

To stop and remove containers (add `-v` if you also want to reset the SQL volume):
```bash
docker compose down
```

---

### Local CLI Development

1. **Clone the repository**:
   ```bash
   git clone https://github.com/ahmads1990/AmlakWebAPI.git
   cd AmlakWebAPI
   ```

2. **Configure local settings**:
   Use `Amlak.API/appsettings.json.example` as a reference and set your local connection string, JWT signing key (minimum 32 characters), and `AllowedOrigins` via `dotnet user-secrets` or environment variables:
   ```bash
   dotnet user-secrets init --project Amlak.API
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=AmlakDB;Integrated Security=True;TrustServerCertificate=True" --project Amlak.API
   dotnet user-secrets set "JwtSettings:SecretKey" "YOUR_LOCAL_DEV_JWT_KEY_AT_LEAST_32_CHARS" --project Amlak.API
   ```

3. **Restore and build**:
   ```bash
   dotnet restore
   dotnet build
   ```

4. **Run the API**:
   ```bash
   dotnet run --project Amlak.API
   ```
   Using `Amlak.API/Properties/launchSettings.json`:
   - `http` profile: `http://localhost:5000/scalar/v1`
   - `https` profile (`--launch-profile https`): `https://localhost:7001/scalar/v1`

---

### 🔑 Default Demo Credentials

Seeded automatically on first startup by `AppDbSeeder.SeedAdminUserAsync` (`Amlak.Infrastructure/Data/AppDbSeeder.cs`) if the account does not already exist:

| Role | Email | Password | Description |
| :--- | :--- | :--- | :--- |
| `Admin` | `admin@amlak.com` | `Admin@123456` | Full administrative access across all portfolio, lease, financial, and application endpoints |

> ⚠️ **Security Note:** Replace the seeded demo credentials and `JwtSettings:SecretKey` before deploying to any shared or production environment.

---

## 📡 API Documentation [🔼](#-table-of-contents)

Interactive schemas, request bodies, and try-it-out tools are served by **Scalar OpenAPI 3.1** at **`https://amlak.runasp.net/scalar/v1`** (live deployment) and **`/scalar/v1`** locally.

### Standard Response Envelopes

All `13` REST controllers return one of three envelope models under `Amlak.API/Models/Responses/`:
- **`SuccessResponse<T>`**: `{ "success": true, "data": ..., "message": "...", "errorCode": 0, "timestamp": "..." }`
- **`PaginatedResponse<T>`**: extends `ApiResponse<IReadOnlyList<T>>` with `pageIndex`, `pageSize`, `totalCount`, and `totalPages`
- **`ErrorResponse<T>`**: `{ "success": false, "data": null, "message": "...", "errorCode": 3002, "timestamp": "..." }`

---

### Authentication (`/api/auth`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Public | Authenticate user and return JWT access + refresh tokens |
| `POST` | `/api/auth/register` | Public | Register a new user account and return tokens |
| `POST` | `/api/auth/refresh-token` | Public | Rotate refresh token and issue a new JWT access token |
| `POST` | `/api/auth/revoke-token` | Bearer | Revoke an active refresh token |

### Properties (`/api/properties`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/properties` | Bearer | Paginated/filtered list of properties |
| `GET` | `/api/properties/{id}` | Bearer | Get property details by ID |
| `POST` | `/api/properties` | Bearer | Create a new property (`201 Created`) |
| `PUT` | `/api/properties/{id}` | Bearer | Update property details |
| `DELETE` | `/api/properties/{id}` | Bearer | Soft-delete property |
| `GET` | `/api/properties/{id}/summary` | Bearer | Property summary view |

### Units (`/api/units`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/units` | Bearer | Paginated/filtered list of units |
| `GET` | `/api/units/{id}` | Bearer | Get unit details by ID |
| `POST` | `/api/units` | Bearer | Create a unit under a property (`201 Created`) |
| `PUT` | `/api/units/{id}` | Bearer | Update unit specifications and asking rent |
| `DELETE` | `/api/units/{id}` | Bearer | Soft-delete a unit (blocked if `Occupied`) |
| `PATCH` | `/api/units/{id}/status` | Bearer | Transition unit status (`Available`, `Occupied`, `Turnover`, `UnderMaintenance`) |
| `GET` | `/api/units/{id}/drawer` | Bearer | Deep-dive unit drawer summary with vacancy loss ticker |

### Tenants (`/api/tenants`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/tenants` | Bearer | Paginated/filtered list of tenants |
| `GET` | `/api/tenants/{id}` | Bearer | Get tenant details by ID |
| `POST` | `/api/tenants` | Bearer | Create tenant profile (`201 Created`) |
| `PUT` | `/api/tenants/{id}` | Bearer | Update tenant profile |
| `DELETE` | `/api/tenants/{id}` | Bearer | Soft-delete tenant profile |

### Leases (`/api/leases`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/leases` | Bearer | Paginated/filtered list of lease agreements |
| `GET` | `/api/leases/{id}` | Bearer | Get lease details by ID |
| `POST` | `/api/leases` | Bearer | Create lease agreement with overlap guard (`201 Created`) |
| `PUT` | `/api/leases/{id}` | Bearer | Update lease agreement |
| `POST` | `/api/leases/{id}/terminate` | Bearer | Terminate active lease and update unit status |
| `POST` | `/api/leases/{id}/renew` | Bearer | **1-Click Renewal**: renew lease with escalation % or custom rent (`201 Created`) |

### Rent Roll & Payments (`/api/rentroll`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/rentroll` | Bearer | Paginated/filtered rent roll ledger |
| `GET` | `/api/rentroll/lease/{leaseId}` | Bearer | Full payment schedule for a specific lease |
| `GET` | `/api/rentroll/payments/{id}` | Bearer | Get a single rent payment record |
| `POST` | `/api/rentroll/payments` | Bearer | Record full or partial rent payment (`RecordPaymentDto`) |
| `GET` | `/api/rentroll/summary` | Bearer | Aggregated expected, collected, outstanding, and overdue metrics |
| `POST` | `/api/rentroll/mark-overdue` | Bearer | Audit past-due pending/partial records and mark `Overdue` |

### Operating Expenses (`/api/expenses`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/expenses` | Bearer | Paginated/filtered operating expenses |
| `GET` | `/api/expenses/{id}` | Bearer | Get expense details by ID |
| `POST` | `/api/expenses` | Bearer | Record a new property operating expense (`201 Created`) |
| `PUT` | `/api/expenses/{id}` | Bearer | Update an existing expense record |
| `DELETE` | `/api/expenses/{id}` | Bearer | Soft-delete an expense record |
| `GET` | `/api/expenses/noi` | Bearer | Calculate Net Operating Income (`Revenue - Expenses`) by property/year/month |

### Maintenance & Vendors (`/api/maintenance`, `/api/vendors`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/maintenance` | Bearer | Paginated/filtered maintenance tickets |
| `GET` | `/api/maintenance/{id}` | Bearer | Get maintenance ticket details by ID |
| `POST` | `/api/maintenance` | Bearer | Submit a new maintenance work order (`201 Created`) |
| `PUT` | `/api/maintenance/{id}` | Bearer | Update maintenance ticket details |
| `POST` | `/api/maintenance/{id}/assign` | Bearer | Assign a vendor, scheduled date, and estimated cost |
| `POST` | `/api/maintenance/{id}/status` | Bearer | Update ticket workflow status |
| `POST` | `/api/maintenance/{id}/resolve` | Bearer | Resolve ticket with actual cost (auto-creates/updates `PropertyExpense`) |
| `DELETE` | `/api/maintenance/{id}` | Bearer | Soft-delete a maintenance ticket |
| `GET` | `/api/vendors` | Bearer | Paginated/filtered vendor directory |
| `GET` | `/api/vendors/{id}` | Bearer | Get vendor details by ID |
| `POST` | `/api/vendors` | Bearer | Register a new vendor (`201 Created`) |
| `PUT` | `/api/vendors/{id}` | Bearer | Update vendor profile |
| `DELETE` | `/api/vendors/{id}` | Bearer | Soft-delete a vendor |

### Public & Admin Rental Applications (`/api/public/applications`, `/api/applications`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/public/applications` | Public | Submit prospective tenant rental application (`201 Created`) |
| `GET` | `/api/applications` | Bearer | Paginated/filtered list of submitted applications |
| `GET` | `/api/applications/{id}` | Bearer | Get full application dossier by ID |
| `PUT` | `/api/applications/{id}/status` | Bearer | Update review status and notes |
| `POST` | `/api/applications/{id}/approve` | Bearer | **1-Click Approval**: create/link tenant, create active lease + rent schedule, occupy unit |
| `POST` | `/api/applications/{id}/reject` | Bearer | Reject application with formal rejection reason |

### Currencies & Executive Dashboard (`/api/currencies`, `/api/dashboard`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/currencies/rates` | Bearer | List active exchange rates against USD base |
| `GET` | `/api/currencies/rate` | Bearer | Query exchange rate for `sourceCurrency` → `targetCurrency` |
| `POST` | `/api/currencies/convert` | Bearer | Convert monetary amount between currencies |
| `POST` | `/api/currencies/rates` | Bearer | Create or update an exchange rate |
| `GET` | `/api/dashboard/overview` | Bearer | Consolidated overview (Action Radar, Cash Flow, Vacancy Loss, Scorecards) |
| `GET` | `/api/dashboard/action-radar` | Bearer | Overdue payments, 30/60-day expiring leases, urgent/unassigned tickets, vacancies |
| `GET` | `/api/dashboard/cashflow` | Bearer | USD-normalized expected vs collected rent, expenses, and 12-month trends |
| `GET` | `/api/dashboard/vacancy-loss` | Bearer | Cumulative daily vacancy loss across vacant/turnover units in USD |
| `GET` | `/api/dashboard/scorecards` | Bearer | Algorithmic property health scores (`0-100`, grade `A`/`B`/`C`/`F`) |

---

## 🔒 Authentication Flow [🔼](#-table-of-contents)

Amlak Web API uses stateless **JWT Bearer** access tokens (HMAC-SHA256) paired with database-tracked, rotating **Refresh Tokens** stored in `amlak.RefreshTokens`.

```mermaid
sequenceDiagram
    autonumber
    participant Client as Client (AmlakReact / Scalar)
    participant API as Amlak.API (AuthController & JWT Middleware)
    participant Auth as AuthService & TokenHelper
    participant DB as SQL Server (amlak.Users & amlak.RefreshTokens)

    Note over Client,DB: 1. Login / Registration
    Client->>API: POST /api/auth/login (or /register)
    API->>Auth: Validate credentials (BCrypt)
    Auth->>DB: Verify AppUser & persist new RefreshToken
    DB-->>Auth: User + RefreshToken saved
    Auth-->>API: AuthResponseDto { accessToken, refreshToken }
    API-->>Client: 200 OK (SuccessResponse)

    Note over Client,DB: 2. Authorized API Requests
    Client->>API: GET /api/properties (Authorization: Bearer accessToken)
    API->>API: Validate JWT signature, issuer, audience & lifetime
    API-->>Client: 200 OK (or 401 Unauthorized when expired)

    Note over Client,DB: 3. Refresh Token Rotation
    Client->>API: POST /api/auth/refresh-token { refreshToken }
    API->>Auth: Validate active, non-revoked RefreshToken
    Auth->>DB: Revoke old token (ReplacedByToken) & save new RefreshToken
    DB-->>Auth: Rotation committed
    Auth-->>API: New { accessToken, refreshToken }
    API-->>Client: 200 OK (SuccessResponse)

    Note over Client,DB: 4. Logout / Token Revocation
    Client->>API: POST /api/auth/revoke-token (Bearer + { refreshToken })
    API->>Auth: Mark RefreshToken as IsRevoked = true
    Auth->>DB: Update amlak.RefreshTokens
    DB-->>Auth: Revoked
    API-->>Client: 200 OK (Token revoked)
```

---

## ⚙️ Configuration [🔼](#-table-of-contents)

Use `Amlak.API/appsettings.json.example` as the template structure. In production or Docker Compose, override sensitive values via **.NET User Secrets** or environment variables (`__` separates nested keys):

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "AllowedOrigins": [
    "http://localhost:5173",
    "http://localhost:3000",
    "http://localhost:4173"
  ],
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=AmlakDB;User Id=YOUR_DB_USER;Password=YOUR_DB_PASSWORD;TrustServerCertificate=True"
  },
  "JwtSettings": {
    "SecretKey": "YOUR_SUPER_SECRET_JWT_KEY_MINIMUM_32_CHARACTERS_LONG_PLACEHOLDER!",
    "Issuer": "AmlakWebAPI",
    "Audience": "AmlakClient",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

Key environment variables supported by ASP.NET Core configuration:
- `ASPNETCORE_ENVIRONMENT` (`Development` or `Production`)
- `ASPNETCORE_URLS` (e.g. `http://+:5000`)
- `ConnectionStrings__DefaultConnection`
- `JwtSettings__SecretKey`
- `AllowedOrigins__0`, `AllowedOrigins__1`, ...

---

## 📂 Project Structure [🔼](#-table-of-contents)

```text
AmlakWebAPI/
├── Amlak.API/                        # Presentation Layer
│   ├── Controllers/                  # 13 concrete REST controllers + BaseController
│   ├── Extensions/                   # EnumExtensions, ServiceResultExtensions
│   ├── Middlewares/                  # GlobalExceptionHandlerMiddleware, TransactionMiddleware
│   ├── Models/Responses/             # ApiResponse<T>, SuccessResponse, ErrorResponse, PaginatedResponse, ApiErrorCode
│   ├── Properties/launchSettings.json
│   ├── Program.cs                    # DI setup, Serilog, Scalar OpenAPI, CORS, middleware pipeline
│   └── appsettings.json.example      # Safe configuration template
│
├── Amlak.Application/                # Application Layer
│   ├── Common/                       # ErrorMessageAttribute, Mapster MappingConfig
│   ├── DTOs/                         # Domain DTOs + BasePaginatedDto
│   ├── Extensions/ServiceExtensions.cs
│   ├── Interfaces/                   # I*Service, ITokenHelper, ICurrentUserService
│   ├── Validators/                   # FluentValidation AbstractValidator<T> classes
│   └── ServiceEnums.cs               # Pure Result Pattern operation enums
│
├── Amlak.Infrastructure/             # Infrastructure & Data Access Layer
│   ├── Configurations/               # JwtConfig
│   ├── Data/                         # AppDbContext (amlak schema), AppDbSeeder, EF entity configurations
│   ├── Extensions/ServiceExtensions.cs
│   ├── Helpers/                      # PasswordHelper (BCrypt), TokenHelper (JWT)
│   ├── Migrations/                   # EF Core SQL Server migrations (amlak.__EFMigrationsHistory)
│   └── Services/                     # Concrete service implementations
│
├── Amlak.Domain/                     # Core Domain Layer (Zero dependencies)
│   ├── Common/                       # Constants (Roles/Policies), Domain Enums
│   └── Entities/                     # BaseModel + 12 Domain Entities
│
├── Amlak.UnitTests/                  # Automated Unit Test Suite (211 tests)
│   ├── Extensions/                   # ServiceResultExtensionTests
│   ├── Invariants/                   # DomainInvariantWorkflowTests
│   ├── Security/                     # PasswordHelper & TokenHelper tests
│   ├── Services/                     # Service logic & pipeline tests
│   └── Validators/                   # FluentValidation rule tests
│
├── agent/ROADMAP.md                  # Architecture roadmap
├── AmlakWebAPI.slnx                  # .NET solution file
├── Dockerfile                        # Multi-stage .NET 10 build/publish/runtime image
├── docker-compose.yml                # SQL Server 2022 + Amlak.API local stack
└── README.md                         # Project documentation
```

---

## 🧪 Testing [🔼](#-table-of-contents)

Run the full automated unit test suite (`Amlak.UnitTests` uses xUnit, NSubstitute, FluentAssertions, and EF Core InMemory):

```bash
dotnet test
```

For verbose output with passed tests breakdown:

```bash
dotnet test --logger "console;verbosity=normal"
```

Latest verified test output:

```text
Test run for .../Amlak.UnitTests/bin/Debug/net10.0/Amlak.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:   211, Skipped:     0, Total:   211, Duration: 1 s - Amlak.UnitTests.dll (net10.0)
```

---

## 🤝 Contributing [🔼](#-table-of-contents)

> 📝 **Portfolio Notice:** Amlak Web API is a portfolio demonstration project. Seeded properties, tenants, financial ledgers, and rental applications are sample data for evaluation only.

Contributions, issues, and feature requests are welcome!

1. Fork the project
2. Create your feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m "Add amazing feature"`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

## 👨‍💻 Author [🔼](#-table-of-contents)

**Ahmad**  
[![GitHub](https://img.shields.io/badge/GitHub-100000?style=flat&logo=github&logoColor=white)](https://github.com/ahmads1990)

---

<div align="center">

**⭐ Star this repository if you find it helpful!**

Made with ❤️ using .NET 10 & Clean Architecture

</div>
