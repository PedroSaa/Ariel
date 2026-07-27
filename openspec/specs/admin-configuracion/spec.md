# Admin Configuracion Specification

## Purpose

System-wide key-value configuration management. Restricted to Administrador role only.

## Requirements

### Requirement: ConfiguracionSistema Entity

The system MUST have a `ConfiguracionSistema` entity with fields: Id, Clave (unique), Valor, Descripcion, CreadoEn, ActualizadoEn. EF migration is deferred.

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

The AdminConfiguracionPage MUST have tests (Vitest + Testing Library) verifying rendering, upsert flow, and security section behavior.

| Scenario | Given | When | Then |
|----------|-------|------|------|
| List renders | API returns 11 entries | page renders | each Clave and Valor displayed under correct section |
| Upsert submits payload | form filled with clave, valor, descripcion | form submitted | API called with `{ clave, valor, descripcion }` |
| Security section visible | API returns security keys | page renders | "Seguridad" heading visible with range hints |

(Previously: 2 scenarios only — list render, upsert submit)

### Requirement: Frontend DTO Shape

The frontend ConfiguracionDto interface MUST match the backend response shape.

#### Scenario: DTO includes all fields
- GIVEN the backend returns `{ id, clave, valor, descripcion, actualizadoEn }`
- WHEN the frontend parses the response
- THEN `ConfiguracionDto` SHALL include `id: string`, `clave: string`, `valor: string`, `descripcion: string`, `actualizadoEn: string`

#### Scenario: descripcion is optional in upsert
- GIVEN a ConfiguracionDto variable
- THEN `descripcion` MUST be typed as `string` (the DTO always includes it from the backend)
- AND `UpsertConfiguracionData` SHALL have `descripcion?: string` (optional in both request and command)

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

The system MUST seed 11 default config entries on startup using idempotent upsert: 4 originals plus 7 security policy entries (LockoutMaxIntentos=5, LockoutDuracionMinutos=30, JwtExpirationMinutos=480, TotpWindowSegundos=30, PasswordMinLength=8, PasswordRequireUpper=true, PasswordRequireSpecial=true).

| Clave | Valor | Descripción |
|-------|-------|-------------|
| NombreInstitucion | "" | Nombre de la institución |
| LogoUrl | "" | URL del logo institucional |
| MaxAdjuntosMB | "10" | Tamaño máximo de adjuntos en MB |
| EmailSoporte | "" | Correo de soporte técnico |
| LockoutMaxIntentos | "5" | Fallos antes de bloqueo |
| LockoutDuracionMinutos | "30" | Duración del bloqueo |
| JwtExpirationMinutos | "480" | JWT access token validez |
| TotpWindowSegundos | "30" | Ventana TOTP |
| PasswordMinLength | "8" | Largo mínimo de contraseña |
| PasswordRequireUpper | "true" | Exigir mayúscula |
| PasswordRequireSpecial | "true" | Exigir carácter especial |

(Previously: 4 entries only — NombreInstitucion, LogoUrl, MaxAdjuntosMB, EmailSoporte)

#### Scenario: Seed on fresh database
- GIVEN an empty ConfiguracionSistema table
- WHEN application starts
- THEN all 11 entries exist with specified default values

#### Scenario: Idempotent re-run
- GIVEN the 11 entries already exist with custom values
- WHEN application starts again
- THEN no duplicates and existing custom values preserved

### Requirement: Security Policy Keys (7 entries)

The system MUST seed 7 security-related config entries alongside the existing 4 startup entries. These keys control runtime auth behavior and MUST have typed numeric values with min/max bounds.

| Clave | Tipo | Default | Min | Max | Descripción |
|-------|------|---------|-----|-----|-------------|
| LockoutMaxIntentos | int | 5 | 1 | 10 | Fallos antes de bloqueo |
| LockoutDuracionMinutos | int | 30 | 1 | 1440 | Duración del bloqueo (minutos) |
| JwtExpirationMinutos | int | 480 | 60 | 1440 | JWT access token validez (minutos) |
| TotpWindowSegundos | int | 30 | 10 | 120 | Ventana TOTP (segundos) |
| PasswordMinLength | int | 8 | 6 | 32 | Largo mínimo de contraseña |
| PasswordRequireUpper | bool | true | - | - | Exigir mayúscula |
| PasswordRequireSpecial | bool | true | - | - | Exigir carácter especial |

#### Scenario: Seed on fresh database
- GIVEN an empty ConfiguracionSistema table
- WHEN application starts
- THEN all 11 entries exist (4 original + 7 security) with specified default values

#### Scenario: Idempotent re-run preserves security values
- GIVEN all 11 entries exist with custom LockoutMaxIntentos = 3
- WHEN application starts again
- THEN LockoutMaxIntentos stays 3 (not reset to 5)

### Requirement: Editable vs. Non-Editable Distinction

The system MUST mark security policy keys as a configurable group in the API response. Secrets (JWT Secret, API keys, connection strings) MUST NOT be stored in ConfiguracionSistema and MUST NOT appear in any admin config endpoint response.

#### Scenario: Admins see security keys but NOT secrets
- GIVEN an Administrador token
- WHEN `GET /api/admin/configuracion` returns entries
- THEN response SHALL include security keys (LockoutMaxIntentos, etc.)
- AND response MUST NOT include any keys named `*Secret*`, `*ApiKey*`, `*ConnectionString*`

### Requirement: Range Validation for Security Keys

The UpsertConfiguracion API MUST reject numeric security keys with out-of-range values before persisting. Boolean security keys (`PasswordRequireUpper`, `PasswordRequireSpecial`) MUST reject non-boolean strings.

#### Scenario: Reject lockout below minimum
- GIVEN an Administrador token
- WHEN `PUT /api/admin/configuracion` with `{ clave: "LockoutMaxIntentos", valor: "0" }`
- THEN 400 with validation error describing the allowed range (1–10)

#### Scenario: Reject JWT expiry above maximum
- GIVEN an Administrador token
- WHEN `PUT /api/admin/configuracion` with `{ clave: "JwtExpirationMinutos", valor: "9999" }`
- THEN 400 with validation error describing the allowed range (60–1440)

#### Scenario: Reject boolean key with non-boolean
- GIVEN an Administrador token
- WHEN `PUT /api/admin/configuracion` with `{ clave: "PasswordRequireUpper", valor: "yes" }`
- THEN 400 with validation error indicating the value must be "true" or "false"

### Requirement: UI Security Section Grouping

The AdminConfiguracionPage MUST render security policy keys in a visually distinct "Seguridad" section with labeled controls and inline range hints. Section MUST NOT contain any editable password field.

#### Scenario: Security section renders separately
- GIVEN AdminConfiguracionPage loaded with all 11 entries
- WHEN the page renders
- THEN security keys appear under a "Seguridad" group heading
- AND numeric controls show min/max range hint (e.g., "1–10")

#### Scenario: No password input in security section
- GIVEN AdminConfiguracionPage rendered
- WHEN inspecting the Security section
- THEN there is NO `<input type="password">` element
