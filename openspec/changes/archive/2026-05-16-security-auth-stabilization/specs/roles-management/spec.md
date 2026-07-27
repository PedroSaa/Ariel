# Roles Management Specification

## Purpose

CRUD endpoints for application roles (replaces the current hardcoded `RolUsuario` enum). Enables Administradores to manage roles dynamically without code changes.

## Requirements

### Requirement: List Roles

`GET /api/roles` MUST return all roles. Requires `[Authorize(Roles = "Administrador")]`.

#### Scenario: List all roles
- GIVEN 3 roles exist in the database
- WHEN GET /api/roles
- THEN 200 + `{ id, nombre, descripcion }[]` with all 3 roles

#### Scenario: Empty roles table
- GIVEN no roles exist
- WHEN GET /api/roles
- THEN 200 + `[]` (empty array)

### Requirement: Create Role

`POST /api/roles` MUST accept `{ nombre, descripcion }`. `nombre` MUST be unique (case-insensitive). Returns 201 with created role. Requires `[Authorize(Roles = "Administrador")]`.

#### Scenario: Create role
- GIVEN admin sends `{ nombre: "Supervisor", descripcion: "Supervisor de operaciones" }`
- WHEN POST /api/roles
- THEN 201 + created role with id; role is queryable from GET /api/roles

#### Scenario: Duplicate role name
- GIVEN role "Supervisor" already exists
- WHEN POST /api/roles with `{ nombre: "Supervisor" }`
- THEN 409 Conflict

### Requirement: Update Role

`PUT /api/roles/{id}` MUST accept `{ nombre, descripcion }`. `nombre` uniqueness MUST be enforced (excluding the role being updated). Returns 200. Requires `[Authorize(Roles = "Administrador")]`.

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
