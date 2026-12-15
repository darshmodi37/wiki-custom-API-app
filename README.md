# Wiki Backend API

A production-ready ASP.NET Core Web API for managing wiki entries — create, read, update, delete, and search content.

## Tech Stack

| Layer          | Technology                            |
|----------------|---------------------------------------|
| Runtime        | .NET 10 (LTS)                         |
| Framework      | ASP.NET Core 10 Web API (controllers) |
| ORM            | Entity Framework Core 10 + SQLite     |
| Validation     | FluentValidation 10                   |
| Logging        | Serilog (structured, console sink)    |
| OpenAPI        | Microsoft.AspNetCore.OpenApi 10       |
| Tests          | xUnit + FluentAssertions              |

## Prerequisites

- [.NET 10 SDK](https://dot.net) — install with:
  ```bash
  curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel LTS
  ```

## Project Structure

```
src/
  WikiBackend.Domain/           Domain entities (WikiEntry, Tag)
  WikiBackend.Application/      Services, DTOs, validators, repository abstractions
  WikiBackend.Infrastructure/   EF Core DbContext, repository implementations
  WikiBackend.Api/              ASP.NET Core host, controllers, middleware
tests/
  WikiBackend.Api.Tests/        Integration tests (WebApplicationFactory)
  WikiBackend.Application.Tests/ Unit tests
```

## Running Locally

```bash
# From repository root
$HOME/.dotnet/dotnet run --project src/WikiBackend.Api
```

The API starts on `http://localhost:5000` by default.  
In development the OpenAPI document is served at: `http://localhost:5000/openapi/v1.json`

## API Endpoints

| Method   | Path                               | Description                        |
|----------|------------------------------------|------------------------------------|
| `GET`    | `/health`                          | Liveness probe                     |
| `GET`    | `/api/v1/wiki-entries`             | List entries (paginated)           |
| `POST`   | `/api/v1/wiki-entries`             | Create entry                       |
| `GET`    | `/api/v1/wiki-entries/{id}`        | Get entry by ID                    |
| `PUT`    | `/api/v1/wiki-entries/{id}`        | Replace entry                      |
| `DELETE` | `/api/v1/wiki-entries/{id}`        | Delete entry                       |
| `GET`    | `/api/v1/wiki-entries/by-slug/{slug}` | Get entry by slug               |
| `GET`    | `/api/v1/wiki-entries/search?q=…`  | Full-text search                   |

## Build & Test

```bash
DOTNET=$HOME/.dotnet/dotnet

# Build entire solution
$DOTNET build WikiBackend.slnx -m:1 -nodeReuse:false -p:UseSharedCompilation=false

# Run tests
$DOTNET test WikiBackend.slnx --logger "trx;LogFileName=test.trx"

# Regenerate OpenAPI document
bash .polaira/emit-openapi.sh
```

## OpenAPI / Machine-Readable Contract

The file `.polaira/openapi.json` is a generated artifact — do **not** edit it by hand.  
Regenerate it at any time with:

```bash
bash .polaira/emit-openapi.sh
```

`.polaira/` is listed in `.gitignore` and must never be committed.

## Vulnerability Audit

Audited on **2026-12-12** using `dotnet list package --vulnerable --include-transitive`.  
Result: **no vulnerable packages found** across all direct and transitive dependencies.

## Configuration

| Key                              | Default             | Description            |
|----------------------------------|---------------------|------------------------|
| `ConnectionStrings:DefaultConnection` | `Data Source=wiki.db` | SQLite database path |

Override any setting via environment variable (double underscore as separator):

```bash
export ConnectionStrings__DefaultConnection="Data Source=/var/data/wiki.db"
```

## Architecture Notes

The project follows **Clean Architecture** with strict layer dependencies:

```
Api → Application → Domain
Infrastructure → Application, Domain
```

- **Domain** — entities only; no framework dependencies.
- **Application** — business logic, DTOs, validators, repository interfaces.
- **Infrastructure** — EF Core implementations; references Application for interfaces.
- **Api** — DI composition root, HTTP controllers, Serilog, OpenAPI.
