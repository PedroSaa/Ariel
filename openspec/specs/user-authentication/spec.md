# User Authentication Specification

## Purpose

Secure authentication system with JWT access tokens, refresh token rotation, password hashing via ASP.NET Core Identity PasswordHasher, and account management endpoints. Replaces the current plaintext-password AuthController with Clean Architecture CQRS via MediatR.

## Requirements

### Requirement: Auth Clean Architecture Refactor (REQ-01)

The system MUST refactor AuthController to use MediatR commands/queries. Password comparison MUST use `IPasswordHasher<Usuario>`. JWT generation MUST be extracted to `IJwtProvider`.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| MediatR delegation | POST /api/auth/login request | AuthController receives it | Delegates to `IMediator.Send(new LoginCommand(...))` |
| Password hashing | Login attempt with credentials | `LoginCommandHandler` verifies | Uses `IPasswordHasher.VerifyHashedPassword`, never string equality |
| Token provider | Any auth endpoint needs a JWT | Controller calls `IJwtProvider` | Delegates token creation to the injected provider |

### Requirement: Password Hashing (REQ-02)

The system MUST hash passwords using `PasswordHasher<Usuario>` (PBKDF2). Plaintext storage is FORBIDDEN.

- **GIVEN** a new password during user creation  
  **WHEN** `PasswordHasher.HashPassword(usuario, password)` is called  
  **THEN** the result is stored in `Usuario.PasswordHash`
- **GIVEN** a stored hash and login password  
  **WHEN** `VerifyHashedPassword` returns `Success`  
  **THEN** login proceeds; on `Failed`, login is rejected with 401

### Requirement: JwtProvider Service (REQ-03)

The system MUST provide an `IJwtProvider` with `GenerateAccessToken(Usuario)`, `GenerateRefreshToken()`, `ValidateToken(string)`. Access token expiry SHALL be read from `ISecurityPolicyService.GetJwtExpirationMinutes()`. Refresh tokens SHALL be 256-bit random with 7-day expiry (unchanged).

- **GIVEN** a valid Usuario and `GetJwtExpirationMinutes()` returns 120
  **WHEN** `GenerateAccessToken` is called
  **THEN** returns JWT with `exp` = UTC+120min (previously hardcoded 480min)
- **GIVEN** no input
  **WHEN** `GenerateRefreshToken` is called
  **THEN** returns 32 bytes from `RandomNumberGenerator` (unchanged)
- **GIVEN** a generated 256-bit refresh token
  **WHEN** it is persisted via `SetRefreshToken`
  **THEN** `SHA256.HashData(rawToken)` is stored in `Usuario.RefreshTokenHash` (unchanged)

(Previously: hardcoded 8h (480 min) access token expiry)

### Requirement: Login Endpoint (REQ-04)

`POST /api/auth/login` MUST accept `{ email, password }` and return `{ accessToken, refreshToken, expiresIn, user }` in the response body, AND MUST set `access_token` as HttpOnly cookie on success. `expiresIn` SHALL be derived from `ISecurityPolicyService.GetJwtExpirationMinutes()`. Invalid/inactive/locked credentials MUST return `401` without revealing account state. Lockout check SHALL use `ISecurityPolicyService.GetLockoutMaxAttempts()` for threshold and `GetLockoutDurationMinutes()` for remaining lockout display.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Valid credentials, config-driven expiry | Active user, `GetJwtExpirationMinutes()` = 120 | POST /api/auth/login | 200 + `{ accessToken, ..., expiresIn: 7200 }` + Set-Cookie |
| Lockout threshold from config | User with 2 failed attempts, `GetLockoutMaxAttempts()` = 3 | 3rd failed login | Lockout applied, 401 + no leak |
| Lockout duration from config | Blocked user, `GetLockoutDurationMinutes()` = 15 | Login attempt while locked | 401, locked until now+15min |

(Previously: hardcoded `expiresIn: 28800` (8h), hardcoded 5-attempt lockout, hardcoded 30-min duration)

### Requirement: /me Endpoint (REQ-05)

`GET /api/auth/me` MUST return the authenticated user's profile. Requires valid authentication (cookie preferred; Bearer fallback for migration compatibility).

- **GIVEN** a valid `access_token` cookie **WHEN** GET /api/auth/me **THEN** 200 + `{ id, nombre, email, rut, rol, departamentoId, activo }`
- **GIVEN** no cookie, valid Bearer header **WHEN** GET /api/auth/me **THEN** 200 (migration compatibility)
- **GIVEN** no valid auth (no cookie, no Bearer, or both invalid) **WHEN** GET /api/auth/me **THEN** 401 Unauthorized

### Requirement: Refresh Token Endpoint (REQ-06)

`POST /api/auth/refresh` MUST accept `{ refreshToken }`, validate it by computing `SHA256.HashData(refreshToken)` and comparing against the stored `Usuario.RefreshTokenHash`, then rotate it (invalidate old, issue new), and return `{ accessToken, refreshToken, user }` with the same authenticated-user shape. On success, MUST ALSO replace the `access_token` HttpOnly cookie with the new access token. Expired, replayed, or invalid refresh tokens MUST return `401` and MUST NOT mint replacement tokens or set cookies.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Valid token | Unexpired refresh token stored in `Usuario.RefreshTokenHash` | POST /api/auth/refresh with that token | 200 + new `{ accessToken, refreshToken, user }` + Set-Cookie; old token cleared |
| Replay attack | Token already rotated | POST /api/auth/refresh with it | 401, ALL active tokens for that user invalidated, no Set-Cookie |
| Expired token | Expired or invalid refresh token | POST /api/auth/refresh with it | 401, no replacement tokens issued, no Set-Cookie |

### Requirement: Logout Endpoint (REQ-07)

`POST /api/auth/logout` MUST invalidate the active refresh session and clear the `access_token` cookie (Set-Cookie with past expiry). It SHALL keep the same basic RBAC boundary and MUST NOT introduce granular permissions. Requires valid authentication (cookie or Bearer fallback).

- **GIVEN** an authenticated session with stored refresh token **WHEN** POST /api/auth/logout **THEN** `Usuario.RefreshTokenHash` and `RefreshTokenExpiry` are cleared, `access_token` cookie cleared (past expiry), 200 OK
- **GIVEN** a session that already called logout **WHEN** the old refresh token is sent to `POST /api/auth/refresh` **THEN** 401 Unauthorized

### Requirement: Usuario Entity Extensions (REQ-08)

The system MUST extend Usuario with: `Rut` (string), `RefreshTokenHash` (string?), `RefreshTokenExpiry` (DateTime?), `FailedLoginAttempts` (int, default 0), `LockedUntil` (DateTime?), `LastLogin` (DateTime?), `MfaEnabled` (bool, default false), `MfaSecretKey` (string?). Lockout threshold SHALL be read from `ISecurityPolicyService.GetLockoutMaxAttempts()` instead of the hardcoded value of 5. Lockout duration SHALL be read from `ISecurityPolicyService.GetLockoutDurationMinutes()` instead of hardcoded 30 min.

- **GIVEN** `Usuario.Crear` factory **WHEN** invoked with new `rut` parameter **THEN** `Rut` is set, `FailedLoginAttempts = 0`, `MfaEnabled = false`, all nullable fields null (unchanged)
- **GIVEN** an existing Usuario **WHEN** `SetRefreshToken(hash, expiry)` is called **THEN** `RefreshTokenHash` and `RefreshTokenExpiry` are updated (unchanged)
- **GIVEN** `GetLockoutMaxAttempts()` = 3 and `FailedLoginAttempts >= 3` **WHEN** login attempt fails **THEN** `LockedUntil` is set to UTC now + `GetLockoutDurationMinutes()`, `FailedLoginAttempts` is reset to 0 (previously hardcoded 5 attempts, 30 min)
- **GIVEN** a successful login **WHEN** the session is established **THEN** `LastLogin` is updated and `FailedLoginAttempts` is reset to 0 (unchanged)

(Previously: hardcoded threshold of 5 failed attempts, hardcoded 30 min lockout duration)

### Requirement: IUsuarioRepository (REQ-09)

The system MUST provide `IUsuarioRepository` in `DocFlow.Domain.Interfaces`. It SHALL extend `IRepository<Usuario>` with: `GetByEmailAsync(string)`, `GetByRutAsync(string)`, `GetByIdAsync(Guid)`, `ListAsync()`, `AddAsync(Usuario)`, `UpdateAsync(Usuario)`.

- **GIVEN** user `test@docflow.cl` exists **WHEN** `GetByEmailAsync("test@docflow.cl")` **THEN** returns Usuario or null
- **GIVEN** a new Usuario **WHEN** `AddAsync` + `SaveChangesAsync` **THEN** record is persisted

### Requirement: Seed Data Migration (REQ-10)

The DataSeeder MUST hash all existing passwords via `PasswordHasher` before seeding. The `SetPassword` method signature MAY accept raw password and hash it internally.

- **GIVEN** DataSeeder runs with plaintext `"admin123"` **WHEN** inspecting `Usuario.PasswordHash` after seed **THEN** all 3 users have valid hashed passwords (PBKDF2)
- **GIVEN** a login attempt with `"admin123"` **WHEN** `VerifyHashedPassword` is called **THEN** returns `Success` for all 3 seeded users

### Requirement: Password Policy Enforcement (REQ-11)

Passwords MUST meet configurable rules read from `ISecurityPolicyService`: minimum length from `GetPasswordMinLength()`, uppercase requirement from `GetPasswordRequireUpper()`, and special character requirement from `GetPasswordRequireSpecial()`. Digit requirement (at least 1) remains hardcoded. Validation MUST occur at registration, password reset, and admin user creation/update.

#### Scenario: Config-driven min length
- GIVEN `GetPasswordMinLength()` returns 12 and `GetPasswordRequireUpper()` returns true
- WHEN validating password `abcdef123456`
- THEN 400 with `{ error: "PasswordPolicyViolation", details: [...] }` because it lacks uppercase

#### Scenario: Config-driven relaxed rules
- GIVEN `GetPasswordRequireUpper()` returns false and `GetPasswordRequireSpecial()` returns false
- WHEN validating password `abcdef123456`
- THEN passes all rules (12 chars, 1 digit)

(Previously: fixed rules — min 8 chars, at least 1 uppercase, 1 lowercase, 1 digit, 1 special char)

### Requirement: Auth Domain Event Emission (REQ-12)

The system MUST raise domain events for auth operations. Each event SHALL include `UsuarioId`, `timestamp`, and context fields relevant to the operation:

| Domain Event | Context Fields |
|---|---|
| `UsuarioAutenticado` | `ip` (string), `metodo` (string: `"password"` \| `"claveunica"` \| `"totp"`) |
| `UsuarioBloqueado` | `duracionMinutos` (int), `intentosFallidos` (int) |
| `MFAActivado` | `accion` (string: `"activar"` \| `"desactivar"`) |
| `SesionCerrada` | `ip` (string) |
| `RefreshTokenRotado` | `tokenExpirado` (bool) |

An optional `device` field MAY be included when the calling controller has device context (e.g., user-agent, device fingerprint). Server-side auth flows (password, TOTP) derive context from IP and auth method only — `device` is NOT required for audit coherence.

#### Scenario: Login emits UsuarioAutenticado
- GIVEN valid credentials
- WHEN login succeeds
- THEN `UsuarioAutenticado` event is dispatched with `ip` and `metodo`

#### Scenario: Lockout emits UsuarioBloqueado
- GIVEN 5th consecutive failed attempt
- WHEN lockout is applied
- THEN `UsuarioBloqueado` event is dispatched with `duracionMinutos` and `intentosFallidos`

#### Scenario: Logout emits SesionCerrada
- GIVEN authenticated user
- WHEN POST /api/auth/logout
- THEN `SesionCerrada` event is dispatched with `ip`

### Requirement: HttpOnly Cookie Auth (REQ-13)

The system MUST set `access_token` as an HttpOnly, Secure, SameSite=Strict cookie (Path=/) on all successful full-authentication responses: login (non-MFA), MFA login, refresh, and ClaveÚnica callback. MFA challenge responses MUST NOT set the cookie — it MUST only be set when a full session (access + refresh tokens) is established. The backend MUST accept the access token from the cookie first; if absent, fall back to `Authorization: Bearer` header for migration compatibility.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Login sets cookie | Valid credentials, no MFA | POST /api/auth/login succeeds | Set-Cookie: `access_token=<jwt>; HttpOnly; Secure; SameSite=Strict; Path=/` |
| MFA challenge skips cookie | MFA-enabled user, valid creds | POST /api/auth/login returns requiresMfa | No Set-Cookie header |
| MFA login sets cookie | Valid mfaToken + TOTP code | POST /api/auth/login/mfa succeeds | Set-Cookie header present |
| Dual auth: cookie wins | Request has both cookie and Bearer | Backend validates token | Cookie value is used; Bearer ignored |
| Dual auth: Bearer fallback | No cookie, Bearer header present | Backend validates token | Bearer token is used (migration safety) |

### Requirement: CSRF Protection (REQ-14)

All non-GET API routes SHALL require a custom HTTP header (`X-Requested-With`) to prevent cross-site request forgery. The system SHALL validate this header in middleware before request reaches handlers. GET requests are exempt.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| State-changing with header | Authenticated cookie, POST with `X-Requested-With` header | Request reaches CSRF middleware | Header present → request proceeds normally |
| State-changing missing header | Authenticated cookie, POST without custom header | Request reaches CSRF middleware | Header absent → 400 Bad Request or 403 Forbidden |
| GET requests exempt | Authenticated cookie, GET request | Request reaches CSRF middleware | No validation; request proceeds normally |

### Requirement: ISecurityPolicyService (REQ-15)

The system MUST provide an `ISecurityPolicyService` in the Application layer that reads security policy values from `ConfiguracionSistema` via in-memory cache. It SHALL expose typed methods: `GetLockoutMaxAttempts()`, `GetLockoutDurationMinutes()`, `GetJwtExpirationMinutes()`, `GetTotpWindowSeconds()`, `GetPasswordMinLength()`, `GetPasswordRequireUpper()`, `GetPasswordRequireSpecial()`. Each method MUST fall back to the same hardcoded default used in existing seeds when the ConfiguracionSistema entry is missing.

#### Scenario: Returns cached value
- GIVEN ConfiguracionSistema has LockoutMaxIntentos = 3
- WHEN `GetLockoutMaxAttempts()` is called twice
- THEN both calls return 3 and the repo is queried only once

#### Scenario: Falls back to default on missing key
- GIVEN ConfiguracionSistema has no "LockoutMaxIntentos" entry
- WHEN `GetLockoutMaxAttempts()` is called
- THEN returns 5 (default)

### Requirement: TOTP Window Driven by Runtime Config (REQ-16)

The system MUST read the TOTP validation window from `ISecurityPolicyService.GetTotpWindowSeconds()` instead of a hardcoded constant.

#### Scenario: TOTP uses runtime window
- GIVEN `GetTotpWindowSeconds()` returns 60
- WHEN `TotpService.ValidateCode()` validates a 6-digit code
- THEN it uses a 60-second validation window
