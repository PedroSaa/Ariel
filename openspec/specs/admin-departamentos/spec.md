# Admin Departamentos Specification

## Purpose

Administrative CRUD for departments. Restricted to Administrador role only.

## Requirements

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

All endpoints MUST use `[Authorize(Roles = "Administrador")]`.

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

### Requirement: HTTP Verb Fix for activar/desactivar (REQ-DEP-01 / REQ-DEP-02)

`activarDepartamento` and `desactivarDepartamento` MUST use `http.put`, not `http.post`.

#### Scenario: PUT verb used
- GIVEN the `http` module is imported
- WHEN `activarDepartamento("id-1")` is called
- THEN `http.put` is invoked with `/admin/departamentos/id-1/activar`
- AND `http.post` is NOT called
- WHEN `desactivarDepartamento("id-1")` is called
- THEN `http.put` is invoked with `/admin/departamentos/id-1/desactivar`
- AND `http.post` is NOT called

### Requirement: ActualizarDepartamentoData Required Fields (REQ-DEP-03)

`ActualizarDepartamentoData` MUST have `nombre: string` and `codigo: string` as required (not `string?`). Backend FluentValidation rejects null/empty for both.

#### Scenario: Compile-time safety
- GIVEN the type requires both fields
- WHEN a call omits `nombre` or `codigo`
- THEN TypeScript compilation fails

### Requirement: Frontend Type Includes creadoEn (REQ-DEP-04)

Frontend `DepartamentoAdminDto` type MUST include `creadoEn: string` to match the backend DTO.

#### Scenario: Field present on response
- GIVEN a backend response with `creadoEn` timestamp
- WHEN parsed by the frontend
- THEN `creadoEn` is a non-optional `string` field

### Requirement: Application Handler + Validator Tests (REQ-DEP-05)

All 6 handlers and 2 validators MUST have Application-layer tests (8 files):

| Handler / Validator | Test File | Key Scenarios |
|---------------------|-----------|---------------|
| ListDepartamentosQueryHandler | `ListDepartamentosQueryHandlerTests` | Returns filtered list; returns all when activo=null |
| GetDepartamentoQueryHandler | `GetDepartamentoQueryHandlerTests` | Returns dto; throws KeyNotFoundException |
| CrearDepartamentoCommandHandler | `CrearDepartamentoCommandHandlerTests` | Creates and returns dto; throws on duplicate codigo |
| CrearDepartamentoCommandValidator | `CrearDepartamentoCommandValidatorTests` | Rejects empty nombre/codigo; accepts valid |
| ActualizarDepartamentoCommandHandler | `ActualizarDepartamentoCommandHandlerTests` | Updates; throws 404 on missing; throws 409 on codigo conflict |
| ActualizarDepartamentoCommandValidator | `ActualizarDepartamentoCommandValidatorTests` | Rejects empty; accepts valid |
| ActivarDepartamentoCommandHandler | `ActivarDepartamentoCommandHandlerTests` | Activates and persists; throws 404 on missing |
| DesactivarDepartamentoCommandHandler | `DesactivarDepartamentoCommandHandlerTests` | Deactivates and persists; throws 404 on missing |

#### Scenario: Handler creates department
- GIVEN mock repo returns false for `ExistsByCodigoAsync`
- WHEN handler processes valid `CrearDepartamentoCommand`
- THEN `DepartamentoAdminDto` returned with Id, Nombre, Codigo, Activo=true
- AND `repo.CreateAsync` is called once

#### Scenario: Handler throws on missing entity
- GIVEN mock repo returns null from `GetByIdAsync`
- WHEN `GetDepartamentoQueryHandler` or any mutation handler is called
- THEN `KeyNotFoundException` is thrown

### Requirement: Controller Integration Tests (REQ-DEP-06)

`AdminDepartamentosControllerTests` MUST exist following `AdminUsuariosControllerTests` pattern.

| Scenario | Setup | Assertion |
|----------|-------|-----------|
| Activar returns 200 | Mediator completes | `OkResult` |
| Activar returns 404 | Mediator throws KeyNotFoundException | `NotFoundObjectResult` with `mensaje` |
| Desactivar returns 200 | Mediator completes | `OkResult` |
| Desactivar returns 404 | Mediator throws KeyNotFoundException | `NotFoundObjectResult` with `mensaje` |
| Controller has `[Authorize]` | Inspect type attributes | Roles = "Administrador" |

### Requirement: Frontend Page Tests (REQ-DEP-07)

`AdminDepartamentosPage.test.tsx` MUST exist following `AdminUsuariosPage.test.tsx` pattern.

#### Scenarios:
- Page renders department list from mock API data with names in the table
- `activarDepartamento` calls `http.put` (spy-based, not mock)
- `desactivarDepartamento` calls `http.put` (spy-based, not mock)

### Requirement: Form Uses React Hook Form + Zod (REQ-DEP-08)

The create/edit modal form MUST use React Hook Form with a Zod schema. Raw `useState` for form state is replaced.

#### Scenario: Empty fields show validation errors
- GIVEN the modal is open in "crear" mode
- WHEN the user clicks "Guardar" with empty fields
- THEN validation errors appear for `nombre` and `codigo`
- AND `crearDepartamento` is NOT called

#### Scenario: Valid data submits
- GIVEN the modal has valid `{ nombre: "RRHH", codigo: "RH" }`
- WHEN the user clicks "Guardar"
- THEN `crearDepartamento` is called with the data

#### Scenario: Edit modal pre-fills data
- GIVEN the user clicks "Editar" on a department row
- WHEN the modal opens
- THEN `nombre` and `codigo` inputs show the row's values

### Requirement: Page Supports ?activo= Filter (REQ-DEP-09)

The page MUST include a UI filter control (e.g. dropdown or segmented button) that sets the `?activo=` query parameter. Default: no filter (show all).

#### Scenario: Filter changes displayed data
- GIVEN the page has loaded departments
- WHEN the user selects "Activos" in the filter
- THEN `getDepartamentos(true)` is called
- AND the list refreshes showing only active departments

#### Scenario: Default shows all
- GIVEN the page loads for the first time
- WHEN the query is made
- THEN `getDepartamentos()` is called without `activo` argument

### Requirement: DELETE Endpoint with Business Rule (REQ-DEP-10)

A `DELETE /api/admin/departamentos/{id}` endpoint MUST exist. It MUST reject deletion if the department has assigned users (`TotalUsuarios > 0`).

#### Scenario: Delete without users
- GIVEN a department with `TotalUsuarios === 0`
- WHEN the admin calls delete
- THEN the department is removed and returns `204 No Content`

#### Scenario: Delete rejected when has users
- GIVEN a department with `TotalUsuarios > 0`
- WHEN the admin calls delete
- THEN deletion is rejected with `409 Conflict`
- AND the response contains `{ mensaje: "No se puede eliminar un departamento con usuarios asignados" }`

#### Scenario: Delete non-existent
- GIVEN a department ID that does not exist
- WHEN the admin calls delete
- THEN `404 Not Found` is returned
