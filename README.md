# TwinMind

An industrial digital-twin and asset intelligence platform built with an **ASP.NET Core** backend, **Entity Framework Core** data layer, and a planned **Python AI engine** for predictive insights and document/asset intelligence.

## Overview

TwinMind models physical assets, component hierarchies, and interactive document hotspots so engineering and operations teams can manage asset state, traverse parent-child component relationships, and attach AI-driven diagnostics.

### Key Capabilities
* **Asset & Component Management:** Full CRUD operations for hierarchical `AssetComponent` records (`Parent` / `Children`) and associated `DocumentHotspots`.
* **Clean DTO Boundaries:** Decouples persistence entities from API contracts using Mapster projections and explicit request/response DTOs.
* **Async Data Access:** Non-blocking EF Core query pipelines with `.AsNoTracking()` read optimization and async database migrations/seeding.
* **Extensible AI Architecture (Phase 3):** Designed to integrate a dedicated Python AI service for anomaly detection, semantic document lookup, and asset recommendations.

## Architecture

```text
┌──────────────────────┐      REST / JSON      ┌──────────────────────────────┐
│   Client / Frontend  │ ────────────────────► │   ASP.NET Core Web API       │
└──────────────────────┘                       │  • Controllers & DTOs        │
                                               │  • Mapster Object Mapping    │
                                               │  • Repository Pattern        │
                                               └──────────────┬───────────────┘
                                                              │
                                       ┌──────────────────────┴──────────────────────┐
                                       ▼                                             ▼
                        ┌─────────────────────────────┐               ┌─────────────────────────────┐
                        │   EF Core / SQL Database    │               │  Python AI Engine (Phase 3) │
                        │  • CoreEngineContext        │               │  • Predictive Diagnostics   │
                        │  • AssetComponents          │               │  • Document / Hotspot AI    │
                        │  • DocumentHotspots         │               └─────────────────────────────┘
                        └─────────────────────────────┘

```
## Tech Stack

* **Backend API:** C#, .NET, ASP.NET Core Web API
* **ORM & Database:** Entity Framework Core, LINQ, SQL Server / Relational DB
* **Object Mapping:** Mapster
* **Testing:** xUnit / MSTest, EF Core In-Memory / Unit Test Suite
* **AI Service (In Progress - Phase 3):** Python (FastAPI / ML & LLM Inference)

## Project Structure

```text
TwinMind/
├── CoreEngine/
│   ├── Controllers/                     # Controllers
│   ├── Data/                            # DI configuration, CoreEngineContext
│   ├── Models/                          # Domain entities (AssetComponent, DocumentHotspot), DTOs
|   ├── Repositories/                    # SqlAssetRepository, interfaces
|   ├── Program.cs
|   └── Dockerfile
├── CoreEngine.Tests/
│   └── AssetControllerTests.cs          # Unit and repository tests
├── AiEengine/                           # (Phase 3) Python AI service
└── docker-compose.yml
```

## Getting Started

### Prerequisites

* [.NET SDK](https://dotnet.microsoft.com/download) (8.0 or later)
* [Docker & Docker Compose](https://docs.docker.com/get-docker/) (for PostgreSQL + `pgvector` and the AI Engine)
* Python 3.11+

### Setup & Run

1. **Clone the repository**
   ```bash
   git clone https://github.com/YashRalla/TwinMind.git
   cd TwinMind
   ```
2. **Create a local .env file**
   Create a local .env file in the project root using these local values:
   ```bash
   POSTGRES_USER=<your-db-user>
   POSTGRES_PASSWORD=<your-db-password>
   POSTGRES_DB=tmdatabase
   ```
3. **Start PostgreSQL (pgvector) via Docker Compose**
   ```bash
   docker compose up -d db
   ```
4. **Configure the .NET API connection string**
   Set ConnectionStrings:DefaultConnection via .NET User Secrets or environment variables rather than committing credentials to source control:
   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=tmdatabase;Username=<your-db-user>;Password=<your-db-password>" --project src/TwinMind.Api
   ```
5. **Build and run the .NET API**
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project src/TwinMind.Api
   ```
   On startup, the API runs Database.MigrateAsync() and seeds initial asset data automatically.
6. **Explore the API**
   Open Swagger UI at https://localhost:5432/swagger to inspect and test endpoints.

## API Endpoints (Core Assets)


| Method | Endpoint | Description |
| :--- | :---: | ---: |
| GET | /api/assets | Retrieve all asset components (IEnumerable<AssetComponentResponse>) |
| GET | /api/assets/{id} | Retrieve a single asset component by ID |
| POST | /api/assets | Create a new asset component |
| PUT | /api/assets/{id} | Update an existing asset component |
| DELETE | /api/assets/{id} | Delete an asset component |

## Running Tests

Run the following in CoreEngine.Tests:
```bash
dotnet test
```

## Roadmap

* **[x] Phase 1 — Core Domain & Persistence:** Entity modeling (AssetComponent, DocumentHotspot), CoreEngineContext, migrations, and seeding.
* **[x] Phase 2 — ASP.NET Core REST API & Quality Hardening:** Async EF Core repositories, .AsNoTracking() read queries, DTO contract alignment, cycle-safe JSON serialization, and unit test coverage.
* **[ ] Phase 3 — Python AI Engine Integration:** Build standalone Python inference service and connect it to the .NET backend via typed HTTP contracts.
* **[ ] Phase 4 — Containerization & Deployment:** Docker Compose setup orchestrating the .NET API, database, and Python AI engine.
