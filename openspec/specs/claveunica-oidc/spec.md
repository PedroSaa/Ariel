# claveunica-oidc Specification

## Purpose

OIDC integration with Chile's ClaveÚnica single sign-on — allow citizens to log in using their government credentials. MVP is a contract + stub; real OAuth2 token exchange is deferred.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| CU-01 | IClaveUnicaService interface | Defines IsConfigured, CreateStart(returnUrl), CompleteCallback(code, state). Service is in Application.Integraciones namespace. Start generates anti-forgery state token with 10min cache expiry. Callback validates state, extracts returnUrl. | 1. Configured → CreateStart returns redirectUrl 2. Not configured → returns success=false with message 3. Valid callback → returns returnUrl 4. Invalid/expired state → error |
| CU-02 | ClaveUnicaService | Reads ClaveUnica:AuthorizeUrl, TokenUrl, ClientId, ClientSecret, RedirectUri from IConfiguration. Generates 16-byte random state. Validates state from cache on callback. Performs real OIDC authorization code exchange: POST to token endpoint with code+client_id+client_secret+redirect_uri, validates id_token via JWKS, extracts user claims (RUT, nombre, email). Feature-flagged via ClaveUnica:Enabled. | 1. Constructor reads config 2. CreateStart builds authorize URL with query params 3. CompleteCallback validates state from IMemoryCache 4. Real OIDC token exchange with JWKS validation 5. Invalid id_token rejected |
| CU-03 | Auth endpoints | GET /api/auth/claveunica — redirect to ClaveÚnica. GET /api/auth/claveunica/callback — handle OIDC callback, resolve/create user by RUT. Both return ClaveUnicaStartResult / ClaveUnicaCallbackResult. | 1. Redirect flow 2. Callback with real user resolution |
| CU-04 | Stub mode | When ClaveUnica is not configured, CreateStart returns success=false. The callback endpoint gracefully handles missing configuration. | 1. Unconfigured → redirect to login page with notice |

## ADDED Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| CU-05 | ClaveUnicaController | Direct DI (IClaveUnicaService, IJwtProvider, IUsuarioRepository). Two unauthenticated endpoints. Start: configured → 302 redirect; unconfigured → 200 JSON error. Callback: validates code+state, resolves/creates user by RUT via IUsuarioRepository.GetByRutAsync, issues real JWT, sets `access_token` HttpOnly cookie on response, then 302 redirects to frontend callback page WITHOUT tokens in URL. Tokens MUST NOT appear in query parameters. | 1. Start configured → 302 2. Start unconfigured → 200 JSON 3. Callback valid → 302 with cookie, NO tokens in URL 4. Callback invalid state → 400 5. Callback missing code → 400 |
| CU-06 | Demo session flow | On valid callback, IJwtProvider.GenerateTokens for demo user. Demo user: ClaveUnica:DemoUserId config, else first user with RolUsuario.Receptor. Backend sets `access_token` HttpOnly cookie on response. 302 to `/portal/claveunica/callback?returnUrl` (no accessToken/refreshToken query params). | 1. DemoUserId set → lookup by GUID; cookie set; redirect has no token params 2. Fallback → first Receptor; cookie set; redirect has no token params |
| CU-07 | Frontend callback page | Route `/portal/claveunica/callback`. On mount, calls `GET /api/auth/me` to retrieve authenticated user (cookie was set by backend). Redirects to returnUrl or `/portal`. Shows error if `/me` returns 401. | 1. Cookie set, /me succeeds → 200 + user data; redirect to returnUrl or /portal 2. Cookie missing, /me fails → 401; error message displayed |
| CU-08 | Fix PortalAccesoPage URL | START_ENDPOINT changes from /api/portal/auth/claveunica/start to /api/auth/claveunica. | 1. Button href updated 2. Test verifies new URL |
| CU-09 | Controller tests | xUnit + Moq MockBehavior.Strict. Mocks: IClaveUnicaService, IJwtProvider, IUsuarioRepository. Tests MUST verify that the callback response includes a `Set-Cookie` header and that tokens are NOT present in the redirect URL. | 5 scenarios (start, callback, error states) |
| CU-10 | Frontend callback tests | vitest + testing-library. Mock AuthContext and http client. Render ClaveUnicaCallbackPage. Test that /me is called on mount and that token query params are NOT read. | 2 scenarios (/me returns user → redirect; /me returns 401 → error displayed) |
| CU-11 | User Resolution from Government Data | Maps ClaveÚnica id_token claims to Usuario fields: RUT from `RUT_UNICO`, nombre from `name`, email from `email`. RUT value normalized (dots and dash removed, uppercase). | 1. Claim mapping from id_token |

## Scenarios Detail

### CU-05: Start configured → 302 redirect
- GIVEN ClaveÚnica is configured (ClaveUnica:AuthorizeUrl, ClientId, RedirectUri set)
- WHEN GET /api/auth/claveunica?returnUrl=/portal
- THEN IClaveUnicaService.CreateStart returns Success=true with RedirectUrl
- AND controller returns 302 RedirectResult to ClaveÚnica authorize URL

### CU-05: Start unconfigured → 200 JSON
- GIVEN ClaveÚnica is NOT configured
- WHEN GET /api/auth/claveunica?returnUrl=/portal
- THEN IClaveUnicaService.CreateStart returns Success=false
- AND controller returns 200 OK with `{ success: false, message }`

### CU-05: Callback valid → 302 with cookie, no URL tokens
- GIVEN valid code and state parameters
- WHEN GET /api/auth/claveunica/callback?code=xxx&state=yyy
- THEN IClaveUnicaService.CompleteCallback validates state from cache
- AND controller resolves/creates user by RUT via IUsuarioRepository.GetByRutAsync (or creates new Usuario with Rol=Receptor)
- AND IJwtProvider.GenerateTokens returns access+refresh token
- AND controller sets `access_token` HttpOnly cookie on the response
- AND controller returns 302 to /portal/claveunica/callback with only returnUrl in query (NO accessToken/refreshToken params)

### CU-05: Callback invalid state → 400
- GIVEN an invalid or expired state parameter
- WHEN CompleteCallback returns Success=false
- THEN controller returns 400 BadRequest

### CU-05: Callback missing code → 400
- GIVEN code is null or empty
- WHEN controller receives the request
- THEN controller returns 400 BadRequest

### CU-07: Cookie set, /me succeeds → redirect
- GIVEN backend set the access_token cookie (valid session)
- WHEN ClaveUnicaCallbackPage mounts
- THEN it calls GET /api/auth/me
- AND on 200 with user data, redirects to returnUrl (or /portal if missing)

### CU-07: Cookie missing, /me fails → error displayed
- GIVEN no cookie or expired session
- WHEN ClaveUnicaCallbackPage mounts
- THEN it calls GET /api/auth/me
- AND on 401, displays an error message
- AND does NOT redirect

### CU-08: URL corrected
- GIVEN PortalAccesoPage renders
- THEN the "Ingresar con ClaveÚnica" link href MUST be /api/auth/claveunica?returnUrl=...
- AND MUST NOT be /api/portal/auth/claveunica/start?returnUrl=...

### CU-11: Claim mapping from id_token
- GIVEN id_token with `{ RUT_UNICO: "12.345.678-9", name: "Juan Perez", email: "j@perez.cl" }`
- WHEN claims are processed
- THEN RUT is stored as `123456789`, nombre as `Juan Perez`, email as `j@perez.cl`

## Entities
None (no database persistence)

## Enums
None

## Status
✅ Spec complete — Service implements real OIDC token exchange with JWKS validation. Controller resolves users by RUT. Feature-flagged via ClaveUnica:Enabled.
