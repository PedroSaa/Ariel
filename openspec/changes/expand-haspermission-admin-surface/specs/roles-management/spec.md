# Delta for roles-management

## ADDED Requirements

### Requirement: Delete Role

`DELETE /api/roles/{id}` MUST delete a role. System roles (`esSistema=true`) MUST NOT be deletable. Requires `[HasPermission("admin.roles.eliminar")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

#### Scenario: Delete non-system role

- GIVEN a non-system role with id=5 exists
- WHEN `DELETE /api/roles/5`
- THEN 204 No Content; role removed

#### Scenario: Cannot delete system role

- GIVEN system role "Administrador" exists with esSistema=true
- WHEN `DELETE /api/roles/1`
- THEN 400 Bad Request with message "No se puede eliminar un rol del sistema"

#### Scenario: Delete non-existent role

- GIVEN no role with id=999
- WHEN `DELETE /api/roles/999`
- THEN 404 Not Found

## MODIFIED Requirements

### Requirement: List Roles

`GET /api/roles` MUST return all roles. Requires `[HasPermission("admin.roles.ver")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

(Previously: auth used only `[Authorize(Roles = "Administrador")]`)

#### Scenario: List all roles

- GIVEN 3 roles exist in the database
- WHEN GET /api/roles
- THEN 200 + `{ id, nombre, descripcion }[]` with all 3 roles

#### Scenario: Empty roles table

- GIVEN no roles exist
- WHEN GET /api/roles
- THEN 200 + `[]` (empty array)

### Requirement: Create Role

`POST /api/roles` MUST accept `{ nombre, descripcion }`. `nombre` MUST be unique (case-insensitive). Returns 201 with created role. Requires `[HasPermission("admin.roles.crear")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

(Previously: auth used only `[Authorize(Roles = "Administrador")]`)

#### Scenario: Create role

- GIVEN admin sends `{ nombre: "Supervisor", descripcion: "Supervisor de operaciones" }`
- WHEN POST /api/roles
- THEN 201 + created role with id; role is queryable from GET /api/roles

#### Scenario: Duplicate role name

- GIVEN role "Supervisor" already exists
- WHEN POST /api/roles with `{ nombre: "Supervisor" }`
- THEN 409 Conflict

### Requirement: Update Role

`PUT /api/roles/{id}` MUST accept `{ nombre, descripcion }`. `nombre` uniqueness MUST be enforced (excluding the role being updated). Returns 200. Requires `[HasPermission("admin.roles.editar")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

(Previously: auth used only `[Authorize(Roles = "Administrador")]`)

#### Scenario: Update role name

- GIVEN existing role with id=5 `{ nombre: "OldName" }`
- WHEN PUT /api/roles/5 with `{ nombre: "NewName" }`
- THEN 200 + updated role; GET /api/roles shows "NewName"

#### Scenario: Update to duplicate name

- GIVEN role "Admin" exists with id=1 and role "Supervisor" exists with id=2
- WHEN PUT /api/roles/2 with `{ nombre: "Admin" }`
- THEN 409 Conflict

#### Scenario: Update non-existent role

- GIVEN no role with id=999
- WHEN PUT /api/roles/999
- THEN 404 Not Found

### Requirement: Get Role Permissions

`GET /api/admin/roles/{id}/permisos` MUST return the list of permissions assigned to a role. Requires `[HasPermission("admin.roles.permisos")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

(Previously: auth used only `[Authorize(Roles = "Administrador")]`)

#### Scenario: Get permissions for existing role

- GIVEN role "Supervisor" exists with id=5 and has permissions `admin.usuarios.ver` and `admin.roles.ver` assigned
- WHEN GET /api/admin/roles/5/permisos
- THEN 200 + `{ permisos: [{ id, nombre, descripcion, grupo }] }` with both permissions

#### Scenario: Role has no permissions

- GIVEN role "Supervisor" exists with id=5 and has zero permissions
- WHEN GET /api/admin/roles/5/permisos
- THEN 200 + `{ permisos: [] }`

#### Scenario: Role not found

- GIVEN no role with id=999
- WHEN GET /api/admin/roles/999/permisos
- THEN 404 Not Found

### Requirement: Role Detail Includes Permissions

`GET /api/admin/roles/{id}` MUST now include the role's assigned permissions in its response. Requires `[HasPermission("admin.roles.ver")]` AND `[Authorize(Roles = "Administrador")]` (fallback).

(Previously: auth used only `[Authorize(Roles = "Administrador")]`)

#### Scenario: Detail response includes permissions

- GIVEN role "Supervisor" exists with id=5 and has 2 permissions assigned
- WHEN GET /api/admin/roles/5
- THEN 200 + `{ id, nombre, descripcion, esSistema, permisos: [{ id, nombre, grupo }] }` includes both permissions

#### Scenario: Detail response with no permissions

- GIVEN role "Supervisor" exists with id=5 and has no permissions assigned
- WHEN GET /api/admin/roles/5
- THEN 200 + response includes `permisos: []`
