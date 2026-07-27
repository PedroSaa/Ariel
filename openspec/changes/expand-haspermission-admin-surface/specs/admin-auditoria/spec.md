# Delta for admin-auditoria

## MODIFIED Requirements

### Requirement: Audit Log Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/auditoria` | List audit logs (paginated, filterable) |
| GET | `/api/admin/auditoria/{id}` | Get audit log detail |

All endpoints MUST use `[HasPermission("admin.auditoria.ver")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

(Previously: auth used only `[Authorize(Roles = "Administrador")]`)

#### Scenario: List paginated

- GIVEN audit entries exist
- WHEN `GET /api/admin/auditoria?pagina=1&limite=20&usuarioId=5&entidad=Usuario`
- THEN 200 + paginated list filtered by usuarioId and entidad

#### Scenario: Filter by date range

- GIVEN audit entries across multiple dates
- WHEN `GET /api/admin/auditoria?desde=2026-01-01&hasta=2026-01-31`
- THEN 200 + only entries within the date range

#### Scenario: Get detail

- GIVEN audit entry with id=10 exists
- WHEN `GET /api/admin/auditoria/10`
- THEN 200 + full entry including Detalle JSON

#### Scenario: Unauthorized — non-Administrador

- GIVEN user with rol=Operador
- WHEN accessing any `/api/admin/auditoria` endpoint
- THEN 403 Forbidden

#### Scenario: Admin without admin.auditoria.ver permission

- GIVEN user with rol=Administrador whose role lacks `admin.auditoria.ver`
- WHEN accessing any `/api/admin/auditoria` endpoint
- THEN 403 Forbidden (HasPermission check rejects despite role)
