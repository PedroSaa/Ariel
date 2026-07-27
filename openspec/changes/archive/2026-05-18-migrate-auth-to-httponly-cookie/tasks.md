# Tasks: Migrate Auth to HttpOnly Cookie

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~950 (3 slices) |
| 400-line budget risk | Medium |
| Chained PRs recommended | Yes |
| Suggested split | PR 1: Backend → PR 2: Frontend → PR 3: Finalization |
| Delivery strategy | auto-chain |
| Chain strategy | stacked-to-main |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: stacked-to-main
400-line budget risk: Medium

### Suggested Work Units

| # | Goal | PR | Base | Tests included |
|---|------|----|------|---------------|
| 1 | Backend cookie + CSRF | PR 1 → main | main | CookieAuthHelper unit, CSRF middleware, AuthController integration, ClaveUnica integration |
| 2 | Frontend cookie consumption | PR 2 → main | main | http.ts interceptor, AuthContext, LoginPage, ClaveUnicaCallbackPage |
| 3 | Spec + test finalization | PR 3 → main | main | Legacy mock cleanup, all suites green |

## Slice 1: Backend Cookie Support (~400 lines)

### Phase 1: Foundation

- [x] 1.1 RED: Unit test `CookieAuthHelper` — verify HttpOnly, Secure, SameSite, Path
- [x] 1.2 GREEN: Create `api/DocFlow.Api/Helpers/CookieAuthHelper.cs`
- [x] 1.3 RED: Integration test — CORS + AllowCredentials + explicit origins
- [x] 1.4 GREEN: Modify `Program.cs` — AllowCredentials, JwtBearerEvents.OnMessageReceived (cookie→Bearer fallback)
- [x] 1.5 RED: Integration test — CSRF middleware rejects non-GET without X-Requested-With
- [x] 1.6 GREEN: Create `api/DocFlow.Api/Middleware/CsrfProtectionMiddleware.cs`
- [x] 1.7 RED: Integration test — Login sets cookie, MFA challenge skips, Refresh rotates, Logout clears
- [x] 1.8 GREEN: Modify `AuthController.cs` — call CookieAuthHelper on all auth endpoints
- [x] 1.9 RED: Integration test — ClaveÚnica callback sets cookie, no query token params
- [x] 1.10 GREEN: Modify `ClaveUnicaController.cs` — set cookie before 302, remove token params from URL

## Slice 2: Frontend Cookie Consumption (~350 lines)

### Phase 2: Core Implementation

- [x] 2.1 RED: Unit test — http.ts omits Bearer, no localStorage reads
- [x] 2.2 GREEN: Modify `ui/src/lib/http.ts` — remove Bearer interceptor, simplify refresh flow
- [x] 2.3 RED: Unit test — AuthContext calls /me on mount, derives state from cookie
- [x] 2.4 GREEN: Modify `ui/src/contexts/AuthContext.tsx` — drop token state, add /me on mount
- [x] 2.5 GREEN: Modify `ui/src/pages/LoginPage.tsx` — remove token handling, wait for /me
- [x] 2.6 RED: Unit test — ClaveUnicaCallbackPage calls /me, no token parsing
- [x] 2.7 GREEN: Replace `ui/src/pages/portal/ClaveUnicaCallbackPage.tsx` — /me on mount, error on 401

## Slice 3: Spec & Test Finalization (~150 lines)

### Phase 3: Integration & Cleanup

- [x] 3.1 MERGE: user-authentication spec delta → `openspec/specs/user-authentication/spec.md`
- [x] 3.2 MERGE: claveunica-oidc spec delta → `openspec/specs/claveunica-oidc/spec.md`
- [x] 3.3 CLEAN: Remove legacy localStorage mocks from test utilities
- [x] 3.4 VERIFY: All backend integration tests pass (Set-Cookie assertions, dual auth) — 787/787 passing
- [x] 3.5 VERIFY: All frontend unit tests pass (no localStorage mocks, /me on mount) — 67/67 passing in auth files, 7 pre-existing failures in admin/pages (unrelated)
- [ ] 3.6 VERIFY: All E2E tests pass — login, reload, ClaveÚnica callback (requires running E2E suite)

## Rollback Boundaries

- **Stacked-to-main**: each PR merges to `main`. Rollback = revert merge.
- **Dual auth active throughout**: backend accepts Bearer fallback in all slices — old frontend never breaks.
- **Slice 1 revert**: backend drops cookie support, Bearer still works. Frontend unaffected.
- **Slice 2 revert**: frontend goes back to Bearer injection. Backend still sends tokens in body. Safe.
- **Slice 3 revert**: spec deltas only. No functional impact.
- **No localStorage token loss**: old tokens remain valid — no logged-out sessions during rollback.
- **Full revert** (all 3): reverse merge order (3 → 2 → 1). No data migration.
