# Exploration: migrate-auth-to-httponly-cookie

> Migrate the current auth flow from `localStorage` + `Authorization: Bearer` to **HttpOnly cookie-based JWT transmission**, preserving the project split architecture and existing security/admin functionality.

---

## Executive Summary

The codebase has a clear architectural drift: the **spec intent** is for JWT in HttpOnly cookies, but **current implementation** stores tokens in `localStorage` and sends them via `Authorization: Bearer` header. This exploration confirms the drift exists in 3 key areas (http interceptor, AuthContext, ClaveÚnica callback) and identifies the full scope of changes across frontend, backend, and spec layers. The migration is feasible but requires careful handling of CSRF, CORS, refresh token strategy, and ClaveÚnica OIDC callback redirects.

---

## 1. Current Auth Flow (as implemented)

### 1.1 Frontend — Token Storage & Transmission

| Mechanism | Where | What it does |
|-----------|-------|-------------|
| `localStorage` | `ui/src/contexts/AuthContext.tsx` (L46-57, L64-65, L96-104) | Stores `accessToken`, `refreshToken`, `user` in localStorage |
| `localStorage` | `ui/src/lib/http.ts` (L12-16) | Reads `accessToken` from localStorage, injects `Authorization: Bearer {token}` |
| `localStorage` | `ui/src/lib/http.ts` (L54, L79-91) | Reads `refreshToken` from localStorage for 401 retry; stores new tokens back |
| Axios interceptor | `ui/src/lib/http.ts` (L38-128) | Response interceptor: on 401, uses refresh token to get new tokens; queues concurrent requests |

### 1.2 Frontend — Login Flow

```
LoginPage.tsx
  → login(email, password)      [ui/src/lib/api/auth.ts L38-40]
    → POST /api/auth/login       via Axios (http.ts instance)
      → Bearer injection: NONE (first request)
    ← { accessToken, refreshToken, expiresIn, user }
  → AuthContext.login(user, accessToken, refreshToken)
    → localStorage.setItem('accessToken', accessToken)
    → localStorage.setItem('refreshToken', refreshToken)
    → localStorage.setItem('user', JSON.stringify(user))
```

### 1.3 Frontend — Refresh Flow

```
401 response from any API call
  → http.ts response interceptor (L53-107)
    → localStorage.getItem('refreshToken')
    → POST /api/auth/refresh { refreshToken }
    ← { accessToken, refreshToken, user }
    → localStorage.setItem('accessToken', newAccessToken)
    → localStorage.setItem('refreshToken', newRefreshToken)
    → Retry original request with new Bearer token
```

### 1.4 Backend — Token Generation & Validation

| Component | File | Role |
|-----------|------|------|
| `IJwtProvider` | `Domain/Interfaces/IJwtProvider.cs` | Interface: `GenerateTokens()`, `ValidateRefreshToken()`, MFA tokens |
| `JwtProvider` | `Infrastructure/Auth/JwtProvider.cs` | Generates JWT with claims (nameidentifier, email, role, nombre, mfa_completed), refresh token as 64-byte random + user ID prefix |
| `JWT validation` | `Api/Program.cs` (L31-44) | `AddJwtBearer()` configured with symmetric key, validates issuer/audience/lifetime |
| `AuthController` | `Api/Controllers/AuthController.cs` | Returns `{ accessToken, refreshToken, expiresIn, user }` in response body |

### 1.5 Backend — Login Handler

```
LoginCommandHandler (L52-131)
  1. Get user by email
  2. Check lockout → bloqueado
  3. Verify password
  4. Check active status
  5. If MFA enabled → verify code or issue challenge
  6. Generate tokens via IJwtProvider.GenerateTokens()
  7. Store refresh token hash on Usuario entity
  8. Return LoginResultDto { AccessToken, RefreshToken, ExpiresIn, User }
```

### 1.6 ClaveÚnica OIDC Flow

```
GET /api/auth/claveunica/callback?code=xxx&state=yyy
  → ClaveUnicaController.Callback (L51-122)
    1. Validate state from cache
    2. Exchange code for tokens via ClaveUnicaService.ExchangeCodeAsync()
    3. Validate id_token via JWKS
    4. Find or create user by RUT
    5. Generate JWT tokens
    6. Redirect to: {frontendUrl}/claveunica/callback?accessToken=...&refreshToken=...&returnUrl=...
    
  → ClaveUnicaCallbackPage.tsx (L41-77)
    1. Read tokens from query params
    2. Parse JWT payload to extract user info
    3. Call AuthContext.login(user, accessToken, refreshToken)
    4. Navigate to returnUrl
```

### 1.7 Test Coverage

| Test Suite | Tests | What it covers |
|-----------|-------|---------------|
| `AuthContext.test.tsx` | 10 tests | Login, logout, token rotation, localStorage persistence |
| `http.test.ts` | 8 tests | 401 refresh flow, error extraction |
| `login.test.ts` (API) | 3 tests | Login/refresh responses contract |
| `auth.test.ts` (validations) | 13 tests | Password policy, change/reset schemas |
| `AuthControllerTests.cs` | ~10 tests | Login, refresh, MFA, logout controller behavior |
| `ClaveUnicaCallbackPage.test.tsx` | 2 tests | Callback with/without tokens |

**All tests use localStorage directly** — every test that sets up auth calls `setupAuthInStorage()` which writes to localStorage.

---

## 2. Spec Sources That Define the Intended Cookie Behavior

### 2.1 Spec Files Reviewed

| File | Mentions cookies? | Relevant content |
|------|-----------------|-----------------|
| `openspec/specs/user-authentication/spec.md` | ❌ No | JWT Bearer + refresh token rotation. No cookie mention. |
| `openspec/specs/claveunica-oidc/spec.md` | ❌ No | OIDC code exchange, tokens in URL callback |
| `openspec/specs/totp-mfa/spec.md` | ❌ No | TOTP MFA flow, no cookie mention |
| `openspec/changes/fix-security-admin-contracts/specs/user-authentication/spec.md` | ❌ No | Delta spec — contract alignment only |
| `openspec/changes/security-admin-spec-alignment/exploration.md` | ❌ No | Gap analysis — does NOT mention cookie auth |

### 2.2 Finding: Cookie Auth is NOT Formalized in Any Spec

**The root spec direction for HttpOnly cookie auth exists as an architectural intent but has NOT been formalized in any `spec.md` file.** This is significant because:

- No spec defines how cookies should be set (path, domain, secure flag, same-site)
- No spec defines CSRF strategy
- No spec defines refresh token cookie vs. access token cookie boundaries
- The ClaveÚnica spec explicitly shows tokens in URL query parameters (CU-07, CU-05)

**First task before implementing: write a formal spec for the cookie-based auth behavior.**

---

## 3. Main Architectural Changes Required

### 3.1 Backend Changes

#### A. JWT Bearer + Cookie Dual Authentication (Critical)

The backend must accept JWT from BOTH sources during migration:
- **Cookie**: `HttpOnly` cookie named `access_token` (or similar)
- **Header**: `Authorization: Bearer` (deprecated but maintained during migration)

This requires modifying the `AddJwtBearer` configuration in `Program.cs`:

```csharp
// Current: reads from Authorization header only
options.Events = new JwtBearerEvents
{
    OnMessageReceived = context =>
    {
        // Phase 1: try cookie first
        var token = context.Request.Cookies["access_token"];
        if (string.IsNullOrEmpty(token))
        {
            // Fallback to Bearer header (legacy)
            token = context.Request.Headers["Authorization"]
                .FirstOrDefault()?.Replace("Bearer ", "");
        }
        context.Token = token;
        return Task.CompletedTask;
    }
};
```

#### B. Login Endpoint — Set HttpOnly Cookie

`POST /api/auth/login` must now:
- Generate tokens as before
- Set `access_token` as **HttpOnly, Secure, SameSite=Strict** cookie via `Response.Cookies.Append()`
- Continue returning `refreshToken` in response body (or set as separate HttpOnly cookie)
- Return user DTO as before

```csharp
// In AuthController.Login():
Response.Cookies.Append("access_token", result.AccessToken, new CookieOptions
{
    HttpOnly = true,
    Secure = true,          // production
    SameSite = SameSiteMode.Strict,
    Expires = result.ExpiresAt,
    Path = "/",
});
```

#### C. Refresh Endpoint — Read Cookie, Rotate Cookie

`POST /api/auth/refresh` must:
- Read `access_token` from cookie (or from refresh token in body)
- Validate, rotate, set new cookie
- Return new refresh token

#### D. Logout Endpoint — Clear Cookie

`POST /api/auth/logout` must clear the `access_token` cookie:

```csharp
Response.Cookies.Append("access_token", "", new CookieOptions
{
    HttpOnly = true,
    Expires = DateTimeOffset.UtcNow.AddDays(-1),
    Path = "/",
});
```

#### E. CORS — Allow Credentials

Current CORS config (`Program.cs` L50-54):
```csharp
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()));
```

Must become:
```csharp
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()));       // REQUIRED for cookies
```

#### F. ClaveÚnica Callback — Set Cookie via Redirect

Instead of passing `?accessToken=` in the redirect URL, the backend must:
- Set the `access_token` cookie server-side
- Redirect without tokens in the URL

BUT HTTP redirects from `accounts.claveunica.gob.cl` callback → backend API → frontend set-cookie requires careful SameSite handling.

**Current flow (insecure):**
```
ClaveÚnica → Callback → Backend → 302 to frontend?accessToken=XXX&refreshToken=YYY
```

**Target flow:**
```
ClaveÚnica → Callback → Backend → Set-Cookie → 302 to frontend callback page
```

The frontend callback page no longer needs to parse tokens.

### 3.2 Frontend Changes

#### A. Remove Bearer Header Injection

`ui/src/lib/http.ts` — Remove `Authorization: Bearer` from request interceptor. Access token will be sent automatically via cookie.

```typescript
// BEFORE:
http.interceptors.request.use((config) => {
  const accessToken = localStorage.getItem('accessToken');
  if (accessToken) {
    config.headers.Authorization = `Bearer ${accessToken}`;
  }
  return config;
});

// AFTER:
http.interceptors.request.use((config) => {
  // No need to inject Bearer — cookie is sent automatically
  return config;
});
```

#### B. Remove localStorage Token Storage

`ui/src/contexts/AuthContext.tsx` — Remove accessToken and refreshToken from state and localStorage:
- Remove `accessToken` from `AuthState` (keep `user`, `isAuthenticated`)
- Remove `persistLogin()` localStorage writes for tokens
- Keep `user` in localStorage for session restoration on reload
- Change `isAuthenticated` detection: check if user exists (cookie auto-validated on each request)

However, **there's a timing issue**: on page load, we don't know if the cookie JWT is valid until we make an API call. Options:
1. **Lazy auth**: Start as unauthenticated, call `GET /api/auth/me` on mount. If 401 → redirect to login.
2. **Status endpoint**: Create `GET /api/auth/status` that validates the cookie JWT.
3. **Short flash**: Use localStorage `user` + assume cookie is valid until a 401 occurs.

#### C. Remove 401 Refresh Queue Logic

With HttpOnly cookies, the refresh flow changes dramatically. Options:
1. **Server-side refresh**: Set up a separate refresh token cookie that the backend uses to auto-rotate on 401. Frontend just retries the request.
2. **Manual refresh endpoint**: Still call `POST /api/auth/refresh` but send refresh token in request body (from localStorage).
3. **Silent refresh via cookie**: Backend auto-refreshes when access token is expired but refresh token cookie is valid.

Option 3 is the cleanest but requires more backend work. Option 2 is simpler during migration.

#### D. ClaveÚnica Callback Page — Simplify

`ui/src/pages/portal/ClaveUnicaCallbackPage.tsx` — Remove token parsing from URL. After redirect, just wait for the cookie to be set and call `GET /api/auth/me` to get user info.

#### E. LoginPage — Simplify

Remove token handling. After `POST /api/auth/login`, just call `GET /api/auth/me` to get user data (cookie is already set by the login response).

### 3.3 Anti-CSRF Strategy

Unlike Bearer token auth where the token is explicitly provided, cookie-based auth is vulnerable to CSRF. Required:

1. **SameSite=Strict/Lax** on the access token cookie — prevents cross-site form submissions
2. **CSRF token**: Either a custom header (the simplest — e.g. `X-CSRF-TOKEN`) or a double-submit cookie pattern
3. **Custom header requirement**: The simplest approach is to require a custom header like `X-Requested-With: XMLHttpRequest` on all state-changing requests (works because custom headers trigger CORS preflight)

Recommended approach:
- Set `SameSite=Strict` on access token cookie (blocks all cross-site usage)
- Require `X-CSRF-TOKEN` header matching a cookie value for non-GET requests
- Or use the simpler approach: require `Content-Type: application/json` + custom header (effectively blocks simple CSRF)

### 3.4 Two Refresh Token Strategies

**Strategy A: Refresh token in HttpOnly cookie**

| Pros | Cons |
|------|------|
| Fully opaque to JS | Can't read refresh token expiry client-side |
| More secure | Backend needs two cookie middleware |
| Auto-refresh possible | More complex logout (need to clear both cookies) |

**Strategy B: Refresh token in localStorage + access token in cookie**

| Pros | Cons |
|------|------|
| Simpler migration | Refresh token still in localStorage (semi-weak) |
| Client can read refresh token exp | Hybrid pattern — two token sources |
| Works with existing refresh endpoint | Need to send refresh token in request body |

**Recommendation: Strategy B for initial migration** — minimizes change surface while getting the main benefit (access token in HttpOnly cookie).

---

## 4. Risk Areas

### 4.1 CSRF

| Risk | Severity | Mitigation |
|------|----------|------------|
| Cross-site request forgery via cookie auth | **HIGH** | SameSite=Strict, custom headers, CSRF token validation |
| Existing endpoints accept JSON — need consistent CSRF protection | **MEDIUM** | Add `[ValidateAntiForgeryToken]` or custom middleware |

### 4.2 CORS + Credentials

| Risk | Severity | Mitigation |
|------|----------|------------|
| `AllowCredentials()` required but incompatible with `AllowAnyOrigin()` | **HIGH** | Change CORS to explicit origins only (`localhost:5173`, production domain) |
| Vite dev server proxy must forward cookies | **LOW** | Configure Vite's `server.proxy` with `changeOrigin: true` |

### 4.3 Refresh Token Handling

| Risk | Severity | Mitigation |
|------|----------|------------|
| Refresh flow requires both cookie (access) and localStorage (refresh) | **MEDIUM** | Strategy B: keep refresh in localStorage during migration |
| 401 retry queue still references localStorage | **MEDIUM** | Refactor interceptor to rely on refresh endpoints returning cookies |

### 4.4 ClaveÚnica Callback

| Risk | Severity | Mitigation |
|------|----------|------------|
| Redirect URL passes tokens as query params (current: insecure) | **HIGH** | Move tokens to cookies in the 302 response; use `SameSite=Lax` for cross-site redirect |
| ClaveÚnica redirect flow involves multiple hops (ClaveÚnica → backend → frontend) | **MEDIUM** | Test with real ClaveÚnica OIDC flow |

### 4.5 MFA Flow

| Risk | Severity | Mitigation |
|------|----------|------------|
| MFA challenge uses `mfaToken` in response body — cookie needs to be set only after full auth | **LOW** | Don't set cookie on MFA challenge response; only set it on successful MFA login |
| `LoginMfa` endpoint needs cookie support | **LOW** | Same pattern as login: set cookie on success |

### 4.6 Tests

| Risk | Severity | Mitigation |
|------|----------|------------|
| ALL tests rely on localStorage for auth setup | **HIGH** | Rewrite `setupAuthInStorage()` to mock HTTP responses instead |
| `AuthContext.test.tsx` tests expect `accessToken`/`refreshToken` in state | **HIGH** | Remove token assertions, replace with user-only assertions |
| `http.test.ts` tests mock localStorage access for 401 refresh | **HIGH** | Rewrite to test cookie-based refresh or remove refresh interceptor tests |
| `AuthControllerTests.cs` integration tests — no cookie testing | **MEDIUM** | Add integration tests that validate `Set-Cookie` headers |
| `ClaveUnicaCallbackPage.test.tsx` expects tokens from URL | **MEDIUM** | Simplify test — no more tokens in query params |

### 4.7 Session Persistence on Page Reload

| Risk | Severity | Mitigation |
|------|----------|------------|
| Current: reads tokens from localStorage on reload → instant auth | **HIGH** | New: must call `GET /api/auth/me` on load to validate cookie JWT |
| Race condition: UI flashes unauthenticated before `/me` resolves | **MEDIUM** | Show global loading state until initial auth check completes |
| Multiple tabs: cookie shared across tabs (good), but state management changes | **LOW** | Cookies are cross-tab by nature — the `/me` call on each tab init handles this |

### 4.8 Gradual Migration / Dual Token Support

| Risk | Severity | Mitigation |
|------|----------|------------|
| Need to support BOTH Bearer and cookie during rollout | **MEDIUM** | `JwtBearerEvents.OnMessageReceived` tries cookie first, falls back to Bearer header |
| Old tokens in localStorage must be cleared after migration | **LOW** | After login response with cookie, clear localStorage tokens |
| Users with active sessions during deployment | **MEDIUM** | Cookie will be set on their next `POST /api/auth/refresh` call |

---

## 5. File Change Map (Preliminary)

### Backend (C#)

| File | Change | Risk |
|------|--------|------|
| `Api/Program.cs` — CORS: `AllowCredentials()`, JwtBearer events | Modify | Medium |
| `Api/Controllers/AuthController.cs` — Login/Refresh/Logout set cookie | Modify | Medium |
| `Api/Controllers/ClaveUnicaController.cs` — Callback sets cookie, remove tokens from redirect URL | Modify | High (OIDC flow) |
| `Application/Auth/DTOs/LoginResultDto.cs` — Optionally remove `AccessToken` from DTO | Modify | Medium |
| `Infrastructure/Auth/JwtProvider.cs` — No changes needed? | None | — |
| New: `Api/Middleware/CookieJwtMiddleware.cs` or extend existing | Create | Low |

### Frontend (TypeScript/React)

| File | Change | Risk |
|------|--------|------|
| `ui/src/lib/http.ts` — Remove Bearer injection, rework refresh flow | Modify | High (interceptor logic) |
| `ui/src/contexts/AuthContext.tsx` — Remove token state, use user-only | Modify | High (all consumers) |
| `ui/src/contexts/AuthContext.test.tsx` — Rewrite tests | Modify | High (10 tests) |
| `ui/src/lib/http.test.ts` — Rewrite refresh tests | Modify | High (8 tests) |
| `ui/src/lib/api/auth.ts` — Remove `refreshToken()` or change | Modify | Low |
| `ui/src/lib/api/__tests__/auth.test.ts` — Update test expectations | Modify | Low |
| `ui/src/pages/LoginPage.tsx` — Remove token handling | Modify | Low |
| `ui/src/pages/LoginPage.test.tsx` — Update tests | Modify | Low |
| `ui/src/pages/portal/ClaveUnicaCallbackPage.tsx` — Remove token parsing | Modify | Low |
| `ui/src/pages/portal/ClaveUnicaCallbackPage.test.tsx` — Update | Modify | Low |
| `ui/src/test/utils.tsx` — `setupAuthInStorage()` changes | Modify | Medium (test infra) |
| `ui/src/hooks/useAuth.ts` — Verify it works without tokens | Check | Low |

### Specs (OpenSpec)

| File | Change | Risk |
|------|--------|------|
| `openspec/specs/user-authentication/spec.md` — Add cookie flow requirements | Create/Modify | Low (doc only) |
| `openspec/specs/claveunica-oidc/spec.md` — Update callback flow | Modify | Low |

---

## 6. Suggested Scope Boundaries (for Chained PRs)

Given the delivery strategy is `auto-chain`, the change should be split into **3 slices**:

### Slice 1: Backend Cookie Support (~400 lines)

**Goal**: Backend can set/read/clear HttpOnly cookies for JWT. Dual-mode auth (cookie + Bearer fallback).

| Task | Files |
|------|-------|
| Add `JwtBearerEvents.OnMessageReceived` for dual auth | `Program.cs` |
| Add CORS `AllowCredentials()` | `Program.cs` |
| Login endpoint sets `access_token` cookie | `AuthController.cs` |
| Refresh endpoint reads cookie / sets new one | `AuthController.cs` |
| Logout endpoint clears cookie | `AuthController.cs` |
| MFA login sets cookie | `AuthController.cs` |
| ClaveÚnica callback sets cookie, removes tokens from URL | `ClaveUnicaController.cs` |
| Anti-CSRF header validation | New middleware or filter |
| Backend tests | `AuthControllerTests.cs` |

**Risks**: ClaveÚnica OIDC flow (hard to test without real integration), CORS with `AllowCredentials()`

### Slice 2: Frontend Cookie Consumption (~350 lines)

**Goal**: Frontend stops using localStorage for access tokens. Reads cookie-based auth.

| Task | Files |
|------|-------|
| Remove Bearer header from http.ts request interceptor | `http.ts` |
| Simplify 401 refresh flow (remove localStorage refresh queue) | `http.ts` |
| Rewrite AuthContext: remove `accessToken`/`refreshToken` from state | `AuthContext.tsx` |
| Add `/me` call on mount for session restoration | `AuthContext.tsx` or `App.tsx` |
| Update LoginPage to avoid token handling | `LoginPage.tsx` |
| Update ClaveUnicaCallbackPage to remove token parsing | `ClaveUnicaCallbackPage.tsx` |
| Frontend tests | All related test files |

**Risks**: Session restoration timing, UI flash, all tests need rewriting

### Slice 3: Spec & Test Finalization (~200 lines)

**Goal**: Specs are updated, all tests pass, coverage is maintained.

| Task | Files |
|------|-------|
| Update `user-authentication` spec with cookie requirements | `openspec/specs/user-authentication/spec.md` |
| Update `claveunica-oidc` spec with new callback flow | `openspec/specs/claveunica-oidc/spec.md` |
| Write integration tests for cookie-based auth | Various |
| Write CSRF validation tests | New test files |
| Clean up legacy test mocks for localStorage | Test utilities |

---

## 7. Open Questions

| Question | Impact | Needs Decision From |
|----------|--------|-------------------|
| Should refresh token ALSO be in an HttpOnly cookie, or stay in localStorage? | High — affects complexity and security posture | Architect |
| CSRF strategy: custom header only, or full anti-CSRF token? | Medium — affects every non-GET endpoint | Architect |
| Should we support both Bearer AND cookie auth simultaneously during migration, or cut over? | High — affects deploy risk and rollback | Architect + Team |
| What cookie name for access token? (`access_token`, `jwt`, `df_access`?) | Low | Team convention |
| Cookie path — `/api` only or `/`? | Medium — affects SPA asset requests | Architect |
| Should we add `Secure` flag even in development (requires HTTPS)? | Medium — affects dev setup | Team |
| ClaveÚnica callback: can we really avoid tokens in URL with the OIDC redirect chain? | High — OIDC constraint may force tokens in URL | Architect |

---

## 8. Ready for Proposal

✅ **Yes — ready for SDD Propose.**

The exploration identified:

- **3 main areas of drift**: http.ts interceptor, AuthContext, ClaveÚnica callback
- **~20 files affected** across frontend + backend
- **3 chained PRs** recommended (Backend cookie → Frontend cookie → Spec & finalization)
- **8 risk categories** identified with mitigations
- **1 critical prerequisite**: cookie auth must be formalized in a spec before implementation
- **Effort estimate**: ~5-7 days for a full-stack developer (3 slices)
