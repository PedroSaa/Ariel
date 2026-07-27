# Admin Auditoria Specification

## Purpose

Immutable audit log of admin actions. Restricted to Administrador role only.

## Requirements

### Requirement: RegistroAuditoria Entity

The system MUST have a `RegistroAuditoria` entity with fields: Id, UsuarioId, Accion, Entidad, EntidadId, Detalle, CreadoEn, DireccionIp (string?, max 45), UserAgent (string?, max 500). Records MUST be write-only (no update, no delete). The `Crear()` factory method accepts optional parameters for DireccionIp and UserAgent. EF migration is deferred.

#### Scenario: Entity created with IP/UA
- GIVEN the factory receives optional IP and UA values
- WHEN `Crear()` executes
- THEN the returned entity has `DireccionIp` and `UserAgent` populated
- AND all existing fields are still set

### Requirement: Audit Write via IAuditoriaRepository

Application handlers for write operations (users, departments, config) MUST inject `IAuditoriaRepository` and call it to record the action after successful persistence.

#### Scenario: Audit on user create
- GIVEN admin creates a user successfully
- WHEN the Application handler completes
- THEN a `RegistroAuditoria` entry is written with Accion="CrearUsuario", Entidad="Usuario", EntidadId={new id}

#### Scenario: Audit on department deactivate
- GIVEN admin deactivates a department
- WHEN the Application handler completes
- THEN a `RegistroAuditoria` entry is written with Accion="DesactivarDepartamento"

### Requirement: IP y UserAgent Capture

The system MUST capture `DireccionIp` (string?, max 45) and `UserAgent` (string?, max 500) automatically via middleware using `IHttpContextAccessor`. The `RegistroAuditoria` factory method `Crear()` MUST accept optional parameters for these values. Capture MUST NOT require modifying individual audit call sites.

**Acceptance**: Every audit entry has IP/UA populated when headers are present, `null` otherwise.

#### Scenario: Headers present
- GIVEN a request with `X-Forwarded-For: 192.168.1.1` and `User-Agent: Mozilla/5.0`
- WHEN an auditable action executes
- THEN the entry has `DireccionIp = "192.168.1.1"` and `UserAgent = "Mozilla/5.0"`

#### Scenario: No IP or UA headers
- GIVEN a request without those headers
- WHEN an auditable action executes
- THEN the entry has `DireccionIp = null` and `UserAgent = null`

### Requirement: Audit Log Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/auditoria` | List audit logs (paginated, filterable by usuarioId, usuarioNombre, entidad, desde, hasta) |
| GET | `/api/admin/auditoria/{id}` | Get audit log detail |
| GET | `/api/admin/auditoria/valores-filtro` | Get distinct Accion/Entidad for dropdowns |

All endpoints MUST use `[Authorize(Roles = "Administrador")]`.

#### Scenario: List paginated
- GIVEN audit entries exist
- WHEN `GET /api/admin/auditoria?pagina=1&limite=20&usuarioId=5&entidad=Usuario`
- THEN 200 + paginated list filtered by usuarioId and entidad

#### Scenario: Filter by date range
- GIVEN audit entries across multiple dates
- WHEN `GET /api/admin/auditoria?desde=2026-01-01&hasta=2026-01-31`
- THEN 200 + only entries within the date range

#### Scenario: List with name filter
- GIVEN audit entries exist with matching and non-matching names
- WHEN `GET /api/admin/auditoria?usuarioNombre=Pérez`
- THEN 200 with only entries matching the name filter
- AND existing filters (`usuarioId`, `entidad`, `desde`, `hasta`) still work

#### Scenario: Get detail
- GIVEN audit entry with id=10 exists
- WHEN `GET /api/admin/auditoria/10`
- THEN 200 + full entry including Detalle JSON

### Requirement: Dropdown Filter Endpoint

The system MUST expose `GET /api/admin/auditoria/valores-filtro` returning distinct `Accion` and `Entidad` values from existing audit data. Response shape: `{ acciones: string[], entidades: string[] }`. MUST use `[Authorize(Roles = "Administrador")]`.

**Acceptance**: Endpoint returns unique values from audit table, never errors.

#### Scenario: Values returned
- GIVEN audit entries exist with diverse Accion and Entidad values
- WHEN `GET /api/admin/auditoria/valores-filtro` is called
- THEN 200 with arrays containing distinct values

#### Scenario: Empty database
- GIVEN no audit entries exist
- WHEN the endpoint is called
- THEN 200 with `{ acciones: [], entidades: [] }`

### Requirement: Filtro por Nombre de Usuario

The list endpoint MUST accept `usuarioNombre` (string) for partial text match. Repository MUST LEFT JOIN `SePersonal` and filter against `nombres || apellido_paterno` using `LIKE` / `Contains`. Existing `usuarioId` filter SHALL remain functional.

**Acceptance**: Both GUID and name-based filters work independently and together.

#### Scenario: Filter by name
- GIVEN entries from "Juan Pérez" and "María García"
- WHEN `GET /api/admin/auditoria?usuarioNombre=Pérez`
- THEN only "Juan Pérez" entries are returned

#### Scenario: Empty name filter
- GIVEN `usuarioNombre` is empty or omitted
- THEN no name filter is applied (all entries returned)

### Requirement: EF Migration — IP/UA Columns

A new migration MUST add `direccion_ip` (varchar(45), nullable) and `user_agent` (varchar(500), nullable) to `RegistrosAuditoria`. An index on `(usuario_id, creado_en)` MUST exist — create if missing.

**Acceptance**: `dotnet ef database update` succeeds and columns are present.

#### Scenario: Migration applied
- GIVEN the migration is generated
- WHEN `dotnet ef database update` executes
- THEN both columns exist with correct types
- AND the composite index is present

### Requirement: Frontend PagedResult field alignment

The UI `PagedResult<T>` in `adminAuditoriaApi.ts` MUST use `total`, `page`, `totalPaginas` to match the canonical backend shape. The pagination UI in `AdminAuditoriaPage.tsx` MUST consume the correct fields.

#### Scenario: Pagination displays correct record count

- GIVEN the backend returns `{ items, total: 50, page: 1, totalPaginas: 3 }`
- WHEN `getAuditoria()` resolves
- THEN the page shows "50 registros" (using `data.total`)
- AND the "Siguiente" button is enabled because `page (1) < totalPaginas (3)`

#### Scenario: Last page disables next button

- GIVEN the backend returns `{ items, total: 5, page: 3, totalPaginas: 3 }`
- WHEN the page renders
- THEN the "Siguiente" button is disabled (page >= totalPaginas)

### Requirement: Frontend RegistroAuditoriaDto

The frontend `RegistroAuditoriaDto` MUST include `detalle?: string`, `usuarioNombre?: string`, `direccionIp?: string`, and `userAgent?: string`.

**Acceptance**: All new fields are populated from API response or undefined.

#### Scenario: List items carry detalle from API

- GIVEN the JSON response body includes `"detalle"` in each audit entry
- WHEN `getAuditoria()` maps the response to `RegistroAuditoriaDto`
- THEN each item in `items` has a `detalle` field of type `string | undefined`

#### Scenario: Detail endpoint returns detalle

- GIVEN `getRegistroAuditoria(id)` resolves with a response containing `"detalle"`
- THEN the returned DTO exposes `detalle?: string`

#### Scenario: New fields in list response
- GIVEN the API returns items with `usuarioNombre`, `direccionIp`, `userAgent`
- WHEN `getAuditoria()` maps the response
- THEN each item exposes the new fields

### Requirement: Frontend — Mostrar Nombre en Columna Usuario

The "Usuario" table column MUST display `usuarioNombre` from the DTO. The UUID (`usuarioId`) SHALL render only as fallback when `usuarioNombre` is null.

**Acceptance**: Table shows names, never raw UUIDs unless data is missing.

#### Scenario: Name present
- GIVEN entries with `usuarioNombre: "Juan Pérez"` and `usuarioNombre: "María García"`
- WHEN the table renders
- THEN each row shows the name

#### Scenario: Name null fallback
- GIVEN an entry with `usuarioNombre: null` and `usuarioId: "abc-123"`
- WHEN the table renders
- THEN the column shows `"abc-123"`

### Requirement: Frontend — Dropdown Filtros Acción y Entidad

The "Acción" and "Entidad" filters MUST be Mantine `Select` components populated from `/valores-filtro`. If the endpoint fails, the UI SHALL degrade to free-text inputs.

**Acceptance**: Dropdowns populate on load, gracefully degrade on error.

#### Scenario: Dropdowns populate
- GIVEN the endpoint returns `{ acciones: ["CrearUsuario"], entidades: ["Usuario"] }`
- WHEN the page loads
- THEN both Select components have their options

#### Scenario: Endpoint failure
- GIVEN the endpoint returns 500
- WHEN the page loads
- THEN both filters show free-text inputs
- AND an error toast MAY be shown

### Requirement: Frontend — Búsqueda por Nombre de Usuario

The user filter MUST be a text input sending `usuarioNombre` as query parameter, replacing the previous `usuarioId` (GUID) filter.

**Acceptance**: Filter input sends string query, not GUID.

#### Scenario: Search by partial name
- GIVEN the user types "Pérez" and triggers search
- WHEN the API call fires
- THEN it includes `usuarioNombre=Pérez`
- AND results are filtered accordingly

### Requirement: Frontend — Badges Coloreados

The "Acción" column MUST render Mantine `Badge` with colors: security-critical (`LoginFailed`, `CuentaBloqueada`, `AutenticacionFallida`) → `red`; auth (`AutenticacionExitosa`, `SesionCerrada`) → `orange`; all others → `blue`.

**Acceptance**: Each action type renders with correct badge color.

#### Scenario: Correct badge colors
- GIVEN entries with `Accion = "LoginFailed"`, `"AutenticacionExitosa"`, `"CrearUsuario"`
- WHEN the table renders
- THEN "LoginFailed" is red, "AutenticacionExitosa" is orange, "CrearUsuario" is blue

### Requirement: Frontend — IP/UA en Modal de Detalle

The detail view MUST display `DireccionIp` and `UserAgent` fields. When null, SHALL render `"—"`.

**Acceptance**: Detail modal shows IP, UA, or placeholder.

#### Scenario: Values present
- GIVEN an entry with `DireccionIp = "10.0.0.1"` and `UserAgent = "Mozilla/5.0"`
- WHEN the detail modal opens
- THEN both fields display their values

#### Scenario: Values null
- GIVEN `DireccionIp = null` and `UserAgent = null`
- WHEN the detail modal opens
- THEN both fields show `"—"`

### Requirement: Structured Detalle (JSON)

The `Detalle` field SHOULD store a JSON object with optional properties: `valorAnterior` (string?), `valorNuevo` (string?), `metadata` (string? — nested JSON). Old entries with plain text in `Detalle` MUST render as-is without breaking. The `DetalleAuditoria` record type is internal to the API layer.

**Acceptance**: New entries write structured JSON; old entries display legacy text.

#### Scenario: Structured detalle written
- GIVEN an auditable change with before/after values
- WHEN the audit entry is created
- THEN `Detalle` contains `{"valorAnterior": "old", "valorNuevo": "new"}`

#### Scenario: Legacy plain text fallback
- GIVEN an entry with `Detalle = "Usuario modificado manualmente"`
- WHEN the detail endpoint returns it
- THEN the string is returned as-is (no JSON parse error)

### Requirement: Límite de Exportación CSV

The CSV export endpoint SHOULD reject requests that would return more than 10,000 rows (configurable via `appsettings.json`) with HTTP 400. Requests within the limit MUST proceed normally.

**Acceptance**: Export is capped; user receives clear error when over limit.

#### Scenario: Export under limit
- GIVEN a filter matching 5,000 rows (less than 10,000)
- WHEN the export endpoint is called
- THEN CSV file is returned with 200

#### Scenario: Export exceeds limit
- GIVEN a filter matching 15,000 rows
- WHEN the export endpoint is called
- THEN HTTP 400 is returned with message indicating the limit

### Requirement: Handler unit tests

`ListAuditoriaQueryHandler` and `GetAuditoriaQueryHandler` MUST have unit tests under `Application.Tests/Admin/Auditoria/` using xUnit + Moq. Tests MUST cover `usuarioNombre` filter and IP/UA fields in DTO mapping.

#### Scenario: List with filters returns filtered results

- GIVEN `ListAuditoriaQuery` with `usuarioId` and `entidad` filters
- WHEN `ListAuditoriaQueryHandler.Handle()` executes
- THEN it queries `IAuditoriaRepository` with matching predicates
- AND returns a `PagedResult<RegistroAuditoriaDto>` with matching items

#### Scenario: List with no matches returns empty page

- GIVEN `ListAuditoriaQuery` matching zero records
- WHEN the handler executes
- THEN it returns `PagedResult` with an empty `items` array and `total = 0`

#### Scenario: List filters by usuarioNombre
- GIVEN `ListAuditoriaQuery` with `UsuarioNombre = "Pérez"`
- WHEN the handler executes
- THEN it queries repository with name predicate
- AND returns matching results

#### Scenario: Get by existing id returns entity

- GIVEN `GetAuditoriaQuery` with `Id = 10` for an existing record
- WHEN `GetAuditoriaQueryHandler.Handle()` executes
- THEN it returns the matching `RegistroAuditoriaDto` with all fields populated

#### Scenario: DTO includes IP/UA
- GIVEN repository returns entity with IP and UA
- WHEN mapped to DTO
- THEN `direccionIp` and `userAgent` are populated

#### Scenario: Get by non-existing id returns null

- GIVEN `GetAuditoriaQuery` with an `Id` that does not exist in the repository
- WHEN `GetAuditoriaQueryHandler.Handle()` executes
- THEN it returns `null`

### Requirement: Shared PagedResult type

`PagedResult<T>` SHOULD be extracted to `ui/src/types/api.ts` and imported by all admin API modules.

#### Scenario: adminAuditoriaApi imports shared type

- GIVEN `ui/src/types/api.ts` exports `PagedResult<T>`
- WHEN `adminAuditoriaApi.ts` is updated
- THEN `PagedResult` is imported from `../../types/api` instead of defined inline

#### Scenario: adminUsuariosApi reuses shared type

- GIVEN the shared `PagedResult<T>` exists in `ui/src/types/api.ts`
- WHEN `adminUsuariosApi.ts` is updated
- THEN it imports `PagedResult` from `../../types/api`
- AND the inline `PagedResult<T>` definition is removed

### Requirement: Auth Domain Event Handlers (REQ-16)

The system MUST provide 5 MediatR `INotificationHandler<T>` implementations that listen for auth domain events and write corresponding `RegistroAuditoria` entries. Each handler SHALL inject `IAuditoriaRepository` and record after successful handling.

| Domain Event | Accion | Entidad | EntidadId | Detalle |
|-------------|--------|---------|-----------|---------|
| `UsuarioAutenticado` | `AutenticacionExitosa` | `Usuario` | UsuarioId | `{ ip, metodo: "password" / "claveunica" / "totp" }` |
| `UsuarioBloqueado` | `CuentaBloqueada` | `Usuario` | UsuarioId | `{ duracionMinutos: 30, intentosFallidos }` |
| `MFAActivado` | `MFAActivado` | `Usuario` | UsuarioId | `{ accion: "activar" / "desactivar" }` |
| `SesionCerrada` | `SesionCerrada` | `Usuario` | UsuarioId | `{ ip }` |
| `RefreshTokenRotado` | `RefreshTokenRotado` | `Usuario` | UsuarioId | `{ tokenExpirado: false }` |

#### Scenario: UsuarioAutenticado handler writes audit
- GIVEN `UsuarioAutenticado` event with UsuarioId=123, ip="10.0.0.1", metodo="password"
- WHEN handler processes the event
- THEN `IAuditoriaRepository.Add` is called with Accion="AutenticacionExitosa", EntidadId="123", Detalle containing ip and metodo

#### Scenario: UsuarioBloqueado handler writes audit
- GIVEN `UsuarioBloqueado` event after 5 failed attempts
- WHEN handler processes
- THEN audit entry written with Accion="CuentaBloqueada", Detalle includes duracionMinutos=30 and intentosFallidos

#### Scenario: MFAActivado handler for enable
- GIVEN `MFAActivado` event with enable=true
- WHEN handler processes
- THEN audit entry with Accion="MFAActivado", Detalle `{ accion: "activar" }`

#### Scenario: MFAActivado handler for disable
- GIVEN `MFAActivado` event with enable=false
- WHEN handler processes
- THEN audit entry with Accion="MFAActivado", Detalle `{ accion: "desactivar" }`

#### Scenario: SesionCerrada handler
- GIVEN `SesionCerrada` event
- WHEN handler processes
- THEN audit entry written with Accion="SesionCerrada"

#### Scenario: RefreshTokenRotado handler
- GIVEN `RefreshTokenRotado` event
- WHEN handler processes
- THEN audit entry written with Accion="RefreshTokenRotado", Detalle `{ tokenExpirado: false }`
