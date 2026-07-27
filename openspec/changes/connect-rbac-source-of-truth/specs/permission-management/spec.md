# Delta for permission-management

## ADDED Requirements

### Requirement: [HasPermission] Pilot Activation (REQ-08)

The system MUST support a gated activation of `[HasPermission]` on admin controllers during the bridge migration. The pilot SHALL add `[HasPermission("admin.usuarios.ver")]` and/or `[HasPermission("admin.usuarios.editar")]` to the admin-user-management controller (`/api/admin/usuarios/*`) ASIDE the existing `[Authorize(Roles = "Administrador")]`. The `[Authorize]` fallback MUST remain in place — removing it is out of scope. The pilot MUST NOT be active until Slice 1 (seed + RolId) is validated.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Pilot inactive (start state) | Slice 1 not yet validated | Request to `/api/admin/usuarios` | `[Authorize]` enforces role only; `[HasPermission]` is present but not yet decoding permisos (or always passes) |
| Pilot active after Slice 1 | Slice 1 validated, user is Administrador but lacks `admin.usuarios.ver` | Request to `/api/admin/usuarios` | 403 Forbidden — HasPermission rejects despite role match |
| Both checks pass | Slice 1 validated, user is Administrador AND has `admin.usuarios.ver` | Request to `/api/admin/usuarios` | 200 OK |
| Coexistence preserved | Controller with both `[Authorize(Roles)]` + `[HasPermission]` | Non-Administrador tries any action | 403 from `[Authorize]` first (existing behavior unchanged) |

## REMOVED Requirements

None. All existing `[HasPermission]` requirements in the permission-management spec remain valid and unchanged.
