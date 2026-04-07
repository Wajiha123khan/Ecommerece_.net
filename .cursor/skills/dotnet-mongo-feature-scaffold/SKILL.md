---
name: dotnet-mongo-feature-scaffold
description: Scaffolds a new ASP.NET Core Web API feature using Clean Architecture with DTOs, FluentValidation, AutoMapper, Services, and MongoDB repositories. Use when the user asks to scaffold/create CRUD endpoints, a new resource, controller/service/repository/DTOs, or MongoDB-backed API features.
---

# .NET Web API Feature Scaffold (Mongo + Clean Architecture)

## Goal

Generate a complete vertical slice for a new resource while enforcing these constraints:

- Controllers are thin (HTTP + DTO mapping only)
- Business logic in Services
- Database logic in Repositories (MongoDB.Driver, async/await)
- Never expose domain Models directly; use DTOs
- AutoMapper for mapping
- FluentValidation for validation
- Mongo models use `BsonId` + `BsonRepresentation(ObjectId)`
- Mongo collections are plural
- RESTful naming + proper HTTP status codes

## Quick start (what to ask the user)

Before generating code, gather:

- Resource name (singular + plural), route (e.g. `products`)
- Mongo collection name (plural; default = plural resource)
- Fields and required constraints
- Whether soft-delete is needed
- Search/list requirements (filtering/paging/sorting)
- Uniqueness rules (e.g. SKU must be unique)

## Output structure (default)

Create (or update) these layers for the new resource:

- **DTOs**: request/response DTOs (no domain model exposure)
- **Validation**: FluentValidation validators for request DTOs
- **Mapping**: AutoMapper profile(s)
- **Repository**: interface + MongoDB implementation (async, no business logic)
- **Service**: interface + implementation (business rules, orchestration, error mapping)
- **Controller**: REST endpoints, thin, returns proper codes
- **DI**: register repository/service, AutoMapper, validators

Keep names consistent across layers (`Product` → `ProductDto`, `CreateProductRequest`, `IProductService`, etc.).

## MongoDB model rules

- Use string `Id` with:
  - `[BsonId]`
  - `[BsonRepresentation(BsonType.ObjectId)]`
- Use `[BsonElement("fieldName")]` when needed for stable field naming.
- Repository should resolve the collection via a single place (e.g. an `IMongoDatabase` + collection name constant).
- Collection name must be plural.

## REST API rules

Use conventional endpoints (default):

- `GET /api/<resource>`: list (support paging/filter if requested)
- `GET /api/<resource>/{id}`: get by id
- `POST /api/<resource>`: create → **201 Created** + `Location` header + response DTO
- `PUT /api/<resource>/{id}` (or `PATCH` if requested): update → **200 OK** (or **204 No Content** if returning nothing)
- `DELETE /api/<resource>/{id}`: delete → **204 No Content**

Status codes:

- **400** for validation failures (FluentValidation)
- **404** when not found
- **409** on uniqueness/conflict rule violations (when applicable)

## Service responsibilities

Services should:

- Enforce invariants and business rules (e.g., uniqueness, state transitions)
- Orchestrate repository calls
- Decide error outcomes (not-found/conflict) and let the controller translate them to HTTP
- Use async all the way (accept `CancellationToken` when project uses it)

Avoid putting HTTP concerns (model binding, `IActionResult`, etc.) in services.

## Repository responsibilities

Repositories should:

- Be thin wrappers around MongoDB.Driver queries/commands
- Use async operations only (`FindAsync`, `InsertOneAsync`, `ReplaceOneAsync`, etc.)
- Not contain business rules (no validation beyond DB-level necessities)

If the feature requires uniqueness, prefer creating an index (unique) and translate duplicate-key exceptions in the Service to a conflict result.

## Mapping + DTO rules

- Domain Model ↔ DTO mapping via AutoMapper
- For creates/updates, map request DTO → Model (or Model patch) in the Service layer
- Response DTO should never contain MongoDB internal types

## Validation rules

- Validate request DTOs with FluentValidation
- Prefer explicit rules for required fields and constraints (length/range/format)
- Ensure the controller/validation pipeline returns **400** on failures

## Implementation workflow

When asked to scaffold a feature:

1. **Define contracts**
   - Create request/response DTOs
   - Define service/repository interfaces
2. **Create domain model**
   - Add MongoDB attributes (`BsonId`, `BsonRepresentation(ObjectId)`)
3. **Repository implementation**
   - Implement Mongo queries/commands (async)
4. **Service implementation**
   - Add business rules + error handling + mapping
5. **Validation**
   - Add FluentValidation validators for request DTOs
6. **Controller**
   - Add endpoints, keep thin, return proper status codes
7. **Wire up DI**
   - Register repository + service + AutoMapper + validators
8. **Sanity check**
   - Verify no domain models are returned from controllers
   - Verify controllers contain no business/DB logic

## Response formatting (how to present the result)

When delivering code, include:

- A short summary (what was created/updated)
- A list of files created/changed
- Minimal test instructions (e.g. run the API, call endpoints)

## Example triggers (when to apply this skill)

Use this skill when the user says things like:

- “Create CRUD endpoints for Products using MongoDB”
- “Scaffold a new Orders feature with repository/service/DTOs”
- “Add a new resource API following Clean Architecture”
- “Generate controller + service + repository + validators + mappings”
