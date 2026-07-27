# Delta for roles-management

## ADDED Requirements

### Requirement: Get Role by Id

`GET /api/admin/roles/{id}` MUST return a single role with full detail. Requires `[Authorize(Roles = "Administrador")]`.

#### Scenario: Get existing role
- GIVEN a role with id=5 exists in the database
- WHEN GET /api/admin/roles/5
- THEN 200 + `{ id: 5, nombre, descripcion }` with role detail

#### Scenario: Get non-existent role
- GIVEN no role with id=999
- WHEN GET /api/admin/roles/999
- THEN 404 Not Found
