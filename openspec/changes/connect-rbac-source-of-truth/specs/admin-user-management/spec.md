# Delta for admin-user-management

## ADDED Requirements

### Requirement: Enum-to-Rol Bridge (REQ-16)

The system MUST auto-assign `Usuario.RolId` when a user is created or updated with a `rol` (enum) value. The assignment MUST resolve `RolEntity.Id` by matching the enum name against `RolEntity.Nombre` (case-insensitive). When no matching Rol entity exists, the system MUST fall back to the existing behavior (storing only the enum value) and log a warning.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| RolId auto-assigned on create | Admin creates user with `rol: "Operador"` and matching Rol entity exists | POST /api/admin/usuarios | `Usuario.RolId = <Operador-RolEntity.Id>`, `Usuario.RolUsuario = RolUsuario.Operador` |
| RolId auto-assigned on update | Existing user with no RolId is updated with `rol: "Administrador"` | PUT /api/admin/usuarios/{id} | `Usuario.RolId` set to matching entity; historical enum remains |
| Missing Rol entity fallback | No Rol entity with name "Operador" exists | Create/update with `rol: "Operador"` | RolId remains null, enum stored as before, warning logged |
| RolId preserved when rol unchanged | User has RolId set, update payload sends same rol | PUT /api/admin/usuarios/{id} | RolId unchanged (no unnecessary re-query) |

## MODIFIED Requirements

### Requirement: Admin Endpoints (REQ-13)

The system MUST expose admin user maintenance through routes under `/api/admin/usuarios`. Rut SHALL be included in create payload; email SHALL remain non-updatable. Password policy from REQ-11 MUST be enforced on create and reset-password. Create and update MUST auto-assign `RolId` via the enum-to-Rol bridge (REQ-16). The response DTO MUST include `rolId: string | null` alongside the existing `rol` (enum name).
(Previously: endpoints did not auto-assign RolId and response did not include rolId field)

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/usuarios?page&pageSize&rol&departamentoId&activo` | List users (paginated, filterable) returning `{ items, total, page, totalPaginas }` — each item includes `rolId` |
| GET | `/api/admin/usuarios/{id}` | Get user by ID — response includes `rolId` |
| POST | `/api/admin/usuarios` | Create user with `{ nombre, email, rut, rol, departamentoId, password }` — auto-assigns RolId |
| PUT | `/api/admin/usuarios/{id}` | Update user (nombre, rol, departamentoId) — auto-assigns RolId |
| PUT | `/api/admin/usuarios/{id}/activar` | Activate user (unchanged) |
| PUT | `/api/admin/usuarios/{id}/desactivar` | Deactivate user (unchanged) |
| POST | `/api/admin/usuarios/{id}/reset-password` | Admin sets new password (unchanged) |
| PUT | `/api/admin/usuarios/{id}/bloquear` | Block user account (unchanged) |

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| List with canonical contract + rolId | Administrador with valid token, rol=Operador | GET /api/admin/usuarios?page=1&pageSize=20&rol=Operador&activo=true | 200 + `{ items: [{ ..., rolId }], total, page, totalPaginas }` |
| Create with auto-assigned RolId | Admin sends `{ nombre, email, rut, rol, departamentoId, password }` with rol="Operador" | POST /api/admin/usuarios | 201 + created user with `rolId` set and `rol: "Operador"` preserved |
| Create duplicate email | Existing user with same email | POST /api/admin/usuarios | 409 Conflict |
| Create duplicate rut | Existing user with same rut | POST /api/admin/usuarios | 409 Conflict |
| Create weak password rejected | Password violates policy (e.g. `short`) | POST /api/admin/usuarios | 400 with password policy violation error |
| Update with auto-assigned RolId | Existing user with null RolId, update `{ rol: "Administrador" }` | PUT /api/admin/usuarios/{id} | 200, `rolId` set matching Administrador Rol entity; email NOT updatable |
| Toggle active | Existing user | PUT /api/admin/usuarios/{id}/desactivar | 200, user.Activo=false, user cannot authenticate |
| Reset password enforces policy | Admin sends `{ nuevaPassword }` that passes policy | POST /api/admin/usuarios/{id}/reset-password | 200, hash updated, refresh tokens cleared |
| Block user | Active user | PUT /api/admin/usuarios/{id}/bloquear | 200, LockedUntil set to UTC now + 30 min, sessions revoked |

### Requirement: Authorization (REQ-15)

Admin user-management endpoints MUST remain restricted to the `Administrador` role only using `[Authorize(Roles = "Administrador")]`. When the `[HasPermission]` pilot is active (Slice 3), these endpoints MAY additionally carry `[HasPermission("admin.usuarios.ver")]` / `[HasPermission("admin.usuarios.editar")]` alongside `[Authorize]`. Both checks MUST pass for access; `[Authorize]` is evaluated first. The `[Authorize(Roles)]` fallback MUST remain in place — removing it is out of scope.
(Previously: restricted to `[Authorize(Roles = "Administrador")]` only, no `[HasPermission]` coexistence)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Admin access via Authorize | User with rol=Administrador | Any `/api/admin/usuarios` endpoint | 200 OK (Authorize passes, HasPermission not required) |
| Pilot: HasPermission active | Slice 3 active, user missing `admin.usuarios.ver` but is Administrador | GET /api/admin/usuarios | 403 Forbidden (permission check fails) |
| Pilot: both checks pass | Slice 3 active, user with both Administrador role and permission | GET /api/admin/usuarios | 200 OK |
| Non-admin blocked | User with rol=Operador | `/api/admin/usuarios` | 403 Forbidden (unchanged) |
| Unauthenticated blocked | No token | `/api/admin/usuarios` | 401 Unauthorized (unchanged) |
