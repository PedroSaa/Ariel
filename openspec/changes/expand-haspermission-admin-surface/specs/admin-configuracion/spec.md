# Delta for admin-configuracion

## MODIFIED Requirements

### Requirement: Configuration Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/configuracion` | List all config entries |
| GET | `/api/admin/configuracion/{clave}` | Get config by clave |
| PUT | `/api/admin/configuracion` | Upsert config entry (clave in body) |

All endpoints MUST use `[HasPermission("admin.configuracion")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

(Previously: auth used only `[Authorize(Roles = "Administrador")]`)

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

#### Scenario: Unauthenticated rejected

- GIVEN no token
- WHEN `PUT /api/admin/configuracion`
- THEN 401 Unauthorized

#### Scenario: Unauthorized — non-Administrador

- GIVEN user with rol=Operador
- WHEN accessing any `/api/admin/configuracion` endpoint
- THEN 403 Forbidden

#### Scenario: Admin without admin.configuracion permission

- GIVEN user with rol=Administrador whose role lacks `admin.configuracion`
- WHEN accessing any `/api/admin/configuracion` endpoint
- THEN 403 Forbidden (HasPermission check rejects despite role)
