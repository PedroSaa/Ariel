# Delta for Admin User Management

## MODIFIED Requirements

### Requirement: Admin Endpoints (REQ-13)

The system MUST expose admin user maintenance through routes under `/api/admin/usuarios`. Rut SHALL be included in create payload; email SHALL remain non-updatable. Password policy from REQ-11 MUST be enforced on create and reset-password.

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/usuarios?page&pageSize&rol&departamentoId&activo` | List users (paginated, filterable) returning `{ items, total, page, totalPaginas }` |
| GET | `/api/admin/usuarios/{id}` | Get user by ID |
| POST | `/api/admin/usuarios` | Create user with `{ nombre, email, rut, rol, departamentoId, password }` |
| PUT | `/api/admin/usuarios/{id}` | Update user (nombre, rol, departamentoId) |
| PUT | `/api/admin/usuarios/{id}/activar` | Activate user |
| PUT | `/api/admin/usuarios/{id}/desactivar` | Deactivate user |
| POST | `/api/admin/usuarios/{id}/reset-password` | Admin sets new password |
| PUT | `/api/admin/usuarios/{id}/bloquear` | Block user account |

(Previously: no rut field on create, no bloqueo endpoint, no password policy enforcement)

#### Scenario: Create user with rut
- GIVEN admin sends `{ nombre, email, rut, rol, departamentoId, password }`
- WHEN `POST /api/admin/usuarios`
- THEN 201 + created user with rut stored; password hashed and policy-validated

#### Scenario: Create duplicate email
- GIVEN existing user with same email
- WHEN `POST /api/admin/usuarios`
- THEN 409 Conflict

#### Scenario: Create duplicate rut
- GIVEN existing user with same rut
- WHEN `POST /api/admin/usuarios`
- THEN 409 Conflict

#### Scenario: Create weak password rejected
- GIVEN password violates policy (e.g. `short`)
- WHEN `POST /api/admin/usuarios`
- THEN 400 with password policy violation error

#### Scenario: Block user
- GIVEN an active user
- WHEN `PUT /api/admin/usuarios/{id}/bloquear`
- THEN 200, user.LockedUntil set to UTC now + 30 min, all sessions revoked

#### Scenario: Reset password enforces policy
- GIVEN admin sends `{ nuevaPassword }` that passes policy
- WHEN `POST /api/admin/usuarios/{id}/reset-password`
- THEN 200, password hash updated, all refresh tokens invalidated
