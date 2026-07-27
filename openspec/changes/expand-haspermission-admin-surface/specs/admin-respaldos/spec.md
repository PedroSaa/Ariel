# Delta for admin-respaldos

## MODIFIED Requirements

### Requirement: Backup Endpoints

| Method | Path | Description |
|--------|------|-------------|
| POST | `/api/admin/respaldos/trigger` | Trigger a new backup |
| GET | `/api/admin/respaldos` | List available backups |

All endpoints MUST use `[HasPermission("admin.respaldos")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

(Previously: auth used only `[Authorize(Roles = "Administrador")]`)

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

#### Scenario: Admin without admin.respaldos permission

- GIVEN user with rol=Administrador whose role lacks `admin.respaldos`
- WHEN accessing any `/api/admin/respaldos` endpoint
- THEN 403 Forbidden (HasPermission check rejects despite role)
