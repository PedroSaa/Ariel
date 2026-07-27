# Delta for admin-auditoria

## ADDED Requirements

### Requirement: Export Endpoint

`GET /api/admin/auditoria/exportar` MUST download audit logs as CSV. Requires `[Authorize(Roles = "Administrador")]`. Supports the same filters as the list endpoint.

#### Scenario: Export full audit
- GIVEN audit entries exist
- WHEN `GET /api/admin/auditoria/exportar`
- THEN 200 + CSV file download with Content-Type `text/csv`

#### Scenario: Export with filters
- GIVEN audit entries across multiple actions
- WHEN `GET /api/admin/auditoria/exportar?accion=CrearUsuario&desde=2026-01-01`
- THEN 200 + CSV filtered by accion and date

## MODIFIED Requirements

### Requirement: Audit Log Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/auditoria` | List audit logs (paginated, filterable) |
| GET | `/api/admin/auditoria/{id}` | Get audit log detail |
| GET | `/api/admin/auditoria/exportar` | Export audit logs as CSV |

(Previously: no export endpoint.)

#### Scenario: Filter by accion
- GIVEN audit entries with different Accion values
- WHEN `GET /api/admin/auditoria?pagina=1&limite=20&accion=CrearUsuario`
- THEN 200 + paginated list filtered to entries matching `CrearUsuario`
