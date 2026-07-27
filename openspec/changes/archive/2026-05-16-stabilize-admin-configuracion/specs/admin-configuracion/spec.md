# Delta for admin-configuracion

## ADDED Requirements

### Requirement: Application Handler Tests

All three handler operations MUST have unit tests (xUnit + Moq).

| Scenario | Given | When | Then |
|----------|-------|------|------|
| List returns entries | repo has 3 config entries | ListConfiguracionQueryHandler handles query | 3 ConfiguracionDto items returned |
| GetByClave finds entry | repo has "NombreInstitucion" | GetConfiguracionQueryHandler with Clave "NombreInstitucion" | ConfiguracionDto with matching clave |
| GetByClave throws on missing | repo is empty | GetConfiguracionQueryHandler with Clave "XYZ" | KeyNotFoundException thrown |
| Upsert creates new | repo has no "MaxAdjuntosMB" | UpsertConfiguracionCommandHandler creates entry | ConfiguracionDto with Id set |
| Upsert updates existing | repo has "NombreInstitucion" | UpsertConfiguracionCommandHandler updates it | Valor changed, ActualizadoEn refreshed |
| Validator rejects empty clave | command with empty Clave | UpsertConfiguracionCommandValidator runs | validation error "La clave es obligatoria." |
| Validator rejects empty valor | command with empty Valor | UpsertConfiguracionCommandValidator runs | validation error "El valor es obligatorio." |

### Requirement: Controller Integration Tests

All three endpoints MUST have integration tests (WebApplicationFactory matching existing admin controller patterns).

| Scenario | Given | When | Then |
|----------|-------|------|------|
| List returns 200 | valid Administrador JWT token | GET /api/admin/configuracion | 200 + ConfiguracionDto array |
| GetByClave returns 200 | entry "NombreInstitucion" exists | GET /api/admin/configuracion/NombreInstitucion | 200 + matching DTO |
| GetByClave returns 404 | clave "XYZ" missing | GET /api/admin/configuracion/XYZ | 404 Not Found |
| Upsert creates | no entry "TestClave" | PUT /api/admin/configuracion { clave, valor, descripcion } | 200 + created DTO |
| Upsert updates | entry "NombreInstitucion" exists | PUT /api/admin/configuracion with new valor | 200 + updated DTO |
| Unauthenticated rejected | no token | PUT /api/admin/configuracion | 401 Unauthorized |

### Requirement: UI Configuración Page Tests

The AdminConfiguracionPage MUST have tests (Vitest + Testing Library) verifying rendering and upsert flow.

| Scenario | Given | When | Then |
|----------|-------|------|------|
| List renders | API returns 4 entries | page renders | each Clave and Valor displayed |
| Upsert submits payload | form filled with clave, valor, descripcion | form submitted | API called with { clave, valor, descripcion } |

### Requirement: Frontend DTO Shape

The frontend ConfiguracionDto interface MUST match the backend response shape.

#### Scenario: DTO includes all fields
- GIVEN the backend returns `{ id, clave, valor, descripcion, actualizadoEn }`
- WHEN the frontend parses the response
- THEN `ConfiguracionDto` SHALL include `id: string`, `clave: string`, `valor: string`, `descripcion: string`, `actualizadoEn: string`

#### Scenario: descripcion is required
- GIVEN a ConfiguracionDto variable
- THEN `descripcion` MUST be typed as `string` (not optional)
- AND `UpsertConfiguracionData` SHALL also have `descripcion: string`

## MODIFIED Requirements

### Requirement: Configuration Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/configuracion` | List all config entries |
| GET | `/api/admin/configuracion/{clave}` | Get config by clave |
| PUT | `/api/admin/configuracion` | Upsert config entry (clave in body) |

All endpoints MUST use `[Authorize(Roles = "Administrador")]`.

Response DTO MUST include: `id`, `clave`, `valor`, `descripcion`, `actualizadoEn`.
(Previously: PUT used `/{clave}` path param; response omitted `id` and `actualizadoEn`)

#### Scenario: List all config
- GIVEN valid Administrador token
- WHEN `GET /api/admin/configuracion`
- THEN 200 + list of entries with id, clave, valor, descripcion, actualizadoEn

#### Scenario: Get config by clave
- GIVEN clave "NombreInstitucion" exists
- WHEN `GET /api/admin/configuracion/NombreInstitucion`
- THEN 200 + `{ id, clave, valor, descripcion, actualizadoEn }`

#### Scenario: Get non-existent clave
- GIVEN clave "XYZ" does not exist
- WHEN `GET /api/admin/configuracion/XYZ`
- THEN 404 Not Found

#### Scenario: Upsert creates new
- GIVEN clave "MaxAdjuntosMB" does not exist
- WHEN `PUT /api/admin/configuracion` with body `{ clave: "MaxAdjuntosMB", valor: "10" }`
- THEN 200 + entry created with CreadoEn set

#### Scenario: Upsert updates existing
- GIVEN clave "NombreInstitucion" already exists
- WHEN `PUT /api/admin/configuracion` with body `{ clave: "NombreInstitucion", valor: "DocFlow Corp" }`
- THEN 200 + entry updated with ActualizadoEn refreshed

### Requirement: Seed Data

The system MUST seed 4 default config entries on startup using idempotent upsert:

| Clave | Valor | Descripción |
|-------|-------|-------------|
| NombreInstitucion | "" | Nombre de la institución |
| LogoUrl | "" | URL del logo institucional |
| MaxAdjuntosMB | "10" | Tamaño máximo de adjuntos en MB |
| EmailSoporte | "" | Correo de soporte técnico |

(Previously: only listed 4 clave names; missing default values or idempotency requirement)

#### Scenario: Seed on fresh database
- GIVEN an empty ConfiguracionSistema table
- WHEN application starts
- THEN 4 default entries exist with specified placeholder values

#### Scenario: Idempotent re-run
- GIVEN the 4 default entries already exist
- WHEN application starts again
- THEN no duplicates are created and existing values are preserved
