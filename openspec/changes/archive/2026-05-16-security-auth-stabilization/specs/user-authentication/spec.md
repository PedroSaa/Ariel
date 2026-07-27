# Delta for User Authentication

## MODIFIED Requirements

### Requirement: Login Endpoint (REQ-04)

`POST /api/auth/login` MUST accept `{ email, password }` and return `{ accessToken, refreshToken, expiresIn, user }`. `user` SHALL include `{ id, nombre, email, rut, permisos: string[], departamento: { id, nombre }, activo, intentosRestantes }`. Invalid/inactive/locked credentials MUST return `401` without revealing account state. If user has MFA enabled, MUST return `{ requiresMfa: true, mfaToken }` instead of tokens.
(Previously: flat departamentoId, no expiresIn, intentosRestantes, permisos, no MFA check)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Valid credentials, no MFA | Active user, MfaEnabled=false, valid email+password | POST /api/auth/login | 200 + `{ accessToken, refreshToken, expiresIn: 28800, user: { id, nombre, email, rut, permisos: [...], departamento: { id, nombre }, activo, intentosRestantes: 5 } }` |
| Invalid credentials | Wrong email or password | POST /api/auth/login | 401, no account-existence leak |
| Inactive user | Deactivated account | Login with valid creds | 401, no account-existence leak |
| Locked user | LockedUntil > UTC now | Login attempt | 401 + no leak |
| MFA-enabled user | MfaEnabled=true, valid creds | POST /api/auth/login | 200 + `{ requiresMfa: true, mfaToken }`, no tokens issued |

### Requirement: Usuario Entity Extensions (REQ-08)

The system MUST extend Usuario with: `Rut` (string), `RefreshTokenHash` (string?), `RefreshTokenExpiry` (DateTime?), `FailedLoginAttempts` (int, default 0), `LockedUntil` (DateTime?), `LastLogin` (DateTime?), `MfaEnabled` (bool, default false), `MfaSecretKey` (string?).
(Previously: no MfaEnabled/MfaSecretKey; LockedUntil was 15 min, now 30 min)

- **GIVEN** `Usuario.Crear` factory **WHEN** invoked with new `rut` parameter **THEN** `Rut` is set, `FailedLoginAttempts = 0`, `MfaEnabled = false`, all nullable fields null
- **GIVEN** an existing Usuario **WHEN** `SetRefreshToken(token, expiry)` is called **THEN** `RefreshTokenHash` and `RefreshTokenExpiry` are updated
- **GIVEN** `FailedLoginAttempts >= 5` **WHEN** login attempt fails **THEN** `LockedUntil` is set to UTC now + 30 min

## ADDED Requirements

### Requirement: Password Policy Enforcement (REQ-11)

Passwords MUST meet: min 8 chars, at least 1 uppercase, 1 lowercase, 1 digit, 1 special char. Validation MUST occur at registration, password reset, and admin user creation/update.

#### Scenario: Valid password
- GIVEN password `Secure@123`
- WHEN validated
- THEN passes all rules

#### Scenario: Weak password rejected
- GIVEN password `short`
- WHEN validated
- THEN 400 with `{ error: "PasswordPolicyViolation", details: [...] }`

### Requirement: Auth Domain Event Emission (REQ-12)

The system MUST raise domain events for auth operations: `UsuarioAutenticado`, `UsuarioBloqueado`, `MFAActivado`, `SesionCerrada`, `RefreshTokenRotado`. Events SHALL include UsuarioId, timestamp, and context (IP, device).

#### Scenario: Login emits UsuarioAutenticado
- GIVEN valid credentials
- WHEN login succeeds
- THEN `UsuarioAutenticado` event is dispatched

#### Scenario: Lockout emits UsuarioBloqueado
- GIVEN 5th consecutive failed attempt
- WHEN lockout is applied
- THEN `UsuarioBloqueado` event is dispatched

#### Scenario: Logout emits SesionCerrada
- GIVEN authenticated user
- WHEN POST /api/auth/logout
- THEN `SesionCerrada` event is dispatched
