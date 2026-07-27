# Admin Integraciones Specification

## Purpose

Viewer/editor for external integration configurations (stubs only — no real HTTP calls).

## Requirements

### Requirement: ConfiguracionIntegracion Entity

The system MUST have a `ConfiguracionIntegracion` entity with fields: Id, Nombre, Tipo (enum: DocDigital, FirmaGob, SII), BaseUrl, ApiKey, Activo, CreadoEn, ActualizadoEn. EF migration is deferred.

### Requirement: Integration Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/integraciones` | List all integrations |
| GET | `/api/admin/integraciones/{id}` | Get integration by id |
| PUT | `/api/admin/integraciones/{id}` | Update integration config |

All endpoints MUST use `[Authorize(Roles = "Administrador")]`.

#### Scenario: List integrations
- GIVEN stub data seeded for DocDigital, FirmaGob, SII
- WHEN `GET /api/admin/integraciones`
- THEN 200 + list with Id, Nombre, Tipo, Activo

#### Scenario: Get integration detail
- GIVEN integration with id=1 exists
- WHEN `GET /api/admin/integraciones/1`
- THEN 200 + full config including BaseUrl (ApiKey MUST be masked: `****`)

#### Scenario: Update integration
- GIVEN admin sends `{ baseUrl, apiKey, activo }`
- WHEN `PUT /api/admin/integraciones/{id}`
- THEN 200 + integration updated; real HTTP call is NOT made

#### Scenario: Unauthorized access
- GIVEN non-Administrador token
- WHEN `GET /api/admin/integraciones`
- THEN 403 Forbidden

### Requirement: ActualizarIntegracionData.baseUrl Required

`ActualizarIntegracionData.baseUrl` MUST be `string` (required), not `string?`.

#### Scenario: UI sends required baseUrl
- GIVEN the user opens the edit modal for an integration
- WHEN the form submits
- THEN `baseUrl` is sent as a required string — TypeScript enforces non-null

### Requirement: activo Toggle in Edit Modal

The edit modal MUST include a checkbox/switch for the `activo` field, initialized from the integration's current value.

#### Scenario: Toggle shows current state
- GIVEN the edit modal is open for an integration where `activo = true`
- WHEN the modal renders
- THEN the activo toggle shows checked / "Activo"

#### Scenario: Toggled value is sent in PUT
- GIVEN the edit modal is open
- WHEN the user toggles activo and clicks Guardar
- THEN the PUT body includes `activo` with the toggled boolean

### Requirement: Seed Data for Stub Integrations

The system MUST seed 3 stub integrations when the database is empty:

| Tipo | Nombre | BaseUrl | ApiKey (faked) | Activo |
|------|--------|---------|----------------|--------|
| DocDigital | DocDigital | `https://api.doc.digital.gob.cl` | `sk_dd_...` | true |
| FirmaGob | FirmaGob | `https://api.firma.digital.gob.cl` | `sk_fg_...` | true |
| SII | SII | `https://www.sii.cl` | `sk_sii_...` | true |

#### Scenario: Seeds returned on first GET
- GIVEN the database is empty
- WHEN `GET /api/admin/integraciones`
- THEN 200 + 3 entries with Nombre, Tipo, BaseUrl, ApiKey masked, Activo=true

### Requirement: Handler + Validator Tests

The system MUST have xUnit + Moq tests covering 3 handlers and 1 validator (4 files).

| Test File | Scenarios |
|-----------|-----------|
| `ListIntegracionesQueryHandlerTests` | Returns all, returns empty list |
| `GetIntegracionQueryHandlerTests` | Returns by ID, throws KeyNotFoundException |
| `ActualizarIntegracionCommandHandlerTests` | Updates all fields, keeps ApiKey when null, throws KeyNotFoundException |
| `ActualizarIntegracionCommandValidatorTests` | Valid command no errors, empty BaseUrl error |

### Requirement: Controller Integration Tests

The system MUST have WebApplicationFactory tests covering all 3 endpoints (1 file).

| Scenario | Expected |
|----------|----------|
| GET list with seed data | 200 OK + list |
| GET by existing ID | 200 OK + detail |
| GET by non-existent ID | 404 Not Found |
| PUT valid data | 200 OK + updated |
| GET without Administrador role | 403 Forbidden |

### Requirement: UI Page Tests

The system MUST have Vitest + Testing Library tests (1 file).

| Scenario | Expected |
|----------|----------|
| Renders integration list from API | Names and status badges visible |
| Opens edit modal, toggles activo, submits | PUT called with updated activo |
