# Delta for roles-management

## ADDED Requirements

### Requirement: Delete Role

`DELETE /api/roles/{id}` MUST remove a role. MUST reject with 409 if the role has assigned users. MUST reject with 409 if the role is a system role (not user-deletable). Returns 204 on success. Requires `[Authorize(Roles = "Administrador")]`. Success MUST write an audit entry.

#### Scenario: Delete unassigned role
- GIVEN role "Supervisor" exists with 0 assigned users
- WHEN DELETE /api/roles/{supervisor-id}
- THEN 204 No Content; GET /api/roles excludes "Supervisor"; audit entry exists with tipo="RolEliminado"

#### Scenario: Delete role with assigned users
- GIVEN role "Supervisor" exists with 5 assigned users
- WHEN DELETE /api/roles/{supervisor-id}
- THEN 409 Conflict + error body indicates assigned user count

#### Scenario: Delete system role
- GIVEN "Administrador" is a system role (EsSistema=true)
- WHEN DELETE /api/roles/{admin-id}
- THEN 409 Conflict + error explaining system roles cannot be deleted

#### Scenario: Delete non-existent role
- GIVEN no role with id=999
- WHEN DELETE /api/roles/999
- THEN 404 Not Found

### Requirement: Audit Trail for Role Mutations

Every role mutation (create, update, delete) MUST write a `RegistroAuditoria` entry capturing actor ID (via `ICurrentUser`), action type, target role ID, timestamp, and description. Requires `[Authorize(Roles = "Administrador")]`.

#### Scenario: All three mutations produce audit entries
- GIVEN admin "admin@example.com" creates, updates, then deletes a role
- WHEN all three operations complete
- THEN 3 audit entries exist with tipos "RolCreado", "RolActualizado", "RolEliminado" all referencing the same actor

### Requirement: Admin Frontend Roles Page

A page at `/admin/roles` MUST list all roles in a DataGrid with inline create (modal), edit (modal), and delete (confirmation dialog) actions. MUST show server validation errors below form fields. MUST disable delete for system roles with a tooltip.

#### Scenario: Page renders role list
- GIVEN admin navigates to /admin/roles
- WHEN the page loads
- THEN a DataGrid shows nombre, descripcion, and action buttons for each role

#### Scenario: Create role via modal
- GIVEN admin clicks "Nuevo Rol"
- WHEN modal submits valid `{ nombre, descripcion }`
- THEN new role appears in grid; success toast shown

#### Scenario: Inline validation on duplicate name
- GIVEN admin submits a role with an existing nombre
- WHEN server returns 409
- THEN error message appears inline below the nombre field

#### Scenario: Delete unassigned role with confirmation
- GIVEN admin clicks delete on an unassigned role
- WHEN confirmation dialog is accepted
- THEN role removed from grid; success toast

#### Scenario: Delete button disabled for system roles
- GIVEN a system role row (EsSistema=true)
- THEN the delete action button is disabled with tooltip "No se puede eliminar un rol del sistema"

### Requirement: API Client and Lazy Route

The frontend MUST include an `adminRolesApi.ts` API client with list, create, update, and delete functions. The `/admin/roles` route MUST be lazy-loaded and registered in the admin router. A nav link MUST appear in `AdminLayout.tsx`.

#### Scenario: Admin nav includes roles link
- GIVEN admin is on any admin page
- WHEN the sidebar navigation renders
- THEN a "Roles" link pointing to /admin/roles is present

## MODIFIED Requirements

### Requirement: Create Role

`POST /api/roles` MUST accept `{ nombre, descripcion }`. `nombre` MUST be unique (case-insensitive). Returns 201. MUST write an audit entry on success. Requires `[Authorize(Roles = "Administrador")]`.
(Previously: no audit trail)

#### Scenario: Create role
- GIVEN admin sends `{ nombre: "Supervisor", descripcion: "Supervisor de operaciones" }`
- WHEN POST /api/roles
- THEN 201 + created role with id; role is queryable from GET /api/roles; audit entry written with tipo="RolCreado"

#### Scenario: Duplicate role name
- GIVEN role "Supervisor" already exists
- WHEN POST /api/roles with `{ nombre: "Supervisor" }`
- THEN 409 Conflict

### Requirement: Update Role

`PUT /api/roles/{id}` MUST accept `{ nombre, descripcion }`. `nombre` uniqueness MUST be enforced excluding the role being updated. Returns 200. MUST write an audit entry on success. Requires `[Authorize(Roles = "Administrador")]`.
(Previously: no audit trail)

#### Scenario: Update role name
- GIVEN existing role with id=5 `{ nombre: "OldName" }`
- WHEN PUT /api/roles/5 with `{ nombre: "NewName" }`
- THEN 200 + updated role; GET /api/roles shows "NewName"; audit entry written with tipo="RolActualizado"

#### Scenario: Update to duplicate name
- GIVEN role "Admin" exists (id=1) and role "Supervisor" exists (id=2)
- WHEN PUT /api/roles/2 with `{ nombre: "Admin" }`
- THEN 409 Conflict

#### Scenario: Update non-existent role
- GIVEN no role with id=999
- WHEN PUT /api/roles/999
- THEN 404 Not Found
