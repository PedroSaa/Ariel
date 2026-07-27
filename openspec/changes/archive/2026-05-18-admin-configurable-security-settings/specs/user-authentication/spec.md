# Delta for user-authentication

## ADDED Requirements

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

## MODIFIED Requirements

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

### Requirement: Usuario Entity Extensions (REQ-08)

The system MUST extend Usuario with: `Rut` (string), `RefreshTokenHash` (string?), `RefreshTokenExpiry` (DateTime?), `FailedLoginAttempts` (int, default 0), `LockedUntil` (DateTime?), `LastLogin` (DateTime?), `MfaEnabled` (bool, default false), `MfaSecretKey` (string?). Lockout threshold SHALL be read from `ISecurityPolicyService.GetLockoutMaxAttempts()` instead of the hardcoded value of 5. Lockout duration SHALL be read from `ISecurityPolicyService.GetLockoutDurationMinutes()` instead of hardcoded 30 min.

- **GIVEN** `Usuario.Crear` factory **WHEN** invoked with new `rut` parameter **THEN** `Rut` is set, `FailedLoginAttempts = 0`, `MfaEnabled = false`, all nullable fields null (unchanged)
- **GIVEN** an existing Usuario **WHEN** `SetRefreshToken(hash, expiry)` is called **THEN** `RefreshTokenHash` and `RefreshTokenExpiry` are updated (unchanged)
- **GIVEN** `GetLockoutMaxAttempts()` = 3 and `FailedLoginAttempts >= 3` **WHEN** login attempt fails **THEN** `LockedUntil` is set to UTC now + `GetLockoutDurationMinutes()`, `FailedLoginAttempts` is reset to 0 (previously hardcoded 5 attempts, 30 min)
- **GIVEN** a successful login **WHEN** the session is established **THEN** `LastLogin` is updated and `FailedLoginAttempts` is reset to 0 (unchanged)

(Previously: hardcoded threshold of 5 failed attempts, hardcoded 30 min lockout duration)

### Requirement: Login Endpoint (REQ-04)

`POST /api/auth/login` MUST accept `{ email, password }` and return `{ accessToken, refreshToken, expiresIn, user }` in the response body, AND MUST set `access_token` as HttpOnly cookie on success. `expiresIn` SHALL be derived from `ISecurityPolicyService.GetJwtExpirationMinutes()`. Invalid/inactive/locked credentials MUST return `401` without revealing account state. Lockout check SHALL use `ISecurityPolicyService.GetLockoutMaxAttempts()` for threshold and `GetLockoutDurationMinutes()` for remaining lockout display.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Valid credentials, config-driven expiry | Active user, `GetJwtExpirationMinutes()` = 120 | POST /api/auth/login | 200 + `{ accessToken, ..., expiresIn: 7200 }` + Set-Cookie |
| Lockout threshold from config | User with 2 failed attempts, `GetLockoutMaxAttempts()` = 3 | 3rd failed login | Lockout applied, 401 + no leak |
| Lockout duration from config | Blocked user, `GetLockoutDurationMinutes()` = 15 | Login attempt while locked | 401, locked until now+15min |

(Previously: hardcoded `expiresIn: 28800` (8h), hardcoded 5-attempt lockout, hardcoded 30-min duration)
