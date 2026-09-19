# 🗺️ AmlakWebAPI — Backend Implementation Roadmap (.NET 10 + Scalar)

> **Architectural Pattern**: Clean Architecture (Domain -> Application -> Infrastructure -> API) with Scalar OpenAPI reference, SQLite/PostgreSQL EF Core, Result/ApiResponse pattern, and Serilog.

---

## 🔗 Connected Project Paths & Cross-Project Awareness
- **Backend Root**: `C:\Users\Ahmad\Projects\AmlakWebAPI`
- **Frontend Root**: `C:\Users\Ahmad\Projects\AmlakReact`
- **Frontend Roadmap (Sister Project)**: `C:\Users\Ahmad\Projects\AmlakReact\agent\ROADMAP.md`
- **Central Domain Specifications**: `C:\Users\Ahmad\Projects\manager\projects\Amlak\spec.md`
- **Workspace Master Index**: `C:\Users\Ahmad\Projects\manager\main.md`
- **Session Tracking Path**: `C:\Users\Ahmad\Projects\AmlakWebAPI\agent\sessions`

---

## 📌 Implementation Phases & Milestones

```mermaid
flowchart LR
    P1[Phase 1: Foundation & Identity] --> P2[Phase 2: Properties, Units & Tenants]
    P2 --> P3[Phase 3: Leases & Rent Roll Engine]
    P3 --> P4[Phase 4: Maintenance & Expense Flow]
    P4 --> P5[Phase 5: Executive Dashboard & Multi-Currency]
    P5 --> P6[Phase 6: Public Intake, Invariant Tests & Demo Seeder]
```

---

## 🚀 Phase Breakdown

### 🟢 Phase 1: Foundation, Security & Architecture Core
* [x] **1.1: Common Domain Abstractions**:
  * BaseModel.cs (int ID, bool Deleted, DateTime CreatedDate, DateTime? UpdatedDate, audit fields).
  * Constants.cs, Enumeration.cs.
  * AppUser.cs & RefreshToken.cs.
* [x] **1.2: Infrastructure & Data Layer**:
  * AppDbContext.cs with EF Core SQL Server configuration.
  * Identity entity configurations & JWT options (JwtConfig.cs).
  * TokenHelper.cs (JWT generation/validation) & PasswordHelper.cs (BCrypt).
  * AppDbSeeder.cs (initial admin user & auto-migration).
  * Initial_Identity_Schema EF Core Migration.
* [x] **1.3: Application Core & Auth Use Cases**:
  * Response wrappers: ApiResponse<T>, SuccessResponse<T>, FailureResponse<T>, PaginatedResponse<T>.
  * Auth DTOs: LoginDto, RegisterDto, UserDto, RefreshTokenDto, RevokeTokenDto.
  * IAuthService & AuthService implementation + FluentValidation validators.
* [x] **1.4: API Bootstrap with Scalar OpenAPI**:
  * Program.cs configured with Scalar.AspNetCore (/scalar/v1).
  * GlobalExceptionHandlerMiddleware.cs & TransactionMiddleware.cs.
  * AuthController.cs with login, register, refresh token, revoke token, and profile endpoints.
* **Git Milestone**: `Setup core architecture, authentication, and scalar openapi`

---

### 🟢 Phase 2: Portfolio & Tenant Management (Properties, Units & Tenants)
* [x] **2.1: Property Management Feature**:
  * **Domain**: `Property.cs` entity (flat in `Entities/`), `PropertyType` enum in `Common/Enumeration.cs`.
  * **Infrastructure**: `PropertyConfiguration.cs` (indexes, required fields), register `DbSet<Property>` in `AppDbContext.cs`.
  * **Application**: `PropertyDto`, `CreatePropertyDto`, `UpdatePropertyDto`, `PropertySummaryDto`, `PropertyOperationResult` in `ServiceEnums.cs`, Mapster mapping configs, FluentValidation validators.
  * **Service Implementation**: `PropertyService.cs` (CRUD, pagination, property summary statistics).
  * **API & Presentation**: `PropertiesController.cs` with CRUD & summary endpoints, `ServiceResultExtensions.cs` error mapping.
  * **Testing**: Unit tests for property service, validation rules, and result mappings.
* [x] **2.2: Unit Management Feature**:
  * **Domain**: `Unit.cs` entity (flat in `Entities/`), `UnitType` and `UnitStatus` enums in `Common/Enumeration.cs`.
  * **Infrastructure**: `UnitConfiguration.cs` (composite index on `PropertyId` + `UnitNumber`), register `DbSet<Unit>` in `AppDbContext.cs`.
  * **Application**: `UnitDto`, `CreateUnitDto`, `UpdateUnitDto`, `ListUnitsDto`, `UnitStatusUpdateDto`, `UnitDrawerSummaryDto`, `UnitOperationResult` in `ServiceEnums.cs`, Mapster mapping configs, FluentValidation validators.
  * **Service Implementation**: `UnitService.cs` (CRUD, status transitions, days vacant tracking, asking rent calculation, unit drawer statistics).
  * **API & Presentation**: `UnitsController.cs` with CRUD, status patch, drawer summary endpoints, `ServiceResultExtensions.cs` error mapping.
  * **Testing**: Unit tests for unit service, vacancy metrics, validation rules, and result mappings.
* [x] **2.3: Tenant Management Feature**:
  * **Domain**: `Tenant.cs` entity (flat in `Entities/`), `TenantStatus` enum in `Common/Enumeration.cs`.
  * **Infrastructure**: `TenantConfiguration.cs` (indexes on Email, NationalId, Phone), register `DbSet<Tenant>` in `AppDbContext.cs`.
  * **Application**: `TenantDto`, `CreateTenantDto`, `UpdateTenantDto`, `TenantOperationResult` in `ServiceEnums.cs`, Mapster mapping configs, FluentValidation validators.
  * **Service Implementation**: `TenantService.cs` (CRUD, search, lease history association).
  * **API & Presentation**: `TenantsController.cs` with CRUD, search, and tenant profile endpoints, `ServiceResultExtensions.cs` error mapping.
  * **Testing**: Unit tests for tenant CRUD, search filtering, and validation rules.
* [x] **2.4: Database Migration & Phase 2 Seed Data**:
  * Generate EF Core Migration: `Add_Properties_Units_Tenants`.
  * Update `AppDbSeeder.cs` with sample properties ("Sunset Heights", "Mayfair Court", "Nile Plaza"), units, and tenants.
  * End-to-end endpoint verification in Scalar OpenAPI (/scalar/v1).
* **Git Milestone**: `Add properties, units, and tenant management modules`

---

### 🟢 Phase 3: Leases & Rent Roll Engine
* [x] **3.1: Domain Entities & Invariants**:
  * `Lease.cs` (Dates, RentAmount, DueDay, SecurityDeposit, Status lifecycle).
  * `RentPayment.cs` (BillingPeriod, Expected, Paid, Balance, Status, PaymentMethod).
  * Invariant Guard: Prevent overlapping active leases for the same unit.
  * Invariant Guard: Activating lease automatically transitions unit to Occupied.
* [x] **3.2: Application Services**:
  * `ILeaseService` (Create lease, auto-generate monthly rent payment schedule, terminate lease).
  * 1-Click Renewal Engine: Calculate rent escalation percentages (+3%, +5%, +10%) and rollover agreement.
  * `IRentRollService` (Record payment with partial/full allocation, balance carryover, mark overdue).
* [x] **3.3: API Controllers**:
  * `LeasesController.cs` (Lease management, renewal endpoint).
  * `RentRollController.cs` (Monthly ledger by period, record payment, summary KPI aggregation).
* [x] **3.4: Database Migration & Phase 3 Seed Data**:
  * Generate EF Core Migration: `Add_Leases_And_RentRoll`.
  * Update `AppDbSeeder.cs` with active lease agreements, renewal history, and rent payments (on-time, partial with balance, overdue) across Sunset Heights, Mayfair Court, and Nile Plaza.
* **Git Milestone**: `Add leases and rent roll database migration with enhanced demo seed data`

---

### ✅ Phase 4: Maintenance Work Orders & Expense Automation
* [x] **4.1: Vendor Management Directory**:
  * Vendor.cs (CompanyName, ContactPerson, Specialty, Rating, IsActive).
  * `IVendorService` & `VendorsController.cs` (CRUD + filtering by specialty/status).
* [x] **4.2: Maintenance Work Orders & Lifecycle Management**:
  * MaintenanceTicket.cs (Category, Priority, Status, Assigned Vendor, Estimated/Actual Cost).
  * `IMaintenanceService` & `MaintenanceController.cs` (Create, Assign Vendor, Update Status, Resolve, Delete).
  * Status lifecycle: `Reported → Assigned → InProgress → OnHold → Resolved → Closed / Cancelled`.
* [x] **4.3: Automated Cost-to-Expense Pipeline & NOI Engine**:
  * PropertyExpense.cs (Property, Unit, Category, Amount, LinkedTicket, Vendor).
  * When a ticket transitions to `Resolved` with `ActualCost > 0`, automatically generate linked `PropertyExpense`.
  * `IExpenseService` & `ExpensesController.cs` (CRUD + `GET /api/expenses/noi` Net Operating Income calculator).
  * NOI = TotalCollectedRent - TotalOperatingExpenses, with Operating Expense Ratio and category breakdown.
* [x] **4.4: Database Migration & Phase 4 Demo Seeder**:
  * EF Core Migration: `Add_Maintenance_And_Expenses`.
  * `AppDbSeeder.cs` extended with 4 demo vendors, 4 maintenance tickets (2 Resolved, 1 InProgress, 1 Emergency), auto-attributed maintenance expenses, and 13 recurring operating expenses across all properties.
* **Git Milestone**: `Add maintenance and expenses database migration with enhanced demo seed data`

---

### ✅ Phase 5: Executive Dashboard & Multi-Currency Engine
* [x] **5.1: Multi-Currency Service & Financial Normalization Engine**:
  * CurrencyRate.cs & `ICurrencyService` (Base portfolio currency + static conversion rates).
  * Financial normalization engine converting property-native revenues to base portfolio currency (USD).
  * `CurrenciesController.cs` (GetRates, GetRate, Convert, SetRate).
* [x] **5.2: Executive Analytics Service**:
  * `IDashboardService` & `DashboardController.cs`:
    * Action Radar: Overdue payments count & amount, leases expiring within 30/60 days, emergency unassigned tickets, turnover/vacant units.
    * Portfolio Cash Flow: Expected Rent, Collected Rent, Expenses, Net Operating Income (NOI), monthly trends.
    * Vacancy Loss Ticker: Cumulative dollars lost across all vacant units normalized to USD.
    * Property Health Scorecards: Algorithmic health grade (A/B/C/F, Score 0-100) per asset.
* [x] **5.3: Database Migration & Phase 5 Demo Seeder Integration**:
  * EF Core Migration: `Add_Currency_Rates`.
  * `AppDbSeeder.cs` extended with default multi-currency exchange rates (AED, GBP, EUR, SAR, EGP, KWD, QAR).
* **Git Milestone**: `Add currency rates database migration with executive dashboard demo seed data`

---

### ✅ Phase 6: Public Application Intake, Invariant Tests & Demo Seeder
* [x] **6.1: Public Intake API & Applicant Lifecycle**:
  * `RentalApplication.cs` entity & public submission endpoint (`POST /api/public/applications`) with payload validation.
  * Manager application endpoints: `GET /api/applications` (paginated, filtered by status `Pending`, `UnderReview`, `Approved`, `Rejected`), `GET /api/applications/{id}`, `PUT /api/applications/{id}/status`.
  * 1-Click Approval endpoint (`POST /api/applications/{id}/approve`): Automatically generates a `Tenant`, `Lease` agreement with payment schedule, mutates unit to `Occupied`, and marks application `Approved`.
  * Rejection endpoint (`POST /api/applications/{id}/reject`) with reason notes.
* [x] **6.2: Multi-Property Realistic Demo Seeder (`AppDbSeeder.cs`)**:
  * **Property 1: "Sunset Heights" (Apartment Building - Dubai, AED)**:
    * 12 Units (Studios, 1BR, 2BR, 3BR Penthouses).
    * Occupied with active leases, Turnover make-ready, and Vacant units.
    * Historical Rent Payments (Full on-time, partial with balance forward, overdue).
    * Maintenance Tickets (Resolved with linked expense, Emergency burst pipe).
    * Rental Applications (Pending, Approved).
  * **Property 2: "Mayfair Court" (Residential Flats - London, GBP)**:
    * 8 Units, mixed occupancy, native currency `GBP`, with rental applications under review.
  * **Property 3: "Nile Plaza" (Mixed Commercial & Residential - Cairo, USD)**:
    * 4 Retail Shops + 8 Residential Units, native currency `USD`, with pending and rejected applications.
  * **Default Currencies Table**: Base: `USD`, Static conversion rates: `AED`, `GBP`, `EUR`, `SAR`, `EGP`, `KWD`, `QAR`.
* [x] **6.3: Invariant & Workflow Unit Test Suite (`Amlak.UnitTests`)**:
  * `DomainInvariantWorkflowTests.cs`: Overlapping active lease dates guard (`OverlappingLease`).
  * `DomainInvariantWorkflowTests.cs`: Activating a lease automatically mutates linked `Unit.Status` to `Occupied`.
  * `DomainInvariantWorkflowTests.cs`: 1-Click renewal with +5% escalation calculates correct rent amount and shifts contract dates.
  * `DomainInvariantWorkflowTests.cs`: Partial payment reduces balance, updates status to `PartiallyPaid`, and next payment applies FIFO logic.
  * `DomainInvariantWorkflowTests.cs`: Resolving ticket with `$450` cost automatically creates corresponding `PropertyExpense` attributed to unit and property.
  * `DomainInvariantWorkflowTests.cs`: Correctly converts mixed `AED` and `GBP` revenues into consolidated `USD` portfolio total.
* [x] **6.4: Performance & Security Hardening**:
  * Global EF Core query filters for soft-deletable entities (`Deleted == false`).
  * `AsNoTracking` applied to all reporting and analytics queries.
  * Structured Serilog request logging with correlation IDs.
  * EF Core migration: `Add_Rental_Applications`.
* **Git Milestone**: `Add public application pipeline, unit tests, and demo seed data`

---

### 🟢 Phase 7: Full-Stack Integration, Containerization & Production Release
* [x] **7.1: Containerization & Docker Orchestration**:
  * Multi-stage `Dockerfile` targeting .NET 10 SDK and ASP.NET runtime with layer caching.
  * `.dockerignore` ignoring build artifacts, caches, and private session directories.
  * `docker-compose.yml` orchestrating SQL Server 2022 and `Amlak.API` with healthcheck dependencies and volume persistence.
* [x] **7.2: Full-Stack Integration & Cross-Origin Configuration**:
  * Permissive & secure CORS policies supporting `AmlakReact` on ports `5173`, `3000`, `4173`.
  * Public intake routes (`/api/public/applications`) and Scalar OpenAPI reference enabled across container and development environments.
* [x] **7.3: Production Documentation & Release Publish**:
  * Comprehensive `README.md` with architecture diagrams, quickstart, demo credentials, and complete API endpoint catalog.
  * Verified Release configuration build and publish (`dotnet publish -c Release`).
* [x] **7.4: Git Master Release Merge**:
  * Merge verified `dev` branch into `master` for final v1.0.0 release.
* **Git Milestone**: `Complete Phase 7: Full-stack integration, Docker containerization, and production release`

---

## 🏆 Project Completion Summary
All 7 Phases of the AmlakWebAPI Backend (.NET 10 + Scalar OpenAPI + EF Core + Clean Architecture + Docker Containerization) are **100% complete**, fully migrated, seeded with realistic multi-asset demo data, and backed by a comprehensive unit test suite (211 passing unit tests).

---

## 🚀 V2 Optional Features Wishlist — The Next Level

> **Post-V1 backend expansions.** Each one of these would add serious depth and make the API feel like a production-grade platform that handles real operational complexity. None block V1 — all amplify it.

### 📂 Document Storage & File Management API
A dedicated file management service that stores lease contracts, tenant IDs, maintenance invoices, and payment receipts as first-class entities. Every document is linked to its parent entity (unit, tenant, lease, ticket) with metadata tagging, MIME type detection, and secure signed-URL retrieval. The backend that treats documents like data, not afterthoughts.

### 🔔 Notification Engine & Event System
A domain event pipeline that fires real-time notifications whenever something important happens — overdue payment threshold breached, lease entering the 60-day window, emergency ticket created, application submitted. Notifications are persisted, marked read/unread, and queryable via API. The foundation for push notifications, email alerts, and in-app notification centers.

### 📜 Audit Trail Service
An immutable, append-only audit log that captures every mutation in the system. Who changed what, when, and from what previous value. Built as a cross-cutting concern — no service needs to explicitly log anything, the audit interceptor captures it all. This is the kind of infrastructure that makes compliance officers smile and security auditors nod approvingly.

### 📊 Report Generation & Export API
Endpoints that generate structured financial reports — monthly rent collection summaries, quarterly expense breakdowns, annual NOI statements, vacancy loss reports — and return them as downloadable PDFs or CSV exports. The API transforms raw ledger data into presentation-ready financial documents that landlords can hand directly to accountants or investors.

### 🏠 Tenant Portal & Multi-Role Authorization
A second authentication role layer that lets tenants log in with limited read-only access. They see their own lease, their own payment history, and can submit maintenance requests — nothing else. The API enforces strict row-level security so tenants can never see another tenant's data. Clean role separation, clean data isolation, clean architecture.

### 📧 Email Notification Service (SMTP Integration)
An outbound email service that sends templated, branded emails at critical business moments — payment due reminders, overdue warnings, lease renewal invitations, maintenance status updates, and application confirmations. Each email includes a deep link back into the platform. Configurable SMTP provider settings in the system settings API.

### 📸 Media & Gallery Service
A multi-file upload and gallery management API for units, properties, and maintenance tickets. Support for image optimization, thumbnail generation, ordering/sorting, and CDN-ready URL output. Every unit listing becomes a visual experience instead of a text-only spec sheet.

### ⚡ Bulk Operations API
Batch endpoints that let managers process multiple entities in a single request — record payments for 20 units at once, send overdue notices to all delinquent tenants, update statuses across a property's entire unit roster. Each batch operation is wrapped in a transaction with atomic rollback on failure. The API that scales from 5 units to 500 without changing the workflow.

