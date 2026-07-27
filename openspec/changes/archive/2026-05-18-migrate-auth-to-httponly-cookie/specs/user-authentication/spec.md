# Delta for user-authentication

## ADDED Requirements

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

All non-GET API routes SHALL require a custom HTTP header (`X-CSRF-TOKEN` or `X-Requested-With`) to prevent cross-site request forgery. The system SHALL validate this header in middleware before request reaches handlers.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| State-changing with header | Authenticated cookie, POST with `X-CSRF-TOKEN` header | Request reaches CSRF middleware | Header present → request proceeds normally |
| State-changing missing header | Authenticated cookie, POST without custom header | Request reaches CSRF middleware | Header absent → 400 Bad Request or 403 Forbidden |
| GET requests exempt | Authenticated cookie, GET request | Request reaches CSRF middleware | No validation; request proceeds normally |

## MODIFIED Requirements

### Requirement: Login Endpoint (REQ-04)

`POST /api/auth/login` MUST accept `{ email, password }` and return `{ accessToken, refreshToken, expiresIn, user }` in the response body, AND MUST set `access_token` as HttpOnly cookie on success. `user` SHALL include `{ id, nombre, email, rut, permisos: string[], departamento: { id, nombre }, activo, intentosRestantes }`. Invalid/inactive/locked credentials MUST return `401` without revealing account state. If user has MFA enabled, MUST return `{ requiresMfa: true, mfaToken }` WITHOUT setting cookie.
(Previously: returned tokens in body only; no cookie behavior. MFA challenge returned { requiresMfa, mfaToken } with same body-only pattern.)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Valid credentials, no MFA | Active user, MfaEnabled=false, valid email+password | POST /api/auth/login | 200 + `{ accessToken, refreshToken, expiresIn: 28800, user: {...} }` + Set-Cookie |
| Invalid credentials | Wrong email or password | POST /api/auth/login | 401, no account-existence leak, no Set-Cookie |
| Inactive user | Deactivated account | Login with valid creds | 401, no leak, no Set-Cookie |
| Locked user | LockedUntil > UTC now | Login attempt | 401, no leak, no Set-Cookie |
| MFA-enabled user | MfaEnabled=true, valid creds | POST /api/auth/login | 200 + `{ requiresMfa: true, mfaToken }`, no tokens, no Set-Cookie |

### Requirement: /me Endpoint (REQ-05)

`GET /api/auth/me` MUST return the authenticated user's profile. Requires valid authentication (cookie preferred; Bearer fallback).
(Previously: "Requires valid Bearer token" — no cookie support.)

- **GIVEN** a valid `access_token` cookie **WHEN** GET /api/auth/me **THEN** 200 + `{ id, nombre, email, rut, rol, departamentoId, activo }`
- **GIVEN** no cookie, valid Bearer header **WHEN** GET /api/auth/me **THEN** 200 (migration compatibility)
- **GIVEN** no valid auth (no cookie, no Bearer, or both invalid) **WHEN** GET /api/auth/me **THEN** 401 Unauthorized

### Requirement: Refresh Token Endpoint (REQ-06)

`POST /api/auth/refresh` MUST accept `{ refreshToken }`, validate it by computing `SHA256.HashData(refreshToken)` and comparing against the stored `Usuario.RefreshTokenHash`, then rotate it (invalidate old, issue new), and return `{ accessToken, refreshToken, user }`. On success, MUST ALSO replace the `access_token` HttpOnly cookie with the new access token. Expired, replayed, or invalid refresh tokens MUST return `401` and MUST NOT mint replacement tokens or set cookies.
(Previously: no cookie behavior; tokens returned in body only.)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Valid token | Unexpired refresh token stored in `Usuario.RefreshTokenHash` | POST /api/auth/refresh with that token | 200 + `{ accessToken, refreshToken, user }` + Set-Cookie ; old token cleared |
| Replay attack | Token already rotated | POST /api/auth/refresh with it | 401, ALL active tokens for that user invalidated, no Set-Cookie |
| Expired token | Expired or invalid refresh token | POST /api/auth/refresh with it | 401, no replacement tokens, no Set-Cookie |

### Requirement: Logout Endpoint (REQ-07)

`POST /api/auth/logout` MUST invalidate the active refresh session and clear the `access_token` cookie (Set-Cookie with past expiry). It SHALL keep the same basic RBAC boundary. Requires valid authentication (cookie or Bearer).
(Previously: "Requires valid Bearer token" — no cookie clearing.)

- **GIVEN** an authenticated session with stored refresh token **WHEN** POST /api/auth/logout **THEN** `Usuario.RefreshTokenHash` cleared, `access_token` cookie cleared (past expiry), 200 OK
- **GIVEN** a session that already called logout **WHEN** the old refresh token is sent to POST /api/auth/refresh **THEN** 401 Unauthorized
