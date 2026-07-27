# Admin User Management Specification

## Purpose

Administrative CRUD for system users. Restricted to Administrador role only.

## Requirements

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

#### Scenario: List with canonical contract
- GIVEN an Administrador with a valid token
- WHEN `GET /api/admin/usuarios?page=1&pageSize=20&rol=Operador&activo=true`
- THEN 200 + `{ items, total, page, totalPaginas }` filtered by rol and activo

#### Scenario: Unsupported contract drift is rejected
- GIVEN a client sending deprecated or mismatched admin payload fields (e.g., `search`, `totalCount`, `pageNumber`)
- WHEN an admin maintenance request is processed
- THEN the request is rejected according to the API contract instead of silently accepting drift

#### Scenario: Create user with rut
- GIVEN admin sends `{ nombre, email, rut, rol, departamentoId, password }`
- WHEN `POST /api/admin/usuarios`
- THEN 201 + created user with rut stored; password hashed and policy-validated

#### Scenario: Create duplicate email
- GIVEN an existing user with same email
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

#### Scenario: Update user
- GIVEN admin sends `{ nombre, rol, departamentoId }`
- WHEN `PUT /api/admin/usuarios/{id}`
- THEN 200 + updated user; email is NOT updatable via this endpoint

#### Scenario: Toggle active
- GIVEN an existing user
- WHEN `PUT /api/admin/usuarios/{id}/desactivar`
- THEN 200, user.Activo=false, user cannot authenticate

#### Scenario: Reset password enforces policy
- GIVEN admin sends `{ nuevaPassword }` that passes policy
- WHEN `POST /api/admin/usuarios/{id}/reset-password`
- THEN 200, password hash updated, all refresh tokens invalidated

#### Scenario: Block user
- GIVEN an active user
- WHEN `PUT /api/admin/usuarios/{id}/bloquear`
- THEN 200, user.LockedUntil set to UTC now + 30 min, all sessions revoked

### Requirement: UsuariosPage UI (REQ-14)

The system MUST provide a `/admin/usuarios` page with DataGrid, search, filter controls (rol, departamento, activo), pagination, and ModalDialog for create/edit.

#### Scenario: List with filters
- GIVEN an admin on `/admin/usuarios`
- WHEN page loads
- THEN DataGrid shows columns: Nombre, Email, Rol, Departamento, Activo, Acciones
- WHEN admin selects a rol filter
- THEN list updates to show only users of that rol

#### Scenario: Create user modal
- GIVEN admin clicks "Nuevo Usuario"
- WHEN ModalDialog opens with fields: nombre, email, rol (Select), departamento (Select), password
- THEN on submit, `POST /api/admin/usuarios` is called; DataGrid refreshes

#### Scenario: Edit user modal
- GIVEN admin clicks edit icon on a row
- WHEN ModalDialog opens pre-filled (no email field, no password field)
- THEN on submit, `PUT /api/admin/usuarios/{id}` is called; DataGrid refreshes

#### Scenario: Toggle active
- GIVEN a row with Toggle switch
- WHEN admin toggles it off and confirms dialog
- THEN `PUT /api/admin/usuarios/{id}/desactivar` is called; toggle updates

### Requirement: Authorization (REQ-15)

Admin user-management endpoints MUST remain restricted to the `Administrador` role only using `[Authorize(Roles = "Administrador")]`. This capability SHALL keep basic role-based access and MUST NOT expand into granular permissions or broader security redesign.

#### Scenario: Administrador access
- GIVEN user with rol=Administrador
- WHEN accesses any `/api/admin/*` endpoint
- THEN 200 OK

#### Scenario: Operador blocked
- GIVEN user with rol=Operador
- WHEN accesses `/api/admin/usuarios`
- THEN 403 Forbidden

#### Scenario: Unauthenticated blocked
- GIVEN no token
- WHEN accesses `/api/admin/usuarios`
- THEN 401 Unauthorized
