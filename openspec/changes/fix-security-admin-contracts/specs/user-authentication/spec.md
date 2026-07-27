# Delta for user-authentication

## MODIFIED Requirements

### Requirement: Login Endpoint (REQ-04)

`POST /api/auth/login` MUST accept `{ email, password, mfaCode? }` and return `{ accessToken, refreshToken, expiresIn, user }`. `user` SHALL include `{ id, nombre, email, rut, permisos: { reportes: "ver"|"none", ... }, departamento: { id, nombre }, activo, intentosRestantes }`. Invalid/inactive/locked credentials MUST return `401` without revealing account state. If user has MFA enabled and no `mfaCode` provided, MUST return `{ requiresMfa: true, mfaToken }` instead of tokens.
(Previously: login accepted `{ email, password }` only. MFA was a separate endpoint. `permisos.reportes` was `bool`.)

#### Scenario: Valid credentials, no MFA
- GIVEN active user, MfaEnabled=false, valid email+password
- WHEN POST /api/auth/login
- THEN 200 + `{ accessToken, refreshToken, expiresIn: 28800, user: { id, nombre, email, rut, permisos: { reportes: "ver" }, departamento: { id, nombre }, activo, intentosRestantes: 5 } }`

#### Scenario: MFA with mfaCode in body
- GIVEN active user, MfaEnabled=true, valid email+password+mfaCode
- WHEN POST /api/auth/login `{ email, password, mfaCode: "123456" }`
- THEN 200 + full token set issued

#### Scenario: MFA enabled but no mfaCode
- GIVEN active user, MfaEnabled=true, valid credentials
- WHEN POST /api/auth/login with no mfaCode
- THEN 200 + `{ requiresMfa: true, mfaToken }`

#### Scenario: Invalid credentials
- GIVEN wrong email or password
- WHEN POST /api/auth/login
- THEN 401, no account-existence leak

#### Scenario: Legacy separate MFA endpoint still works
- GIVEN an existing frontend client
- WHEN POST /api/auth/login/mfa with `{ mfaToken, mfaCode }`
- THEN 200 + full token set (backward-compatible alias)

## MODIFIED Requirements

### Requirement: Usuario Entity Extensions (REQ-08)

The system MUST extend Usuario with: `Rut` (string), `RefreshTokenHash` (string?), `RefreshTokenExpiry` (DateTime?), `FailedLoginAttempts` (int, default 0), `LockedUntil` (DateTime?), `LastLogin` (DateTime?), `MfaEnabled` (bool, default false), `MfaSecretKey` (string?). (Unchanged — no delta needed for this requirement itself.)

## ADDED Requirements

### Requirement: PermisosDto.reportes as string enum

`PermisosDto.Reportes` MUST be `string` with values `"ver"` or `"none"`. Backend MUST accept both `bool` and `string` in deserialization for backward compatibility.

#### Scenario: Login returns string
- GIVEN a user with reportes permission
- WHEN login response is serialized
- THEN `user.permisos.reportes` is `"ver"` (string, not bool)

#### Scenario: Legacy bool deserialization
- GIVEN a stored DTO with `reportes: true`
- WHEN deserialized by the backend
- THEN it maps to `"ver"`
