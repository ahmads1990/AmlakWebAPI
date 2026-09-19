# 🏢 Amlak - Property Management & Real Estate Operations Web API

<div align="center">

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server%202022-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Scalar](https://img.shields.io/badge/Scalar-OpenAPI%203.1-000000?style=for-the-badge&logo=openapiinitiative&logoColor=white)
![Tests](https://img.shields.io/badge/Tests-211%20Passing-brightgreen?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

**A production-ready, high-performance real estate and property operations Web API built on Clean Architecture**

[Features](#-features) • [Architecture](#-architecture) • [Tech Stack](#-tech-stack) • [Database](#-database) • [Getting Started](#-getting-started) • [API Documentation](#-api-documentation) • [Contributing](#-contributing)

</div>

---

## 📖 Overview

**Amlak Web API** is an enterprise-grade backend service engineered for end-to-end property portfolio management, commercial and residential leasing, automated financial ledgers, maintenance ticket tracking, and public applicant onboarding. Built on **.NET 10** with **Clean Architecture** and **Domain-Driven Design (DDD)** principles, it provides property managers and landlords with deep operational visibility, automated rent roll accounting, multi-currency conversions, and transactional integrity.

🔗 **Frontend Companion**: The modern React client for this API is available at [https://github.com/ahmads1990/AmlakReact](https://github.com/ahmads1990/AmlakReact).

### 🌟 Key Highlights

- 🏛️ **Clean Architecture** — Four-layer separation (`Domain`, `Application`, `Infrastructure`, `API`) with zero domain leakage.
- 🔄 **Lease Lifecycle & 1-Click Renewal** — Automated lease generation, status progression (Draft ➔ Active ➔ Expiring ➔ Completed/Terminated), and 1-click renewal with configurable rent escalation.
- 💰 **Rent Roll Ledger & Financial Accounting** — Auto-generated installment schedules, payment logging, overdue balance calculations, and multi-category property expense tracking.
- 🌍 **Multi-Currency Engine** — Native support for AED base currency with real-time conversion across USD, SAR, EUR, GBP, and EGP.
- 📋 **Public Application Intake** — Unauthenticated public rental application submission with complete administrative review, status transitions, and audit tracking.
- 🔧 **Vendor Dispatch & Maintenance** — Ticket lifecycle management categorized by priority and trade with assigned vendor tracking and resolution logging.
- 🐳 **Container Ready** — Multi-stage `Dockerfile` targeting .NET 10 and `docker-compose.yml` orchestrating SQL Server 2022 with healthcheck gating.
- 📖 **Interactive Scalar OpenAPI 3.1** — Rich, modern developer API documentation powered by Scalar available across all environments.
- 🛡️ **JWT Authentication** — Dual-token authentication with rotating refresh tokens, role-based authorization, and password hashing via PBKDF2.
- 🧪 **Comprehensive Test Suite** — **211 unit tests** with 100% pass rate validating business logic, validations, and service workflows.

---

## 📑 Table of Contents

- [Features](#-features)
  - [Property & Unit Management](#property--unit-portfolio)
  - [Lease Lifecycle & 1-Click Renewal](#lease-lifecycle--1-click-renewal)
  - [Rent Roll Ledger & Payments](#rent-roll-ledger--payments)
  - [Maintenance & Vendor Dispatch](#maintenance--vendor-dispatch)
  - [Operating Expenses & Cash Flow](#operating-expenses--cash-flow)
  - [Public Rental Applications Pipeline](#public-rental-applications-pipeline)
  - [Executive Dashboard & Analytics](#executive-dashboard--analytics)
- [Architecture](#-architecture)
- [Tech Stack](#-tech-stack)
- [Database](#-database)
- [Getting Started](#-getting-started)
  - [Prerequisites](#prerequisites)
  - [Running with Docker Compose](#running-with-docker-compose-recommended)
  - [Local CLI Development](#local-cli-development)
  - [Default Demo Credentials](#default-demo-credentials)
- [API Documentation](#-api-documentation)
- [Authentication Flow](#-authentication-flow)
- [Configuration](#-configuration)
- [Project Structure](#-project-structure)
- [Testing](#-testing)
- [Contributing](#-contributing)
- [Author](#-author)

---

## ✨ Features

### Property & Unit Portfolio
- Multi-property hierarchy supporting residential towers, luxury villas, and commercial complexes.
- Real-time unit availability tracking (`Available`, `Occupied`, `Reserved`, `Maintenance`).
- Granular unit specifications including floor plans, bedroom/bathroom counts, square footage, and base rent rates.
- Automatic occupancy calculations and unit listing queries.

### Lease Lifecycle & 1-Click Renewal
- Comprehensive lease agreements binding property units, primary tenants, and guarantors.
- Automatic lease status workflow (`Draft`, `Active`, `ExpiringSoon`, `Expired`, `Terminated`).
- **1-Click Renewal Engine**: Extends active leases with user-defined rent adjustment percentages or fixed amounts, auto-generating subsequent rent roll installments.
- Overlapping active lease prevention and unit vacancy validation.

### Rent Roll Ledger & Payments
- Automated rent installment generation based on payment frequency (Annual, Semi-Annual, Quarterly, Monthly).
- Payment recording supporting multiple payment methods (Bank Transfer, Credit Card, Cheque, Cash).
- Partial payments, balance tracking, and automatic invoice settlement.
- Comprehensive collection analytics and overdue debt summaries.

### Maintenance & Vendor Dispatch
- Centralized maintenance ticket ticketing system with severity scoring (`Low`, `Medium`, `High`, `Emergency`).
- Trade categorization (Plumbing, Electrical, HVAC, Carpentry, General).
- Third-party vendor directory with specialized service mapping, contact details, and hourly rates.
- Resolution workflows including scheduled dates, actual completion timestamps, and cost tracking.

### Operating Expenses & Cash Flow
- Track operational property expenditures across categories (Utilities, Maintenance, Management Fees, Insurance, Taxes).
- Net Operating Income (NOI) calculation by offsetting total collected revenue against operating expenses.
- Vendor invoice association and date-range expense filtering.

### Public Rental Applications Pipeline
- Public unauthenticated portal endpoint (`/api/public/applications`) allowing prospective tenants to submit rental applications for vacant units.
- Complete applicant dossier storage (employment info, monthly income, requested move-in date).
- Administrative review kanban workflow (`Pending`, `UnderReview`, `Approved`, `Rejected`).
- 1-click conversion from approved application to tenant profile and drafted lease agreement.

### Multi-Currency Conversion Engine
- Built-in exchange rate matrix with AED base currency.
- Dynamic conversion rates for USD, SAR, EUR, GBP, and EGP.
- Real-time exchange rate querying and localized currency display capabilities.

### Executive Dashboard & Analytics
- High-level KPI metrics: Total Properties, Active Units, Global Occupancy Rate, and Monthly Revenue.
- Upcoming lease expiry warnings (30-day, 60-day windows).
- Overdue payment delinquency alerts and open emergency maintenance ticket counters.

---

## 🏛️ Architecture

Amlak Web API strictly adheres to **Clean Architecture** and **Separation of Concerns (SoC)**. Domain logic remains pristine with zero dependencies on frameworks, databases, or external infrastructure.

```
┌────────────────────────────────────────────────────────┐
│                      Amlak.API                         │  Presentation Layer
│   Controllers • Middlewares • OpenAPI (Scalar) • CORS  │
└───────────────────────────┬────────────────────────────┘
                            │ depends on
┌───────────────────────────▼────────────────────────────┐
│                  Amlak.Application                     │  Application Layer
│      Services • DTOs • Interfaces • Business Rules     │
└───────────────────────────┬────────────────────────────┘
                            │ depends on
┌───────────────────────────▼────────────────────────────┐
│                    Amlak.Domain                        │  Core Domain Layer
│        Entities • Enums • Common Interfaces            │
│            (Zero External Dependencies)                │
└───────────────────────────▲────────────────────────────┘
                            │ implemented by
┌───────────────────────────┴────────────────────────────┐
│                 Amlak.Infrastructure                   │  Data & External Services
│   DbContext • Migrations • Seed Data • Repositories    │
│        Password Hashing • JWT Token Service            │
└────────────────────────────────────────────────────────┘
```

| Layer | Responsibility | Dependencies |
| :--- | :--- | :--- |
| **`Amlak.Domain`** | Enterprise entities, enums, domain exceptions, and base models. Zero third-party dependencies. | *None* |
| **`Amlak.Application`** | Business service orchestration, data transfer objects (DTOs), interfaces, and validators. | `Amlak.Domain` |
| **`Amlak.Infrastructure`** | Entity Framework Core, SQL Server DbContext, migrations, demo data seeders, and token generation. | `Amlak.Application`, `Amlak.Domain` |
| **`Amlak.API`** | ASP.NET Core Web API controllers, HTTP request pipeline, Serilog logging, error handling middleware, and Scalar documentation. | `Amlak.Application`, `Amlak.Infrastructure` |

---

## 💻 Tech Stack

| Technology | Version | Purpose |
| :--- | :--- | :--- |
| **.NET / ASP.NET Core** | `10.0` | High-performance Web API runtime & hosting framework |
| **C#** | `14` | Modern language features (primary constructors, pattern matching, records) |
| **Entity Framework Core** | `10.0.11` | Object-Relational Mapping (ORM) and code-first schema migrations |
| **Microsoft SQL Server** | `2022` | Enterprise relational database |
| **Scalar.AspNetCore** | `2.16.20` | Interactive, responsive OpenAPI 3.1 visual documentation |
| **Serilog** | `10.0.0` | Structured contextual JSON request & application logging |
| **Docker & Compose** | `Latest` | Multi-stage containerization and local multi-service orchestration |
| **xUnit & Moq** | `Latest` | Comprehensive unit test suite and mock dependencies |

---

## 🗄️ Database

The relational schema is managed through EF Core migrations and enforces referential integrity across properties, leases, payments, and tickets:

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
    }
    RefreshToken {
        int Id PK
        int UserId FK
        string Token
        datetime ExpirationDate
        bool IsRevoked
    }
    Property {
        int Id PK
        string Name
        string Address
        string City
        string State
        string Country
        string PropertyType
        int TotalUnits
    }
    Unit {
        int Id PK
        int PropertyId FK
        string UnitNumber
        int Bedrooms
        decimal Bathrooms
        decimal SquareFeet
        decimal MonthlyRent
        string Status
    }
    Tenant {
        int Id PK
        string FirstName
        string LastName
        string Email
        string PhoneNumber
        string NationalId
        bool IsActive
    }
    Lease {
        int Id PK
        int UnitId FK
        int TenantId FK
        datetime StartDate
        datetime EndDate
        decimal RentAmount
        decimal SecurityDeposit
        string PaymentFrequency
        string Status
    }
    RentPayment {
        int Id PK
        int LeaseId FK
        decimal Amount
        datetime PaymentDate
        datetime DueDate
        string PaymentMethod
        string Status
    }
    PropertyExpense {
        int Id PK
        int PropertyId FK
        int VendorId FK
        string Category
        decimal Amount
        datetime ExpenseDate
        string Description
    }
    Vendor {
        int Id PK
        string CompanyName
        string ContactName
        string Email
        string PhoneNumber
        string TradeSpecialty
    }
    MaintenanceTicket {
        int Id PK
        int UnitId FK
        int VendorId FK
        string Title
        string Description
        string Priority
        string Status
        datetime ReportedDate
    }
    RentalApplication {
        int Id PK
        int UnitId FK
        string ApplicantName
        string Email
        string PhoneNumber
        decimal MonthlyIncome
        datetime MoveInDate
        string Status
    }
    CurrencyRate {
        int Id PK
        string SourceCurrency
        string TargetCurrency
        decimal ExchangeRate
    }

    AppUser ||--o{ RefreshToken : owns
    Property ||--o{ Unit : contains
    Property ||--o{ PropertyExpense : incurs
    Unit ||--o{ Lease : associates
    Unit ||--o{ MaintenanceTicket : reports
    Unit ||--o{ RentalApplication : receives
    Tenant ||--o{ Lease : signs
    Lease ||--o{ RentPayment : generates
    Vendor ||--o{ PropertyExpense : bills
    Vendor ||--o{ MaintenanceTicket : executes
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) *(optional, for containerized run)*
- [SQL Server 2022](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) *(if running locally without Docker)*

---

### Running with Docker Compose (Recommended)

Clone the repository and spin up SQL Server 2022 and the Web API in an isolated container network with a single command:

```bash
git clone https://github.com/ahmads1990/AmlakWebAPI.git
cd AmlakWebAPI
docker compose up -d --build
```

The API will automatically apply all database migrations and seed realistic demo data on initial startup.
- **Interactive Documentation**: `http://localhost:5000/scalar/v1`
- **Root Redirect**: `http://localhost:5000/` redirects automatically to documentation.

---

### Local CLI Development

1. **Clone the Repository**:
   ```bash
   git clone https://github.com/ahmads1990/AmlakWebAPI.git
   cd AmlakWebAPI
   ```

2. **Configure Database Connection**:
   Update `ConnectionStrings:DefaultConnection` in `Amlak.API/appsettings.json` to point to your local SQL Server instance.

3. **Build Solution**:
   ```bash
   dotnet build
   ```

4. **Run Web API**:
   ```bash
   dotnet run --project Amlak.API
   ```

5. **Access Scalar API UI**:
   Navigate to `http://localhost:5000/scalar/v1` or `https://localhost:7001/scalar/v1`.

---

### 🔑 Default Demo Credentials

On startup, the system seeds a default administrative account and comprehensive real estate portfolios:

| Email | Password | Role | Access Level |
| :--- | :--- | :--- | :--- |
| `admin@amlak.com` | `Admin@123456` | `Admin` | Full system access to all properties, ledgers, leases, and admin endpoints |

---

## 📡 API Documentation

Interactive API documentation and client code generators are powered by **Scalar OpenAPI 3.1** and accessible at `/scalar/v1`.

### Authentication (`/api/auth`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Public | Authenticate user & issue JWT + Refresh Token |
| `POST` | `/api/auth/register` | Public | Register a new user account |
| `POST` | `/api/auth/refresh-token` | Public | Exchange expired access token with valid refresh token |
| `POST` | `/api/auth/revoke-token` | Admin | Revoke active refresh token |

### Properties (`/api/properties`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/properties` | Bearer | Retrieve all properties with unit counts & occupancy |
| `GET` | `/api/properties/{id}` | Bearer | Get detailed property specifications by ID |
| `POST` | `/api/properties` | Bearer | Create a new property portfolio entry |
| `PUT` | `/api/properties/{id}` | Bearer | Update property details |
| `DELETE` | `/api/properties/{id}` | Bearer | Remove property (if units are clear) |

### Units (`/api/units`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/units` | Bearer | List units (filters: property, status, bedrooms) |
| `GET` | `/api/units/{id}` | Bearer | Get unit details with active lease info |
| `POST` | `/api/units` | Bearer | Add new unit to a property |
| `PUT` | `/api/units/{id}` | Bearer | Update unit specifications |
| `DELETE` | `/api/units/{id}` | Bearer | Delete vacant unit |

### Tenants (`/api/tenants`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/tenants` | Bearer | List all tenants with active lease summaries |
| `GET` | `/api/tenants/{id}` | Bearer | Get tenant dossier and historical agreements |
| `POST` | `/api/tenants` | Bearer | Register new tenant profile |
| `PUT` | `/api/tenants/{id}` | Bearer | Update tenant contact information |
| `DELETE` | `/api/tenants/{id}` | Bearer | Archive/remove tenant profile |

### Leases (`/api/leases`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/leases` | Bearer | List leases (filters: unit, tenant, status, expiring) |
| `GET` | `/api/leases/{id}` | Bearer | Get lease contract with full installment schedule |
| `POST` | `/api/leases` | Bearer | Draft new lease agreement & generate rent roll |
| `POST` | `/api/leases/{id}/renew` | Bearer | **1-Click Renewal**: Renew lease with rent adjustments |
| `PUT` | `/api/leases/{id}/terminate` | Bearer | Early lease termination with settlement |

### Rent Roll & Payments (`/api/rentroll`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/rentroll` | Bearer | Query rent roll ledger (filters: lease, status, date) |
| `GET` | `/api/rentroll/summary` | Bearer | Aggregate collection metrics & overdue balances |
| `POST` | `/api/rentroll/{id}/pay` | Bearer | Record rent payment transaction |

### Operating Expenses (`/api/expenses`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/expenses` | Bearer | List property operating expenses |
| `GET` | `/api/expenses/summary` | Bearer | Expense totals grouped by category & property |
| `POST` | `/api/expenses` | Bearer | Log new operating expense with vendor link |
| `DELETE` | `/api/expenses/{id}` | Bearer | Delete expense record |

### Maintenance & Vendors (`/api/maintenance`, `/api/vendors`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/maintenance` | Bearer | List tickets (filters: severity, status, property) |
| `POST` | `/api/maintenance` | Bearer | Open new maintenance request |
| `PUT` | `/api/maintenance/{id}/dispatch`| Bearer | Dispatch vendor & schedule resolution |
| `PUT` | `/api/maintenance/{id}/complete`| Bearer | Close ticket with final cost & notes |
| `GET` | `/api/vendors` | Bearer | List registered maintenance contractors |
| `POST` | `/api/vendors` | Bearer | Register service vendor |

### Public & Admin Applications (`/api/public/applications`, `/api/applications`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/public/applications` | Public | Submit prospective tenant rental application |
| `GET` | `/api/applications` | Bearer | Admin review kanban pipeline |
| `PUT` | `/api/applications/{id}/status` | Bearer | Transition status (`UnderReview`, `Approved`, `Rejected`)|
| `POST` | `/api/applications/{id}/convert`| Bearer | Convert approved application into tenant & lease |

### Currencies & Dashboard (`/api/currencies`, `/api/dashboard`)
| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/currencies` | Bearer | Get active currency exchange rates |
| `GET` | `/api/currencies/convert` | Bearer | Real-time currency conversion calculation |
| `GET` | `/api/dashboard/stats` | Bearer | Top-level KPIs (Occupancy, Revenue, Delinquencies) |

---

## 🔒 Authentication Flow

```
1. POST /api/auth/login            ==> Provide admin@amlak.com / Admin@123456
2. Receive Response                ==> { "accessToken": "ey...", "refreshToken": "..." }
3. Attach Header                   ==> Authorization: Bearer ey...
4. Token Expiration Handling       ==> POST /api/auth/refresh-token rotates access token
5. Logout                          ==> POST /api/auth/revoke-token revokes refresh token
```

---

## ⚙️ Configuration

`Amlak.API/appsettings.json` provides centralized configuration for database connections, CORS origins, and security tokens:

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
    "DefaultConnection": "Data Source=.;Database=AmlakDB;Integrated Security=True;TrustServerCertificate=True"
  },
  "JwtSettings": {
    "SecretKey": "AmlakSuperSecretKeyForJwtAuthenticationWhichMustBeAtLeast32BytesLong!",
    "Issuer": "AmlakWebAPI",
    "Audience": "AmlakClient",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

---

## 📂 Project Structure

```
AmlakWebAPI/
├── Amlak.API/                   # Presentation Layer (Controllers & Middleware)
│   ├── Controllers/             # 13 REST Controllers
│   ├── Middlewares/             # GlobalExceptionHandler, TransactionMiddleware
│   ├── Properties/              # Launch settings & publish profiles
│   ├── Program.cs               # DI container, Serilog, Scalar, CORS pipeline
│   └── appsettings.json         # Configuration & AllowedOrigins
│
├── Amlak.Application/           # Business Logic Layer
│   ├── DTOs/                    # Request/Response data contracts
│   ├── Extensions/              # ServiceCollection registration
│   ├── Interfaces/              # Core service contracts
│   └── Services/                # Domain orchestrators & business rules
│
├── Amlak.Infrastructure/        # Data Access & External Infrastructure
│   ├── Data/                    # AppDbContext, AppDbSeeder (demo seed data)
│   ├── Extensions/              # Infrastructure dependency configuration
│   ├── Helpers/                 # PBKDF2 PasswordHelper
│   ├── Migrations/              # EF Core database migrations
│   ├── Repositories/            # Generic & specialized repositories
│   └── Services/                # JWT TokenService implementation
│
├── Amlak.Domain/                # Enterprise Core Layer
│   ├── Common/                  # Enums (LeaseStatus, TicketPriority, etc.)
│   ├── Entities/                # 13 Domain entities (Property, Unit, Lease, etc.)
│   └── Interfaces/              # IRepository<T> abstraction
│
├── Amlak.UnitTests/             # Automated Unit Testing Suite
│   └── Services/                # 211 passing tests across all service workflows
│
├── agent/                       # Project specifications, sessions & roadmap
├── Dockerfile                   # Multi-stage container build (.NET 10)
├── docker-compose.yml           # SQL Server 2022 + Amlak.API orchestration
└── README.md                    # Project documentation
```

---

## 🧪 Testing

Run the automated test suite with the .NET CLI:

```bash
dotnet test
```

```
Test run for Amlak.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed: 0, Passed: 211, Skipped: 0, Total: 211, Duration: 2 s
```

**211 tests** provide comprehensive coverage across authentication, lease creation, 1-click renewal calculation, rent roll ledger installment logic, expense categorization, maintenance workflows, and public intake validation.

---

## 🤝 Contributing

Contributions, issues, and feature requests are welcome!

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m "Add amazing feature"`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

## 👨‍💻 Author

**Ahmad**  
[![GitHub](https://img.shields.io/badge/GitHub-100000?style=flat&logo=github&logoColor=white)](https://github.com/ahmads1990)

---

<div align="center">

**⭐ Star this repository if you find it helpful!**

Made with ❤️ using .NET 10

</div>
