# TOTP MFA Specification

## Purpose

Time-based One-Time Password (TOTP) multi-factor authentication. Users enable MFA via QR code provisioning, verify with a 6-digit authenticator code, and disable when needed. Login flow enforces MFA for enabled users.

## Requirements

### Requirement: Enable MFA — QR Provisioning

`POST /api/auth/mfa/enable` MUST generate a TOTP secret (RFC 6238), store it as `MfaSecretKey` on the Usuario, and return a provisioning URI (`otpauth://totp/...`) for QR code generation. Requires valid Bearer token.

#### Scenario: Enable MFA returns provisioning URL
- GIVEN authenticated user with MfaEnabled=false
- WHEN `POST /api/auth/mfa/enable`
- THEN 200 + `{ provisioningUri, secretKey }`; MfaSecretKey is stored; MfaEnabled stays false until verified

### Requirement: Verify MFA Code

`POST /api/auth/mfa/verify` MUST accept `{ code }` (6 digits), validate against the stored `MfaSecretKey` using RFC 6238 window (-1,0,+1), and set `MfaEnabled=true` on success. Requires valid Bearer token.

#### Scenario: Valid code enables MFA
- GIVEN user with stored MfaSecretKey
- WHEN POST /api/auth/mfa/verify with valid 6-digit code
- THEN 200 + `{ success: true }`; MfaEnabled=true

#### Scenario: Invalid code rejected
- GIVEN user with stored MfaSecretKey
- WHEN POST /api/auth/mfa/verify with invalid code
- THEN 400 + `{ success: false, error: "CodigoInvalido" }`; MfaEnabled remains false

### Requirement: Disable MFA

`POST /api/auth/mfa/disable` MUST clear `MfaSecretKey` and set `MfaEnabled=false`. Requires valid Bearer token.

#### Scenario: Disable MFA
- GIVEN user with MfaEnabled=true
- WHEN POST /api/auth/mfa/disable
- THEN 200; MfaSecretKey cleared, MfaEnabled=false

### Requirement: MFA Login Enforcement

When `MfaEnabled=true`, `POST /api/auth/login` MUST return `{ requiresMfa: true, mfaToken }` (no JWT). `POST /api/auth/login/mfa` MUST accept `{ mfaToken, code }`, validate the TOTP code, and issue JWT tokens on success.

#### Scenario: MFA login flow succeeds
- GIVEN user with MfaEnabled=true and valid password
- WHEN POST /api/auth/login returns requiresMfa
- THEN client calls POST /api/auth/login/mfa with valid code
- AND receives `{ accessToken, refreshToken, user, expiresIn }`

#### Scenario: MFA login with invalid code
- GIVEN valid mfaToken
- WHEN POST /api/auth/login/mfa with invalid code
- THEN 401 Unauthorized

### Requirement: Middleware Enforcement

The system MUST prevent access to sensitive endpoints (e.g. `/api/admin/*`) for users with `MfaEnabled=false` via a `RequireMfaAttribute` filter. This SHALL be configurable (e.g., feature-flag or per-role toggle).

#### Scenario: Admin access without MFA rejected
- GIVEN authenticated user with MfaEnabled=false
- WHEN accessing `/api/admin/usuarios`
- THEN 403 + `{ error: "MFARequired" }`
