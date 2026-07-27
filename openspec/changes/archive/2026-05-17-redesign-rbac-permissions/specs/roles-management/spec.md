# Delta for Roles Management

## ADDED Requirements

### Requirement: Get Role Permissions

`GET /api/admin/roles/{id}/permisos` MUST return the list of permissions assigned to a role. Requires `[Authorize(Roles = "Administrador")]`.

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

### Requirement: Assign Role Permissions via UI

The admin role editor MUST display a checkbox panel for permission assignment when editing a role. Permissions MUST be grouped by `grupo` (module) in collapsible sections. Saving MUST send `PUT /api/admin/roles/{id}/permisos` with the checked permission IDs.

#### Scenario: Checkbox panel renders all permissions grouped by module
- GIVEN 28 permissions exist with `grupo` values: `bandeja`, `documentos`, `admin`, `reportes`, `rrhh`, `marcajes`
- WHEN admin opens the "Editar rol" panel for role "Supervisor"
- THEN each grupo renders as a collapsible section with its permissions as checkboxes; currently assigned permissions are pre-checked

#### Scenario: Assign some permissions saves correctly
- GIVEN admin edits role "Supervisor" and checks `admin.usuarios.ver` and `admin.roles.ver`
- WHEN admin clicks "Guardar"
- THEN a `PUT /api/admin/roles/5/permisos` request fires with those permission IDs; success toast appears; panel refreshes with checks

#### Scenario: Unchecking all permissions clears them
- GIVEN role "Supervisor" has 2 permissions assigned, admin unchecks all
- WHEN admin clicks "Guardar"
- THEN `PUT /api/admin/roles/5/permisos` is sent with `{ permisoIds: [] }`; success toast confirms permissions cleared; panel shows no checks

### Requirement: Role Detail Includes Permissions

`GET /api/admin/roles/{id}` (from previous change) MUST now include the role's assigned permissions in its response. (Previously: returned role data without permissions)

#### Scenario: Detail response includes permissions
- GIVEN role "Supervisor" exists with id=5 and has 2 permissions assigned
- WHEN GET /api/admin/roles/5
- THEN 200 + `{ id, nombre, descripcion, esSistema, permisos: [{ id, nombre, grupo }] }` includes both permissions

#### Scenario: Detail response with no permissions
- GIVEN role "Supervisor" exists with id=5 and has no permissions assigned
- WHEN GET /api/admin/roles/5
- THEN 200 + response includes `permisos: []`
