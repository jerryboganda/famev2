# FAME v2 — First Aid Made Easy

Modern, secure, high-performance medical exam preparation LMS.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| **Frontend** | Next.js 15, TypeScript, Tailwind CSS 4, Radix UI |
| **Backend** | ASP.NET Core (.NET 10), C# 14, Modular Monolith |
| **Database** | PostgreSQL 17, EF Core, Code-First |
| **Cache** | Redis 7 |
| **Search** | Meilisearch |
| **Email** | Brevo |
| **Storage** | Cloudflare R2 (S3-compatible) |
| **Logging** | Serilog → Seq |
| **CI/CD** | GitHub Actions |
| **Deployment** | Docker Compose on Ubuntu VPS |

## Quick Start

### Prerequisites

- .NET 10 SDK
- Node.js 22+
- Docker & Docker Compose

### 1. Clone and start infrastructure

```bash
git clone https://github.com/your-org/fame-v2.git
cd fame-v2
docker compose up -d postgres redis meilisearch seq
```

### 2. Start the API

```bash
cd src/FAME.Api
dotnet run
```

API runs at `http://localhost:5000`. Swagger at `http://localhost:5000/swagger`.

### 3. Start the frontend

```bash
cd packages/web
npm install
npm run dev
```

Frontend runs at `http://localhost:3000`.

### 4. View logs

Open Seq at `http://localhost:5341`.

## Project Structure

```
fame-v2/
├── src/
│   ├── FAME.Api/              # API host (composition root)
│   ├── FAME.SharedKernel/     # Base entities, Result<T>, value objects
│   ├── FAME.Infrastructure/   # EF Core, Redis, Email, Storage, Jobs
│   └── Modules/
│       ├── Identity/          # Auth, registration, profiles, roles
│       ├── Catalog/           # Exam tracks, courses, lectures
│       ├── Assessment/        # MCQ engine, exams, results
│       ├── Enrollment/        # Subscriptions, access, progress
│       ├── Payment/           # JazzCash, Easypaisa, Stripe
│       ├── Communication/     # Notifications, tickets, email
│       ├── Certificate/       # Issuance, verification
│       ├── Ambassador/        # Referrals, commissions
│       ├── Content/           # CMS, blog, FAQs
│       ├── Analytics/         # Audit logs, dashboards
│       └── Admin/             # Admin aggregation
├── packages/
│   └── web/                   # Next.js 15 frontend
├── tests/
│   ├── FAME.UnitTests/
│   ├── FAME.IntegrationTests/
│   └── FAME.ArchitectureTests/
├── tools/
│   ├── FAME.Migrator/         # V1 → V2 data migration ETL
│   └── FAME.Seeder/           # Development seed data
├── ops/                       # Monitoring, backup scripts
├── docs/                      # Architecture documentation
└── docker-compose.yml
```

## Architecture

- **Modular Monolith** with vertical slice architecture
- **CQRS-light** via MediatR (Command/Query separation)
- **Result<T>** pattern for explicit error handling (no exceptions for expected failures)
- **Domain events** dispatched after SaveChanges via EF Core interceptors
- **Policy-based authorization** with 8 roles
- **Keyset pagination** for all list endpoints
- **Guid v7** primary keys (time-sortable)
- **Soft delete** with global query filters

## Modules

Each module follows the vertical slice pattern:

```
Module/
├── Domain/         # Entities, enums, domain events
├── Features/       # Command/Query + Handler + Validator + Endpoint
├── Infrastructure/ # EF Core configurations
└── ModuleExtensions.cs  # DI registration
```

## Development

```bash
# Build entire solution
dotnet build FAME.slnx

# Run all tests
dotnet test FAME.slnx

# Run specific test project
dotnet test tests/FAME.UnitTests

# Full Docker stack
docker compose up -d
```

## Roles

| Role | Access |
|------|--------|
| SuperAdmin | Full system access |
| Admin | User/content/payment management |
| AcademicManager | Content + assessment management |
| ContentEditor | Course/lecture editing |
| SupportAgent | Tickets + read-only users |
| FinanceStaff | Payments + refunds |
| Instructor | Own courses + student interaction |
| Student | Learning + exams + profile |

## License

Proprietary — First Aid Made Easy © 2026
