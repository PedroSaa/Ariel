# Delta for ClaveÚnica OIDC

## MODIFIED Requirements

### Requirement: ClaveUnicaService (CU-02)

`ClaveUnicaService` SHALL perform a real OIDC authorization code exchange. On callback, it SHALL POST to the ClaveÚnica token endpoint with `{ code, client_id, client_secret, redirect_uri, grant_type=authorization_code }`, validate the id_token via JWKS, and extract user identity (RUT, nombre, email) from the token claims. The service SHALL be feature-flagged via `ClaveUnica:Enabled`.
(Previously: stub mode — no real HTTP token exchange, no JWKS validation)

#### Scenario: Real OIDC token exchange
- GIVEN ClaveUnica:Enabled=true, all config properties set
- WHEN `CompleteCallback(code, state)` is called with valid code
- THEN service POSTs to ClaveUnica token endpoint, validates id_token JWKS, returns user claims (RUT, nombre, email)

#### Scenario: Invalid id_token rejected
- GIVEN a tampered or expired id_token
- WHEN token validation fails
- THEN service returns success=false with authentication error

### Requirement: Auth endpoints (CU-03/CU-05)

`GET /api/auth/claveunica/callback` SHALL resolve the authenticated user from ClaveUnica claims. On success, it SHALL create or match the Usuario by RUT via `IUsuarioRepository.GetByRutAsync`, issue JWT tokens via `IJwtProvider`, and 302-redirect to the frontend callback page.
(Previously: returned demo JWT for hardcoded demo user)

#### Scenario: First-time ClaveÚnica login creates user
- GIVEN no existing user with the RUT from ClaveUnica claims
- WHEN callback completes successfully
- THEN a new Usuario is created with Rol=Receptor, datos from claims, and 302 redirect with tokens

#### Scenario: Returning user matched by RUT
- GIVEN existing user with matching RUT
- WHEN callback completes successfully
- THEN existing Usuario is updated (nombre, email from claims), JWT tokens issued, 302 redirect

## ADDED Requirements

### Requirement: User Resolution from Government Data (CU-11)

The system MUST map ClaveÚnica id_token claims to Usuario fields: RUT from `RUT_UNICO`, nombre from `name`, email from `email`. The RUT value SHALL be normalized (dots and dash removed, uppercase).

#### Scenario: Claim mapping
- GIVEN id_token with `{ RUT_UNICO: "12.345.678-9", name: "Juan Perez", email: "j@perez.cl" }`
- WHEN claims are processed
- THEN RUT is stored as `123456789`, nombre as `Juan Perez`, email as `j@perez.cl`
