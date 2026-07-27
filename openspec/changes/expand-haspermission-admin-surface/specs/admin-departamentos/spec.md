# Delta for admin-departamentos

## MODIFIED Requirements

### Requirement: Department Endpoints

The system MUST provide admin department endpoints under `/api/admin/departamentos`:

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/departamentos` | List departments (filterable by activo) |
| POST | `/api/admin/departamentos` | Create department |
| PUT | `/api/admin/departamentos/{id}` | Update department |
| PUT | `/api/admin/departamentos/{id}/activar` | Activate department |
| PUT | `/api/admin/departamentos/{id}/desactivar` | Deactivate department |
| DELETE | `/api/admin/departamentos/{id}` | Delete department (rejected if has assigned users) |

All endpoints MUST use `[HasPermission("admin.departamentos")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

(Previously: auth used only `[Authorize(Roles = "Administrador")]`)

#### Scenario: List departments filtered

- GIVEN an Administrador with valid token
- WHEN `GET /api/admin/departamentos?activo=true`
- THEN 200 + list of active departments with Id, Nombre, Codigo, Activo

#### Scenario: Create department

- GIVEN admin sends `{ nombre, codigo }`
- WHEN `POST /api/admin/departamentos`
- THEN 201 + created department

#### Scenario: Create duplicate codigo

- GIVEN a department with same codigo already exists
- WHEN `POST /api/admin/departamentos`
- THEN 409 Conflict

#### Scenario: Update department

- GIVEN admin sends `{ nombre, codigo }`
- WHEN `PUT /api/admin/departamentos/{id}`
- THEN 200 + updated department

#### Scenario: Deactivate department

- GIVEN an active department
- WHEN `PUT /api/admin/departamentos/{id}/desactivar`
- THEN 200, departamento.Activo=false

#### Scenario: Unauthorized access

- GIVEN user with rol=Operador
- WHEN accesses any `/api/admin/departamentos` endpoint
- THEN 403 Forbidden

#### Scenario: Admin without admin.departamentos permission

- GIVEN user with rol=Administrador whose role lacks `admin.departamentos`
- WHEN accessing any `/api/admin/departamentos` endpoint
- THEN 403 Forbidden (HasPermission check rejects despite role)

#### Scenario: Delete department without users

- GIVEN a department with 0 assigned users
- WHEN `DELETE /api/admin/departamentos/{id}`
- THEN 204 No Content

#### Scenario: Delete department with assigned users

- GIVEN a department with 1+ assigned users
- WHEN `DELETE /api/admin/departamentos/{id}`
- THEN 409 Conflict with message "No se puede eliminar un departamento con usuarios asignados"

#### Scenario: Delete non-existent department

- GIVEN a department ID that does not exist
- WHEN `DELETE /api/admin/departamentos/{id}`
- THEN 404 Not Found

### Requirement: Controller Integration Tests (REQ-DEP-06)

`AdminDepartamentosControllerTests` MUST exist following `AdminUsuariosControllerTests` pattern.

| Scenario | Setup | Assertion |
|----------|-------|-----------|
| Activar returns 200 | Mediator completes | `OkResult` |
| Activar returns 404 | Mediator throws KeyNotFoundException | `NotFoundObjectResult` with `mensaje` |
| Desactivar returns 200 | Mediator completes | `OkResult` |
| Desactivar returns 404 | Mediator throws KeyNotFoundException | `NotFoundObjectResult` with `mensaje` |
| Controller has `[Authorize]` + `[HasPermission]` | Inspect type attributes | Has `Roles = "Administrador"` AND `admin.departamentos` |
| Admin without permission returns 403 | Non-Administrador user | `ForbidResult` |

(Previously: only `[Authorize]` was asserted)
