# Delta for permission-management

## MODIFIED Requirements

### Requirement: HasPermission Attribute

`[HasPermission("admin.usuarios.ver")]` MUST enforce authorization via `IAuthorizationHandler`. It MUST coexist with `[Authorize(Roles)]` — either or both can decorate a controller/action without conflict. All Seguridad/Administración controllers SHALL use `[HasPermission("admin.*")]` alongside `[Authorize(Roles = "Administrador")]` fallback.

(Previously: only AdminUsuariosController used HasPermission; now all 7 admin controllers use it)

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

#### Scenario: Admin without specific permission is rejected

- GIVEN a user with rol=Administrador whose role lacks `admin.departamentos`
- WHEN accessing `[HasPermission("admin.departamentos")]` endpoint
- THEN 403 Forbidden despite Administrador role

#### Scenario: All admin controllers define permission per action

- GIVEN any Seguridad/Administración controller (Departamentos, Auditoría, Configuración, Integraciones, Respaldos, Roles, Permisos)
- WHEN inspecting each action's attributes
- THEN every action has both `[Authorize(Roles = "Administrador")]` AND the corresponding `[HasPermission("admin.*")]`
