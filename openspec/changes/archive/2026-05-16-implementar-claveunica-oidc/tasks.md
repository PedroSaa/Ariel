# Tasks: Implementar ClaveÚnica OIDC

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~385 |
| 400-line budget risk | Medium |
| Chained PRs recommended | Yes |
| Suggested split | PR 1: Backend (controller + repo + config + tests) → PR 2: Frontend (page + route + URL fix + tests) |
| Delivery strategy | ask-on-risk |

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: pending
400-line budget risk: Medium

### Suggested Work Units

| Unit | Goal | Likely PR | Base | Notes |
|------|------|-----------|------|-------|
| 1 | Backend repo + config | PR 1 | main | Foundation: interface, impl, appsettings |
| 2 | ClaveUnicaController | PR 1 | main | Controller with demo user resolution |
| 3 | Controller tests | PR 1 | main | 5 scenarios, MockBehavior.Strict |
| 4 | Frontend callback page + route | PR 2 | main | Page, route, URL fix |
| 5 | Frontend callback tests | PR 2 | main | 2 scenarios, vi.mock AuthContext |

## Phase 1: Foundation

- [x] 1.1 Add `GetFirstByRoleAsync(RolUsuario, CancellationToken)` to `IUsuarioRepository` interface
- [x] 1.2 Implement `GetFirstByRoleAsync` in `UsuarioRepository` (first Activo user by role)
- [x] 1.3 Add `ClaveUnica` config section (AuthorizeUrl, ClientId, RedirectUri, DemoUserId, FrontendBaseUrl) to `appsettings.Development.json`
- [x] 1.4 Add same `ClaveUnica` section to `appsettings.json`

## Phase 2: Backend Controller

- [x] 2.1 Create `ClaveUnicaController` ([ApiController, Route("api/auth/claveunica")]): DI for IClaveUnicaService, IJwtProvider, IUsuarioRepository, IConfiguration
- [x] 2.2 Implement Start GET: configured → 302 RedirectResult; unconfigured → 200 Ok({ success: false, message })
- [x] 2.3 Implement Callback GET: missing code → 400; CompleteCallback fails → 400; resolve demo user (DemoUserId GUID → first Receptor), GenerateTokens, 302 to frontend callback with tokens
- [x] 2.4 Add ResolveDemoUserAsync private method: try GetByIdAsync(DemoUserId) else GetFirstByRoleAsync(Receptor)

## Phase 3: Frontend Integration

- [x] 3.1 Create `ClaveUnicaCallbackPage`: read accessToken/refreshToken/returnUrl from query params, decode JWT payload to User, call AuthContext.login(), navigate to returnUrl (or /portal)
- [x] 3.2 Add route `/portal/claveunica/callback` to `routes/index.tsx` (lazy import, Suspense wrapper)
- [x] 3.3 Fix `PortalAccesoPage`: change `START_ENDPOINT` from `/api/portal/auth/claveunica/start` to `/api/auth/claveunica`

## Phase 4: Testing

- [x] 4.1 Write `ClaveUnicaControllerTests` (xUnit + Moq MockBehavior.Strict): 5 scenarios — Start configured → 302, Start unconfigured → 200 JSON, Callback valid → 302 with tokens, Callback invalid state → 400, Callback missing code → 400
- [x] 4.2 Write `ClaveUnicaCallbackPage.test.tsx` (vitest + testing-library, vi.mock AuthContext): tokens present → login() called + navigate, missing tokens → error displayed, login() NOT called
