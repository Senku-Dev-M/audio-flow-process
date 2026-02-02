# audio-processing-service

## 1) Project Overview

This repository contains a base .NET 8 backend skeleton for an audio processing service (upload, process, persist metadata, and store audio files).

## 2) Architecture

### Clean Architecture

- **Domain** holds the core model (entities, value objects, domain exceptions) and has **no dependencies** on other projects.
- **Application** contains **use cases** (application services) and **ports** (interfaces) that describe what the system needs from the outside world.
- **Infrastructure** provides technical implementations (database, file storage, external tools) for the Application ports.
- **Adapters** contains input-side adapters (e.g., Web API controllers) that translate external requests into calls to Application ports.
- **API** is the entry point that wires everything together (composition root).

### Hexagonal Architecture (Ports & Adapters)

- **Ports**: Interfaces in `src/audio-processing-service.Application` that define how the application is driven (inbound) and what it needs (outbound).
- **Adapters**: Implementations that connect ports to the outside world:
  - Inbound adapter: Web API controller (HTTP) calling an inbound port.
  - Outbound adapters: persistence and file storage implementing outbound ports.

### Why a multi-project solution (Modular Monolith)

Using separate projects enforces dependency rules at compile time, keeps the Domain pure, and allows each layer to evolve independently while remaining in a single deployable unit.

### High-level flow

`HTTP Request` -> `Adapters (Controller)` -> `Application (Use Case / In Port)` -> `Application (Out Ports)` -> `Infrastructure (DB/File Storage)` -> `Response`

## 3) Solution Structure

- `src/audio-processing-service.Domain`: Core business model (no dependencies).
- `src/audio-processing-service.Application`: Use cases and ports (depends only on Domain).
- `src/audio-processing-service.Adapters`: Inbound adapters (Web API controllers + request/response models).
- `src/audio-processing-service.Infrastructure`: Outbound adapters (EF Core persistence, local file storage, placeholders for audio processing).
- `src/audio-processing-service.Api`: ASP.NET Core host (composition root, DI setup, Swagger).
- `tests/`: Test projects (to be added/expanded).

## 4) How to Run the Project

### Prerequisites

- .NET SDK 9 (API targets `net9.0`)
- Docker Desktop (for local Postgres)

### Configuration

- Copy `src/audio-processing-service.Api/appsettings.example.json` to `src/audio-processing-service.Api/appsettings.json`.
- Set the Supabase Storage values:
  - `Supabase:Url`
  - `Supabase:AnonKey`
  - `Supabase:StorageBucket` (default: `audio-files`)
- Local Postgres connection strings are already set for the Docker container:
  - `ConnectionStrings:AudioProcessing`
  - `ConnectionStrings:AudioProcessingMigration`

You can also override via environment variables:
`ConnectionStrings__AudioProcessing`, `ConnectionStrings__AudioProcessingMigration`,
`Supabase__Url`, `Supabase__AnonKey`, `Supabase__StorageBucket` (or
`NEXT_PUBLIC_SUPABASE_URL`, `NEXT_PUBLIC_SUPABASE_ANON_KEY`).

### Start local Postgres (Docker)

From the `audio-processing-service` folder:

```
docker compose up -d
```

This creates a local database named `audio_processing` and applies EF Core migrations on API startup.

### Commands

- Restore: `dotnet restore .\\audio-processing-service.sln`
- Build: `dotnet build .\\audio-processing-service.sln`
- Run API: `dotnet run --project .\\src\\audio-processing-service.Api`

### Default URL and Swagger endpoint

- API: `https://localhost:7202` (or `http://localhost:5084`)
- Swagger UI: `https://localhost:7202/swagger`

## 5) Notes

- This is a base skeleton only: audio validation, metadata extraction, and real processing are intentionally not implemented.
- Business rules belong in `src/audio-processing-service.Domain` and orchestration in `src/audio-processing-service.Application`.
- Database configuration lives in `src/audio-processing-service.Infrastructure` (EF Core + Postgres; migrations run at startup).
- Audio processing integrations (e.g., ffmpeg) will be implemented in `src/audio-processing-service.Infrastructure/AudioProcessing`.
- Supabase is used only for Storage; ensure the `audio-files` bucket exists and is public (or adjust for signed URLs).
