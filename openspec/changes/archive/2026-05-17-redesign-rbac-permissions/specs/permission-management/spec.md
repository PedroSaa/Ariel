# Permission Management Specification

## Purpose

Granular permission catalog and role-permission assignment. Introduces `Permiso` entity, `RolPermiso` join table, and `[HasPermission]` attribute that coexists with existing `[Authorize(Roles)]` without breaking existing auth.

## Requirements

### Requirement: List Permissions

`GET /api/admin/permisos` MUST return all permissions. Requires `[Authorize(Roles = "Administrador")]`.

#### Scenario: List all permissions
- GIVEN 28 permissions exist in the database (seeded)
- WHEN GET /api/admin/permisos
- THEN 200 + `{ id, nombre, descripcion, grupo }[]` with all 28 permissions

#### Scenario: Empty permissions table
- GIVEN no permissions have been seeded
- WHEN GET /api/admin/permisos
- THEN 200 + `[]` (empty array)

### Requirement: Assign Permissions to Role

`PUT /api/admin/roles/{id}/permisos` MUST accept `{ permisoIds: string[] }` (full replacement — replaces ALL current permissions of the role atomically). Requires `[Authorize(Roles = "Administrador")]`.

#### Scenario: Assign specific permissions
- GIVEN role "Supervisor" exists with id=5, and permissions with IDs `["p1","p2"]` exist
- WHEN PUT /api/admin/roles/5/permisos with `{ permisoIds: ["p1","p2"] }`
- THEN 200 OK; GET /api/admin/roles/5/permisos returns both permissions

#### Scenario: Clear all permissions
- GIVEN role "Supervisor" has 3 permissions assigned
- WHEN PUT /api/admin/roles/5/permisos with `{ permisoIds: [] }`
- THEN 200 OK; GET /api/admin/roles/5/permisos returns empty array

#### Scenario: Unknown permission ID
- GIVEN no permission exists with the given ID
- WHEN PUT /api/admin/roles/5/permisos with `{ permisoIds: ["nonexistent-guid"] }`
- THEN 400 Bad Request with details of unknown ID(s)

#### Scenario: Role not found
- GIVEN no role with id=999
- WHEN PUT /api/admin/roles/999/permisos
- THEN 404 Not Found

### Requirement: Permission Seed

The system MUST seed ~28 base permissions grouped by module on first migration. System roles MUST receive default permissions matching the current `PermisosDto` matrix.

#### Scenario: Seed creates base permissions
- GIVEN a fresh database
- WHEN migrations run
- THEN the permiso table contains 28 rows including `bandeja.ver`, `bandeja.derivar`, `bandeja.archivar`, `documentos.crear`, `documentos.firmar`, `admin.usuarios.ver`, `admin.usuarios.editar`, `admin.roles.ver`, `reportes.generar`, `rrhh.gestionar`, `marcajes.revisar-equipo`

#### Scenario: Seed is idempotent
- GIVEN permissions have already been seeded
- WHEN migrations run again
- THEN no duplicate permissions inserted; existing rows preserved

### Requirement: HasPermission Attribute

`[HasPermission("admin.usuarios.ver")]` MUST enforce authorization via `IAuthorizationHandler`. It MUST coexist with `[Authorize(Roles)]` — either or both can decorate a controller/action without conflict.

#### Scenario: Allows authorized user
- GIVEN a user whose role has `admin.usuarios.ver`
- WHEN accessing an endpoint decorated with `[HasPermission("admin.usuarios.ver")]`
- THEN 200 OK

#### Scenario: Rejects unauthorized user
- GIVEN a user without `admin.usuarios.ver`
- WHEN accessing the same endpoint
- THEN 403 Forbidden

#### Scenario: Both auth checks must pass
- GIVEN a controller with `[Authorize(Roles = "Administrador")]` and `[HasPermission("admin.usuarios.ver")]`
- WHEN a non-Administrador with the permission tries to access
- THEN 403 Forbidden (role check fails first)
- AND when an Administrador without `admin.usuarios.ver` tries to access
- THEN 403 Forbidden (permission check fails)
