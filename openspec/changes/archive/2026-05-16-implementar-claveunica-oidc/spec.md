# claveunica-oidc Specification

## Purpose

OIDC integration with Chile's ClaveÚnica single sign-on — allow citizens to log in using their government credentials. MVP is a contract + stub; real OAuth2 token exchange is deferred.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| CU-01 | IClaveUnicaService interface | Defines IsConfigured, CreateStart(returnUrl), CompleteCallback(code, state). Service is in Application.Integraciones namespace. Start generates anti-forgery state token with 10min cache expiry. Callback validates state, extracts returnUrl. | 1. Configured → CreateStart returns redirectUrl 2. Not configured → returns success=false with message 3. Valid callback → returns returnUrl 4. Invalid/expired state → error |
| CU-02 | ClaveUnicaService | Reads ClaveUnica:AuthorizeUrl, ClientId, RedirectUri from IConfiguration. Generates 16-byte random state. Validates state from cache on callback. | 1. Constructor reads config 2. CreateStart builds authorize URL with query params 3. CompleteCallback validates state from IMemoryCache |
| CU-03 | Auth endpoints | GET /api/auth/claveunica — redirect to ClaveÚnica. GET /api/auth/claveunica/callback — handle OIDC callback. Both return ClaveUnicaStartResult / ClaveUnicaCallbackResult. | 1. Redirect flow 2. Callback flow |
| CU-04 | Stub mode | When ClaveUnica is not configured, CreateStart returns success=false. The callback endpoint gracefully handles missing configuration. | 1. Unconfigured → redirect to login page with notice |

## ADDED Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| CU-05 | ClaveUnicaController | Direct DI (IClaveUnicaService, IJwtProvider, IUsuarioRepository). Two unauthenticated endpoints. Start: configured → 302 redirect; unconfigured → 200 JSON error. Callback: validates code+state, issues demo JWT, 302 to frontend. | 1. Start configured → 302 2. Start unconfigured → 200 JSON 3. Callback valid → 302 with tokens 4. Callback invalid state → 400 5. Callback missing code → 400 |
| CU-06 | Demo session flow | On valid callback, IJwtProvider.GenerateTokens for demo user. Demo user: ClaveUnica:DemoUserId config, else first user with RolUsuario.Receptor. 302 to /portal/claveunica/callback?accessToken&refreshToken&returnUrl. | 1. DemoUserId set → lookup by GUID 2. Fallback → first Receptor |
| CU-07 | Frontend callback page | Route /portal/claveunica/callback. Reads tokens from query params. Calls AuthContext.login(). Redirects to returnUrl or /portal. Shows error if tokens missing. | 1. Tokens present → login + redirect 2. Missing tokens → error displayed |
| CU-08 | Fix PortalAccesoPage URL | START_ENDPOINT changes from /api/portal/auth/claveunica/start to /api/auth/claveunica. | 1. Button href updated 2. Test verifies new URL |
| CU-09 | Controller tests | xUnit + Moq MockBehavior.Strict. Mocks: IClaveUnicaService, IJwtProvider, IUsuarioRepository. | 5 scenarios (start, callback, error states) |
| CU-10 | Frontend callback tests | vitest + testing-library. Mock AuthContext. Render ClaveUnicaCallbackPage with query params. | 2 scenarios (token present, missing) |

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

### CU-05: Callback valid → 302 with tokens
- GIVEN valid code and state parameters
- WHEN GET /api/auth/claveunica/callback?code=xxx&state=yyy
- THEN IClaveUnicaService.CompleteCallback validates state from cache
- AND controller resolves demo user (ClaveUnica:DemoUserId or first Receptor)
- AND IJwtProvider.GenerateTokens returns access+refresh token
- AND controller returns 302 to /portal/claveunica/callback with tokens and returnUrl in query

### CU-05: Callback invalid state → 400
- GIVEN an invalid or expired state parameter
- WHEN CompleteCallback returns Success=false
- THEN controller returns 400 BadRequest

### CU-05: Callback missing code → 400
- GIVEN code is null or empty
- WHEN controller receives the request
- THEN controller returns 400 BadRequest

### CU-07: Tokens present → login + redirect
- GIVEN query params include accessToken, refreshToken, returnUrl
- WHEN ClaveUnicaCallbackPage renders
- THEN it calls AuthContext.login() with user, accessToken, refreshToken
- AND navigates to returnUrl (or /portal if missing)

### CU-07: Missing tokens → error displayed
- GIVEN query params are missing accessToken or refreshToken
- WHEN ClaveUnicaCallbackPage renders
- THEN it displays an error message
- AND does NOT call AuthContext.login()

### CU-08: URL corrected
- GIVEN PortalAccesoPage renders
- THEN the "Ingresar con ClaveÚnica" link href MUST be /api/auth/claveunica?returnUrl=...
- AND MUST NOT be /api/portal/auth/claveunica/start?returnUrl=...

## Entities
None (no database persistence)

## Enums
None

## Status
⚠️ Partial — Service implemented, controller endpoints may be incomplete. Token exchange is stub-only (no real JWT/OAuth2 token validation). Real OIDC token exchange deferred.
