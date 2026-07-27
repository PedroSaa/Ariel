# Delta for claveunica-oidc

## MODIFIED Requirements

### Requirement: ClaveUnicaController (CU-05)

Direct DI (IClaveUnicaService, IJwtProvider, IUsuarioRepository). Two unauthenticated endpoints. Start: configured → 302 redirect; unconfigured → 200 JSON error. Callback: validates code+state, resolves/creates user by RUT via IUsuarioRepository.GetByRutAsync, issues real JWT, sets `access_token` HttpOnly cookie on the response, then 302 redirects to frontend callback page WITHOUT tokens in URL. Tokens MUST NOT appear in query parameters.
(Previously: callback issued JWT and 302-redirected to frontend WITH tokens as query params: `?accessToken=...&refreshToken=...`.)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Start configured | ClaveÚnica configured | GET /api/auth/claveunica | 302 to ClaveÚnica authorize URL |
| Start unconfigured | Not configured | GET /api/auth/claveunica | 200 JSON `{ success: false, message }` |
| Callback valid | Valid code + state | GET /api/auth/claveunica/callback | 302 to frontend callback page, Set-Cookie present, NO tokens in redirect URL |
| Callback invalid state | Invalid/expired state | CompleteCallback fails | 400 Bad Request |
| Callback missing code | code is null/empty | Controller receives request | 400 Bad Request |

### Requirement: Demo session flow (CU-06)

On valid callback, IJwtProvider.GenerateTokens for demo user. Demo user: ClaveUnica:DemoUserId config, else first user with RolUsuario.Receptor. Backend sets `access_token` HttpOnly cookie on the response. 302 to `/portal/claveunica/callback?returnUrl` (no accessToken/refreshToken query params).
(Previously: 302 to callback URL WITH `?accessToken&refreshToken&returnUrl` query params.)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| DemoUserId set | Config has DemoUserId | Callback succeeds | Cookie set; redirect URL has no token params |
| Fallback to first Receptor | No DemoUserId | Callback succeeds | Finds first Receptor user; cookie set; redirect has no token params |

### Requirement: Frontend callback page (CU-07)

Route `/portal/claveunica/callback`. On mount, calls `GET /api/auth/me` to retrieve authenticated user (cookie was set by backend). Redirects to returnUrl or `/portal`. Shows error if `/me` returns 401.
(Previously: reads tokens from query params, calls AuthContext.login() with parsed tokens. Replaced entirely by cookie-based session restoration.)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Cookie set, /me succeeds | Backend set cookie, valid session | Page mounts, calls GET /api/auth/me | 200 + user data; redirects to returnUrl or /portal |
| Cookie missing, /me fails | No cookie or expired session | Page mounts, calls GET /api/auth/me | 401; error message displayed |

### Requirement: Controller tests (CU-09)

xUnit + Moq MockBehavior.Strict. Mocks: IClaveUnicaService, IJwtProvider, IUsuarioRepository. Tests MUST verify that the callback response includes a `Set-Cookie` header and that tokens are NOT present in the redirect URL.
(Previously: verified tokens in response body. New: verify cookie header and absence of token query params.)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Callback sets cookie | Valid code+state | Callback succeeds | Response has Set-Cookie header |
| Callback omits URL tokens | Valid code+state | Callback succeeds | Redirect URL has no accessToken/refreshToken params |

### Requirement: Frontend callback tests (CU-10)

vitest + testing-library. Mock AuthContext and http client. Render ClaveUnicaCallbackPage. Test that /me is called on mount and that token query params are NOT read.
(Previously: tested parsing tokens from query params and calling AuthContext.login(). Replaced: test /me call on mount instead.)

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| /me returns user | AuthContext provides user from /me | Page renders | Redirect to returnUrl |
| /me returns 401 | No valid session | Page renders | Error message displayed |
