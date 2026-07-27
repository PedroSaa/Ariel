# Delta for user-profile

## MODIFIED Requirements

### Requirement: Profile Endpoint (REQ-11)

`PUT /api/auth/profile` MUST update editable profile fields and return the canonical authenticated-user shape (`{ id, nombre, email, rut, rol, departamentoId, activo }`). `PUT /api/auth/profile/password` MUST verify `currentPassword`, enforce the existing password policy, and invalidate active refresh sessions (and thus the `access_token` cookie, which becomes invalid when the refresh token is cleared). The capability SHALL use this single profile contract only. Requires valid authentication (cookie or Bearer).
(Previously: "Requires valid Bearer token". Password change invalidated refresh sessions but cookie clearing was implicit.)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Update name | Authenticated user with valid cookie or Bearer | `PUT /api/auth/profile { nombreCompleto: "Nuevo Nombre" }` | 200 + canonical user shape, `Usuario.NombreCompleto` changed |
| Update email | Authenticated user with valid auth | `PUT /api/auth/profile { email: "nuevo@docflow.cl" }` | 200, email updated |
| Change password | User knows current password | `PUT /api/auth/profile/password { currentPassword, newPassword }` | 200, password hash updated, all refresh tokens invalidated, access_token cookie becomes invalid on next refresh attempt |
| Wrong current password | Incorrect currentPassword | `PUT /api/auth/profile/password` | 400 `{ message: "Contraseña actual incorrecta." }` |
| Weak new password | newPassword fails policy | `PUT /api/auth/profile/password` | 400 with validation errors |

### Requirement: ProfilePage UI (REQ-12)

No changes to UI behavior. The page already calls `GET /api/auth/me` on mount for data loading — this continues to work with cookie auth. No spec changes needed for this requirement.

## REMOVED Requirements

None.
