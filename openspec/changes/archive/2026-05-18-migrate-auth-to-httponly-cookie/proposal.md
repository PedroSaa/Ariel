# Proposal: Migrate Auth to HttpOnly Cookie

## Intent

JWT in `localStorage` is vulnerable to XSS — any injected script exfiltrates tokens silently. HttpOnly cookies are inaccessible to JavaScript, eliminating the primary exfiltration vector. The codebase spec intent already targets HttpOnly cookies, but the implementation drifted to `localStorage` + `Authorization: Bearer`. This migration closes that gap while preserving the split architecture (auth ownership stays in backend).

## Scope

### In Scope
- Backend sets `access_token` as HttpOnly cookie on login, refresh, MFA, and ClaveÚnica callback
- Backend dual auth: cookie first, Bearer header fallback (migration safety)
- CORS `AllowCredentials()` + explicit origins
- Anti-CSRF via `SameSite=Strict` + custom header requirement
- Frontend removes `localStorage` token reads, removes Bearer injection, removes token state
- Frontend session restoration via `GET /api/auth/me` on mount
- ClaveÚnica callback: backend sets cookie server-side, removes tokens from redirect URL
- All test suites rewritten for cookie-based auth

### Out of Scope
- Refresh token in HttpOnly cookie (stays in `localStorage` — Strategy B)
- Full anti-CSRF token framework (custom header only for Phase 1)
- Backend token introspection endpoint (deferred)
- Automated logout on idle/expiry UX improvements

## Capabilities

### New Capabilities
None — existing auth capabilities are modified, not introduced.

### Modified Capabilities
- `user-authentication`: Token transmission changes from Bearer header to HttpOnly cookie. Login, refresh, logout, and /me endpoints adjust accordingly. REQ-04/06/07 spec deltas needed.
- `claveunica-oidc`: Callback flow changes — backend sets cookie in 302 redirect, removing tokens from URL. CU-05/06/07 spec deltas needed.

## Approach

Split into 3 chained PRs (auto-chain):

1. **Backend cookie support** (~400 lines): Add `JwtBearerEvents.OnMessageReceived` for dual auth, CORS `AllowCredentials()`, set/clear/refresh cookie on all auth endpoints, CSRF middleware. ClaveÚnica callback sets cookie server-side.
2. **Frontend cookie consumption** (~350 lines): Remove Bearer injection, `localStorage` token storage, 401 refresh queue. Add `/me` on mount for session restore. Simplify LoginPage and ClaveUnicaCallbackPage.
3. **Spec & test finalization** (~200 lines): Update spec deltas for both capabilities. All tests pass, legacy localStorage mocks removed.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `Api/Program.cs` | Modified | JWT events + CORS with credentials |
| `Api/Controllers/AuthController.cs` | Modified | Cookie set/clear on login/refresh/logout/MFA |
| `Api/Controllers/ClaveUnicaController.cs` | Modified | Cookie in callback redirect |
| `Api/Middleware/` | New | CSRF header validation |
| `ui/src/lib/http.ts` | Modified | Remove Bearer, rework refresh |
| `ui/src/contexts/AuthContext.tsx` | Modified | Remove token state, add /me on mount |
| `ui/src/pages/LoginPage.tsx` | Modified | Remove token handling |
| `ui/src/pages/portal/ClaveUnicaCallbackPage.tsx` | Modified | Remove token parsing |
| `openspec/specs/user-authentication/spec.md` | Modified | Cookie flow delta |
| `openspec/specs/claveunica-oidc/spec.md` | Modified | Callback flow delta |
| Tests (x18 files) | Modified | Rewrite for cookie auth |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| CSRF via cookie auth | Medium | SameSite=Strict + `X-CSRF-TOKEN` header validation on mutating endpoints |
| `AllowCredentials()` + `AllowAnyOrigin()` incompatibility | High | Switch to explicit origins only (dev: localhost:5173, prod: real domain) |
| ClaveÚnica OIDC redirect chain breaks cookie setting | Medium | Use SameSite=Lax for callback URL; test with real ClaveÚnica sandbox |
| Session flash on page reload (unauthenticated until /me resolves) | Medium | Show global loading state; keep `user` in localStorage for immediate avatar/name render |
| All tests depend on localStorage — rewrite risk | High | Refactor `setupAuthInStorage()` to mock HTTP responses; add integration tests with cookie |

## Rollback Plan

1. Keep dual auth (cookie + Bearer) throughout migration — no cutover
2. Revert any PR by: restoring `Program.cs` CORS config, removing cookie middleware, reverting frontend http.ts interceptor
3. Old `localStorage` tokens remain valid — no logged-out sessions during rollback
4. Rollback = reverse merge of the offending PR; no data migration needed

## Dependencies

- CORS config must be updated before frontend changes ship
- ClaveÚnica test sandbox access for callback flow verification

## Success Criteria

- [ ] No `accessToken` or `refreshToken` stored in `localStorage` after login
- [ ] All auth endpoints set `Set-Cookie: access_token; HttpOnly; Secure; SameSite=Strict`
- [ ] Frontend makes API calls without `Authorization: Bearer` header
- [ ] Session persists across page reload (via /me endpoint)
- [ ] ClaveÚnica redirect URL contains no token query params
- [ ] All existing auth tests pass with cookie-based setup
- [ ] CSRF header validation rejects requests from forged origins
