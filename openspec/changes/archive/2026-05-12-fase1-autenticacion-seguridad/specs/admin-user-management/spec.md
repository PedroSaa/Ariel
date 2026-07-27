# Admin User Management Specification

## Purpose

Administrative CRUD for system users. Restricted to Administrador and Operador roles only.

## Requirements

### Requirement: Admin Endpoints (REQ-13)

The system MUST provide the following admin endpoints under `/api/admin/usuarios`:

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/usuarios` | List all users (paginated, searchable) |
| GET | `/api/admin/usuarios/{id}` | Get user by ID |
| POST | `/api/admin/usuarios` | Create new user |
| PUT | `/api/admin/usuarios/{id}` | Update user (name, email, rol, departamento, activo) |
| PUT | `/api/admin/usuarios/{id}/activar` | Activate user |
| PUT | `/api/admin/usuarios/{id}/desactivar` | Deactivate user (soft-disable, no delete) |
| POST | `/api/admin/usuarios/{id}/reset-password` | Reset password (admin sets a temp password) |

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| List users | Admin with valid token | `GET /api/admin/usuarios?pagina=1&limite=20&search=juan` | 200 + paginated results with Id, Nombre, Email, Rut, Rol, Departamento, Activo |
| Create user | Admin sends valid user data | `POST /api/admin/usuarios { nombre, email, rut, rol, departamentoId, password }` | 201 + created user, password hashed |
| Create duplicate email | Admin sends existing email | `POST /api/admin/usuarios` | 409 Conflict |
| Toggle active | Admin targets an existing user | `PUT /api/admin/usuarios/{id}/desactivar` | 200, user.Activo=false, user cannot login |
| Reset password | Admin targets any active user | `POST {id}/reset-password { nuevaPassword }` | 200, password hash updated, all refresh tokens invalidated |

### Requirement: UsuariosPage UI (REQ-14)

The system MUST provide a `/admin/usuarios` page with a DataGrid listing users, a search bar, pagination, and a ModalDialog for create/edit. Each row SHALL show nombre, email, rut, rol (Badge), departamento, activo (Toggle).

#### Scenario: List with search
- GIVEN an admin on `/admin/usuarios`
- WHEN the page loads via `GET /api/admin/usuarios`
- THEN a DataGrid displays users with columns: Nombre, Email, RUT, Rol, Departamento, Activo, Acciones
- WHEN the admin types in the search bar
- THEN the list filters by nombre/email/rut

#### Scenario: Create user modal
- GIVEN the admin clicks "Nuevo Usuario"
- WHEN a ModalDialog opens with FormField fields: nombre, email, rut, rol (Select), departamento (Select), password
- THEN on submit, `POST /api/admin/usuarios` is called, DataGrid refreshes

#### Scenario: Edit user modal
- GIVEN the admin clicks the edit icon on a row
- WHEN the ModalDialog opens pre-filled with current data (password field empty)
- THEN on submit, `PUT /api/admin/usuarios/{id}` is called, DataGrid refreshes

#### Scenario: Toggle active
- GIVEN a user row with a Toggle switch
- WHEN the admin toggles it off
- THEN a confirmation dialog appears, on confirm `PUT /api/admin/usuarios/{id}/desactivar` is called
- AND the toggle updates its state

### Requirement: Authorization (REQ-15)

Admin endpoints MUST be restricted to `Administrador` and `Operador` roles using `[Authorize(Roles = "Administrador,Operador")]`.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Admin access | User with rol=Administrador | Accesses any `/api/admin/*` endpoint | 200 OK |
| Operador access | User with rol=Operador | Accesses any `/api/admin/*` endpoint | 200 OK |
| Unauthorized role | User with rol=Usuario | Accesses `/api/admin/usuarios` | 403 Forbidden |
| Frontend guard | User with rol=Usuario | Navigates to `/admin/usuarios` | Redirect to `/` or 403 page |
