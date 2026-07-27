# Delta for Admin User Management

## MODIFIED Requirements

### Requirement: Admin Endpoints (REQ-13)

The system MUST expose admin user maintenance through backend-aligned routes, verbs, query parameters, and payload names under `/api/admin/usuarios`. List, detail, create, update, activation, deactivation, and password reset flows SHALL use one canonical admin-user DTO. The capability MUST NOT introduce granular-permission fields or workflows.
(Previously: DTO and route parity with the active API contract was not explicit.)

#### Scenario: Admin listing uses canonical contract
- GIVEN an `Administrador` with a valid token
- WHEN `GET /api/admin/usuarios` is requested with supported filters
- THEN the response uses the canonical admin-user list contract defined by the API

#### Scenario: Unsupported contract drift is rejected
- GIVEN a client sending deprecated or mismatched admin payload fields
- WHEN an admin maintenance request is processed
- THEN the request is rejected according to the API contract instead of silently accepting drift

### Requirement: Authorization (REQ-15)

Admin user-management endpoints MUST remain restricted to the `Administrador` role only. This capability SHALL keep basic role-based access and MUST NOT expand into granular permissions or broader security redesign.
(Previously: the no-granular-permissions boundary was not explicit.)

#### Scenario: Administrador retains access
- GIVEN an authenticated user with role `Administrador`
- WHEN the user accesses `/api/admin/usuarios`
- THEN the request is authorized

#### Scenario: Non-admin access stays blocked
- GIVEN an authenticated user without role `Administrador`
- WHEN the user accesses `/api/admin/usuarios`
- THEN the response is `403 Forbidden`
