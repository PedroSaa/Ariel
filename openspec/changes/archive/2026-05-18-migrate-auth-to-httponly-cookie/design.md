# Design: Migrate Auth to HttpOnly Cookie

## Technical Approach

Switch token transmission from `Authorization: Bearer` (client-managed localStorage) to HttpOnly Secure SameSite=Strict cookie (server-managed). Backend dual-auth via `JwtBearerEvents.OnMessageReceived` — cookie first, Bearer fallback. Frontend removes all localStorage token reads — session restored via `GET /api/auth/me` on mount. Depends on same-origin proxy (Vite dev, Nginx prod) already implied by frontend's `/api` baseURL.

**Strategy B (refresh in localStorage)** deferred. **Refresh rotation** stays unchanged.

## Architecture Decisions

| # | Decision | Alternative | Rationale |
|---|----------|-------------|-----------|
| 1 | **SameSite=Strict** across all endpoints | SameSite=Lax for ClaveÚnica callback | Set-Cookie always accepted regardless of SameSite. All subsequent frontend→API calls are same-origin via proxy (`baseURL=/api`). Lax not needed. |
| 2 | **Cookie set in controller** via helper class | Middleware intercepting responses | Controller sees MFA vs full-auth result — knows when to skip cookie. Middleware would need response-body inspection (fragile). |
| 3 | **Custom header CSRF** (`X-Requested-With`) on non-GET | Full anti-CSRF token framework | Axios defaults `X-Requested-With`. Middleware checks presence. SameSite=Strict already prevents cookie sending cross-site — this is defense-in-depth, not the primary control. |
| 4 | **Refresh token in localStorage** (unchanged) | Refresh in HttpOnly cookie | Refresh rotation needs client to send current token — HttpOnly cookie hides it from JS. Deferred to future change. |
| 5 | **Vite proxy for dev** | SameSite=None for dev | Proxy preserves same-origin semantics. SameSite=None requires Secure + has cross-site implications. Proxy is standard SPA practice. |
| 6 | **Dual auth via OnMessageReceived** | Cookie-only cutover | Bearer fallback enables zero-downtime rollback. Any old client (mobile, integration) continues working. |

## Data Flow

```
Login Response:
  POST /api/auth/login → Valid creds, no MFA
  ← Set-Cookie: access_token=...; HttpOnly; Secure; SameSite=Strict; Path=/
  ← Body: { accessToken, refreshToken, expiresIn, user }  (Bearer fallback)

Authenticated Request:
  Frontend → GET /api/auth/me → Cookie: access_token=... → OnMessageReceived reads cookie → validates
  ← 200 { user }

Refresh:
  POST /api/auth/refresh { refreshToken } → Backend rotates tokens
  ← Set-Cookie: access_token=<new>
  ← Body: { accessToken, refreshToken, user }

Logout:
  POST /api/auth/logout { refreshToken } → Backend clears session
  ← Set-Cookie: access_token=; expires=Thu, 01 Jan 1970

ClaveÚnica Callback:
  ClaveÚnica → GET /api/auth/claveunica/callback?code=...&state=...
  → Backend validates → issues JWT → Set-Cookie
  → 302 redirect → frontend callback page (NO tokens in URL)
  → Frontend calls GET /api/auth/me → session restored

Session Restoration:
  AuthProvider mount → GET /api/auth/me
  → 200: set user in context → app renders
  → 401: unauthenticated → redirect to /login
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Api/Program.cs` | Modify | Add `JwtBearerEvents.OnMessageReceived` for dual auth. CORS: `.AllowCredentials()`, explicit `WithOrigins()`. |
| `api/DocFlow.Api/Helpers/CookieAuthHelper.cs` | **Create** | `SetAccessTokenCookie()` and `ClearAccessTokenCookie()` static methods. Single source of cookie config. |
| `api/DocFlow.Api/Controllers/AuthController.cs` | Modify | Call cookie helper on Login (non-MFA), LoginMfa, Refresh, Logout. Skip cookie on MFA challenge. |
| `api/DocFlow.Api/Controllers/ClaveUnicaController.cs` | Modify | Set cookie before 302 redirect. Remove `?accessToken&refreshToken` from redirect URL. Keep `?returnUrl` only. |
| `api/DocFlow.Api/Middleware/CsrfProtectionMiddleware.cs` | **Create** | Validate `X-Requested-With` presence on non-GET. 400 if absent. Exempt `/api/auth/claveunica/callback`. |
| `ui/src/lib/http.ts` | Modify | Remove Bearer interceptor. Remove 401→refresh queue (cookie auto-sent, backend handles refresh response). Keep error message extraction. |
| `ui/src/contexts/AuthContext.tsx` | Modify | Remove `accessToken`/`refreshToken` from state/reducer. Add `/me` call on provider mount. Keep `user` in localStorage for instant render. |
| `ui/src/pages/LoginPage.tsx` | Modify | Remove `authLogin()` token handling. On success, wait for `/me` to populate user. |
| `ui/src/pages/portal/ClaveUnicaCallbackPage.tsx` | Replace | Remove `parseJwtPayload`, token-from-URL logic. Call `/me` on mount. Handle MFA via `mfaToken` param only. |
| Specs (3 domain files) | Modify | Already written — merge on finalization slice. |

## Interfaces / Contracts

```csharp
// CookieAuthHelper.cs
public static class CookieAuthHelper
{
    public static void SetAccessTokenCookie(this HttpResponse response, string accessToken, bool secure = true)
    {
        response.Cookies.Append("access_token", accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = secure,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            MaxAge = TimeSpan.FromHours(8)
        });
    }

    public static void ClearAccessTokenCookie(this HttpResponse response)
    {
        response.Cookies.Delete("access_token", new CookieOptions
        {
            HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, Path = "/"
        });
    }
}
```

```csharp
// Program.cs — JwtBearerEvents
options.Events = new JwtBearerEvents
{
    OnMessageReceived = context =>
    {
        context.Token = context.Request.Cookies["access_token"]
                    ?? context.Request.Headers["Authorization"]
                        .FirstOrDefault()?.Replace("Bearer ", "");
        return Task.CompletedTask;
    }
};
```

## Testing Strategy

| Layer | What | Approach |
|-------|------|----------|
| Unit (Infrastructure) | `CookieAuthHelper` | Verify cookie options: `HttpOnly=true`, `Secure=true`, `SameSite=Strict`, `Path=/` |
| Unit (Application) | Auth handlers | **No changes** — handlers produce tokens via MediatR, unaware of transport |
| Integration (API) | Auth + ClaveÚnica controllers | WebApplicationFactory: verify `Set-Cookie` on Login/Refresh/Logout responses, absent on MFA challenge, `Clear-Cookie` on logout. `/me` works with cookie only (no Bearer). |
| Integration (API) | CSRF middleware | Non-GET without `X-Requested-With` → 400. GET without header → 200. |
| Unit (UI) | AuthContext | Mock `/me` 200 → `isAuthenticated=true`. Mock 401 → `isAuthenticated=false`. |
| Unit (UI) | http interceptor | Remove old Bearer localStorage tests. Verify no token injection. |
| Component (UI) | LoginPage, ClaveUnicaCallbackPage | Remove localStorage assertions. Verify `/me` call on mount. |
| E2E | Full login flow | Playwright: login → reload → verify authenticated. ClaveÚnica: callback → verify no tokens in URL. |

## Slice Boundaries (Chained PRs)

| Slice | Scope | Key Risk |
|-------|-------|----------|
| **1. Backend** (~400 lines) | `CookieAuthHelper`, `OnMessageReceived`, CORS+`AllowCredentials`, CSRF middleware, ClaveÚnica callback rewrite, controller tests. | CORS + `AllowCredentials` needs explicit origins (no `AllowAnyOrigin`). ClaveÚnica redirect chain. |
| **2. Frontend** (~350 lines) | Remove Bearer/locStorage from `http.ts`, `AuthContext`, `LoginPage`, `ClaveUnicaCallbackPage`. Add `/me` session restore. UI tests. | Session flash on reload until `/me` resolves. Mitigation: show global loading state. |
| **3. Finalization** (~150 lines) | Merge spec deltas into main specs. Remove legacy test mocks. All tests pass. | None expected. |

## Migration / Rollout

- **Dual auth active throughout**: cookie preferred, Bearer fallback.
- Frontend deploys after backend — old frontend continues with Bearer, new frontend uses cookie.
- Backend sends tokens in **both cookie + response body** during transition.
- Rollback: revert frontend PR. Backend still accepts Bearer. No sessions lost.
- Zero-downtime. No data migration. No feature flags needed.

## Open Questions

- [x] **ClaveÚnica callback SameSite tension**: **Resolved** — SameSite=Strict is safe. Set-Cookie is always accepted during the cross-site callback redirect. All subsequent frontend→API calls are same-origin via proxy. No Lax needed.
- [ ] **Vite dev proxy**: Does the Vite config already proxy `/api`? If not, add during frontend slice. Without it, cookie auth won't work in dev.
- [ ] **Production domain topology**: Will both frontend and API be served under the same domain (via Nginx reverse proxy)? This design assumes yes.
