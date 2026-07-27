# Delta for user-authentication

## ADDED Requirements

### Requirement: Permission Source from Dynamic Model (REQ-17)

The system MUST derive the authenticated user's `permisos: string[]` from the dynamic `Rol → RolPermiso → Permiso` model (database) when `Usuario.RolId` is assigned. When `RolId` is null (migration gap), the system MUST fall back to the existing `PermisosDto` enum-based mapping. The system MUST NOT cache permissions in JWT claims — every auth response re-derives them from the database.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Dynamic model source | User with `RolId = "guid"` and seed permissions `["bandeja.ver","documentos.crear"]` | Any auth response (login, /me, refresh) | `permisos` = `["bandeja.ver","documentos.crear"]` from DB |
| Enum fallback when null | User with `RolId = null` (migration gap) | Any auth response | `permisos` computed from `PermisosDto` enum switch (backward-compatible) |
| Live DB reflection | User's RolPermiso changed after last auth | GET /api/auth/me | `permisos` reflects current DB state, not stale values |

## MODIFIED Requirements

### Requirement: Login Endpoint (REQ-04)

`POST /api/auth/login` MUST accept `{ email, password }` and return `{ accessToken, refreshToken, expiresIn, user }` in the response body, AND MUST set `access_token` as HttpOnly cookie on success. The `user` object MUST include `permisos: string[]` derived from the dynamic model (with enum fallback when RolId is null). `expiresIn` SHALL be derived from `ISecurityPolicyService.GetJwtExpirationMinutes()`. Invalid/inactive/locked credentials MUST return `401` without revealing account state. Lockout check SHALL use `ISecurityPolicyService.GetLockoutMaxAttempts()` for threshold and `GetLockoutDurationMinutes()` for remaining lockout display.
(Previously: hardcoded `expiresIn: 28800` (8h), hardcoded 5-attempt lockout, hardcoded 30-min duration; now also includes `permisos` in user response)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Valid credentials with dynamic permisos | Active user with RolId and 3 permissions, `GetJwtExpirationMinutes()=120` | POST /api/auth/login | 200 + `{ accessToken, ..., expiresIn: 7200, user: { ..., permisos: ["p1","p2","p3"] } }` + Set-Cookie |
| RolId null fallback | Active user with RolId=null | POST /api/auth/login | 200 + `user.permisos` from enum fallback |
| Lockout threshold from config | User with 2 failed attempts, `GetLockoutMaxAttempts()=3` | 3rd failed login | Lockout applied, 401 + no leak |
| Lockout duration from config | Blocked user, `GetLockoutDurationMinutes()=15` | Login attempt while locked | 401, locked until now+15min |

### Requirement: /me Endpoint (REQ-05)

`GET /api/auth/me` MUST return the authenticated user's profile including `permisos: string[]` from the dynamic model (with enum fallback when RolId is null) and `rolId: string | null`. Requires valid authentication (cookie preferred; Bearer fallback for migration compatibility).
(Previously: /me returned `{ id, nombre, email, rut, rol, departamentoId, activo }` without permisos or rolId)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Dynamic permisos + rolId | User with RolId="x", 2 permissions | GET /api/auth/me | 200 + `{ ..., permisos: ["p1","p2"], rolId: "x", rol: "Operador", ... }` |
| Null RolId fallback | User with RolId=null | GET /api/auth/me | 200 + `{ ..., permisos: [...], rolId: null, rol: "Administrador", ... }` from enum |
| Cookie auth preferred | Valid cookie + Bearer header | GET /api/auth/me | Cookie token used (migration compatibility preserved) |
| No auth | No cookie, no Bearer | GET /api/auth/me | 401 Unauthorized |

### Requirement: Refresh Token Endpoint (REQ-06)

`POST /api/auth/refresh` MUST accept `{ refreshToken }`, validate it by computing `SHA256.HashData(refreshToken)` and comparing against the stored `Usuario.RefreshTokenHash`, then rotate it (invalidate old, issue new), and return `{ accessToken, refreshToken, user }` with the same authenticated-user shape. The `user` object MUST include `permisos: string[]` derived from the dynamic model (with enum fallback). On success, MUST ALSO replace the `access_token` HttpOnly cookie with the new access token. Expired, replayed, or invalid refresh tokens MUST return `401` and MUST NOT mint replacement tokens or set cookies.
(Previously: refresh returned user without `permisos` field)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Valid token with dynamic permisos | Unexpired refresh token stored, user has RolId with permissions | POST /api/auth/refresh with that token | 200 + new `{ accessToken, refreshToken, user: { ..., permisos: [...] } }` + Set-Cookie; old token cleared |
| Replay attack | Token already rotated | POST /api/auth/refresh with it | 401, ALL active tokens invalidated, no Set-Cookie |
| Expired token | Expired or invalid refresh token | POST /api/auth/refresh with it | 401, no replacement tokens issued, no Set-Cookie |
