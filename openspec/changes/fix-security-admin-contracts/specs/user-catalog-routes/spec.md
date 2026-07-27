# User Catalog Routes Specification

## Purpose

Public read-only catalog endpoints that delegate to existing admin queries. Enables non-admin roles to list users and roles without exposing admin internals.

## Requirements

### Requirement: Public User Catalog

`GET /api/usuarios` and `GET /api/usuarios/{id}` MUST delegate to the existing admin user queries but accept any authenticated user (not only Administrador). Response SHALL exclude sensitive fields (password hash, refresh tokens).

#### Scenario: List paginated
- GIVEN any authenticated user
- WHEN `GET /api/usuarios?page=1&pageSize=20`
- THEN 200 + `{ items, total, page, totalPaginas }` with paginated users, no sensitive fields

#### Scenario: Get by id
- GIVEN an authenticated user and an existing usuario id
- WHEN `GET /api/usuarios/{id}`
- THEN 200 + user detail without password/refresh token fields

#### Scenario: Unauthenticated blocked
- GIVEN no Bearer token
- WHEN `GET /api/usuarios`
- THEN 401 Unauthorized

### Requirement: Public Role Catalog

`GET /api/roles` MUST delegate to the existing role query but accept any authenticated user (not only Administrador).

#### Scenario: List all roles
- GIVEN any authenticated user
- WHEN `GET /api/roles`
- THEN 200 + `{ id, nombre, descripcion }[]` with all roles

#### Scenario: Empty list
- GIVEN no roles exist
- WHEN `GET /api/roles`
- THEN 200 + `[]`
