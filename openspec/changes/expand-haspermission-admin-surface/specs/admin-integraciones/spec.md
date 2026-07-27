# Delta for admin-integraciones

## MODIFIED Requirements

### Requirement: Integration Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/integraciones` | List all integrations |
| GET | `/api/admin/integraciones/{id}` | Get integration by id |
| PUT | `/api/admin/integraciones/{id}` | Update integration config |

All endpoints MUST use `[HasPermission("admin.integraciones")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

(Previously: auth used only `[Authorize(Roles = "Administrador")]`)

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

#### Scenario: Admin without admin.integraciones permission

- GIVEN user with rol=Administrador whose role lacks `admin.integraciones`
- WHEN accessing any `/api/admin/integraciones` endpoint
- THEN 403 Forbidden (HasPermission check rejects despite role)
