# MasterLogic API Architecture

## Purpose
Single .NET Web API that exposes logistics and products endpoints with English contracts and camelCase JSON. The API uses EF Core for SQL Server and Redis for caching.

## Stack
- .NET 6 Web API
- EF Core (SQL Server)
- Redis cache
- JSON camelCase

## Architecture Layers
```
API (Controllers)
  -> Application (Services + DTOs)
     -> Infrastructure (Repositories + DbContext)
        -> Database (SQL Server)
```

## System Diagram
```
Angular UI
  -> API Controllers
     -> Application Services
        -> Repositories (EF Core)
           -> SQL Server
     -> Redis Cache
```

## Folder Layout
- Application/
  - DTOs/Request and DTOs/Response
  - Interfaces (services, repositories, cache)
  - Services (business logic)
- Domain/
  - Entities grouped by area (Products, Logistics, Configuration)
- Infrastructure/
  - DbContext and repository implementations
- Shared/
  - Constants, exceptions, helpers

## Request Flow
```
HTTP Request
  -> Controller
     -> Validation Helper
     -> Service
        -> Repository
           -> DbContext
  <- Response Helper
```

## Validation and Error Handling
- Controllers perform lightweight validation with helpers.
- Services enforce business rules.
- ExceptionHandlingMiddleware centralizes error responses.

## DTO Flow
```
Request DTO -> Service -> Domain Entity -> Repository -> DbContext
Response DTO <- Service <- Domain Entity <- Repository <- DbContext
```

## Conventions
- C# uses PascalCase.
- JSON uses camelCase.
- DTOs split into Request/Response folders.
- English names for contracts; Spanish comments for transition.

## Configuration
- appsettings.json and appsettings.Development.json
- Connection strings and Redis configured in Program.cs
- CORS allowed origins configured in appsettings

## Database Schema
- Target schema uses English table and column names.
- Migration mapping from Spanish schema is documented separately.

## Adding a New Feature
1) Create DTOs in Application/DTOs/Request and Response.
2) Add service interface and implementation.
3) Add repository methods if needed.
4) Add controller endpoints.
5) Add mapping and validation logic.

## Best Practices
- Keep controllers thin (orchestration only).
- Keep business logic inside services.
- Use helpers for validation and response consistency.
- Use async operations for all IO.

## Running
- Build: dotnet build
- Run: dotnet run (from MasterLogicAPIV2.Api)
