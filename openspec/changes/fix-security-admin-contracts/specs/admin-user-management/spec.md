# Delta for admin-user-management

## ADDED Requirements

### Requirement: ClaveUnicaId field on Usuario

The Usuario entity MUST include `ClaveUnicaId` (string?, nullable) to store the ClaveÚnica subject identifier. EF Core migration MUST be additive (nullable, no seed data).

#### Scenario: New user has null ClaveUnicaId
- GIVEN a Usuario created via admin or registration
- WHEN the entity is persisted
- THEN `ClaveUnicaId` is null

#### Scenario: ClaveUnicaId set after OIDC login
- GIVEN a user authenticates via ClaveÚnica
- WHEN the callback resolves the user
- THEN `ClaveUnicaId` is set to the `sub` claim from the id_token

## MODIFIED Requirements

### Requirement: Admin Endpoints (REQ-13)

The system MUST expose admin user maintenance through routes under `/api/admin/usuarios`. Rut SHALL be included in create payload; email SHALL remain non-updatable. Password policy from REQ-11 MUST be enforced on create and reset-password.
(Previously: reset-password returned empty 200.)

#### Scenario: Reset password returns newPassword
- GIVEN admin sends `{ nuevaPassword }` that passes policy
- WHEN `POST /api/admin/usuarios/{id}/reset-password`
- THEN 200 + `{ "newPassword": "..." }`, password hash updated, all refresh tokens invalidated
