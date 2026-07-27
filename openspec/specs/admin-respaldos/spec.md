# Admin Respaldos Specification

## Purpose

Manual backup trigger and list. Stub implementation — no real backup engine.

## Requirements

### Requirement: Respaldo Entity

The system MUST have a `Respaldo` entity with fields: Id, Nombre, FechaCreacion, TamanioBytes, Estado (enum: Pendiente, Completado, Fallido), Ruta. EF migration is deferred.

### Requirement: Backup Endpoints

| Method | Path | Description |
|--------|------|-------------|
| POST | `/api/admin/respaldos/trigger` | Trigger a new backup |
| GET | `/api/admin/respaldos` | List available backups |

All endpoints MUST use `[Authorize(Roles = "Administrador")]`.

#### Scenario: Trigger backup (stub)
- GIVEN admin calls trigger endpoint
- WHEN `POST /api/admin/respaldos/trigger`
- THEN 201 + a new `Respaldo` record is created with Estado=Completado immediately (stub behavior)
- AND Nombre is auto-generated (e.g. `backup-{timestamp}`)

#### Scenario: List backups
- GIVEN at least one Respaldo record exists
- WHEN `GET /api/admin/respaldos`
- THEN 200 + list with Id, Nombre, FechaCreacion, TamanioBytes, Estado, Ruta

#### Scenario: Unauthorized access
- GIVEN non-Administrador token
- WHEN `POST /api/admin/respaldos/trigger`
- THEN 403 Forbidden

### Requirement: Frontend Display Fields

The admin-respaldos page MUST display `tamanioBytes` and `ruta` columns in the backup table. The frontend `RespaldoDto` interface MUST include `tamanioBytes: number` and `ruta: string`.

#### Scenario: Page renders tamanioBytes and ruta columns
- GIVEN the trigger endpoint returns a RespaldoDto with all fields
- WHEN the admin-respaldos page renders the backup table
- THEN each row shows Nombre, FechaCreacion, TamanioBytes, Ruta, and Estado columns

### Requirement: Handler Unit Tests

The Application layer MUST include xUnit unit tests for `TriggerRespaldoCommandHandler` and `ListRespaldosQueryHandler`, using Moq and FluentAssertions.

#### Scenario: TriggerRespaldo creates stub record
- GIVEN a mock `IRespaldoRepository`
- WHEN `TriggerRespaldoCommandHandler.Handle` is invoked
- THEN it returns a `RespaldoDto` with Estado=Completado, TamanioBytes=0, Ruta="/respaldos/stub"

#### Scenario: ListRespaldos returns all records
- GIVEN a mock `IRespaldoRepository` seeded with 2 records
- WHEN `ListRespaldosQueryHandler.Handle` is invoked
- THEN it returns 2 items, each with all DTO fields populated

### Requirement: Controller Integration Tests

The API layer MUST include WebApplicationFactory integration tests for `AdminRespaldosController`.

#### Scenario: Trigger returns 201
- GIVEN an authenticated Administrador client
- WHEN `POST /api/admin/respaldos/trigger` is called
- THEN 201 Created + a valid `RespaldoDto` body

#### Scenario: List returns 200
- GIVEN an authenticated Administrador client and seeded data
- WHEN `GET /api/admin/respaldos` is called
- THEN 200 OK + a list of `RespaldoDto` items

#### Scenario: Unauthenticated trigger returns 401
- GIVEN no auth header
- WHEN `POST /api/admin/respaldos/trigger` is called
- THEN 401 Unauthorized

### Requirement: UI Page Test

The UI MUST include a Vitest + Testing Library test for `AdminRespaldosPage`.

#### Scenario: Empty state renders placeholder
- GIVEN no backups exist
- WHEN AdminRespaldosPage renders
- THEN "No hay respaldos registrados." is visible

#### Scenario: Trigger button calls API on click
- GIVEN AdminRespaldosPage is rendered
- WHEN "Generar Respaldo" button is clicked
- THEN triggerRespaldo API is called once
