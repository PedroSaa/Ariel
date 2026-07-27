# Delta para claveunica-oidc

## MODIFIED Requirements

### Requirement: ClaveUnicaController (CU-05)

Direct DI (IClaveUnicaService, IJwtProvider, IUsuarioRepository). Two unauthenticated endpoints. Start: configured → 302 redirect; unconfigured → 200 JSON error. Callback: validates code+state, resolves/creates user by RUT via `IUsuarioRepository.GetByRutAsync`, checks `MfaEnabled`. If `MfaEnabled=false` → issues JWT tokens and 302 to frontend. If `MfaEnabled=true` → generates MFA challenge token (same flow as `POST /api/auth/login` MFA) and 302 to frontend with `requiresMfa=true` + `mfaToken`, **sin emitir JWT directo**.

(Previously: callback siempre emitía JWT directo, sin validar MfaEnabled)

#### Scenario: Callback válido sin MFA → 302 con tokens
- GIVEN usuario resuelto con `MfaEnabled=false`
- WHEN GET /api/auth/claveunica/callback?code=xxx&state=yyy
- THEN `IJwtProvider.GenerateTokens` retorna access+refresh token
- AND controller retorna 302 a `/portal/claveunica/callback` con tokens y returnUrl

#### Scenario: Callback válido con MFA → 302 con challenge MFA
- GIVEN usuario resuelto con `MfaEnabled=true`
- WHEN GET /api/auth/claveunica/callback?code=xxx&state=yyy
- THEN `IJwtProvider.GenerateMfaToken` retorna mfaToken (sin JWT)
- AND controller retorna 302 a `/portal/claveunica/callback` con `requiresMfa=true` y `mfaToken`

#### Scenario: Callback estado inválido → 400
- GIVEN state inválido o expirado
- WHEN `CompleteCallback` retorna Success=false
- THEN controller retorna 400 BadRequest

#### Scenario: Callback sin code → 400
- GIVEN code es null o vacío
- WHEN controller recibe request
- THEN controller retorna 400 BadRequest

## ADDED Requirements

### Requirement: ClaveÚnica callback emite evento de autenticación (CU-12)

El callback de ClaveÚnica DEBE emitir `UsuarioAutenticado` con `metodo="claveunica"` e IP real tanto en flujo con MFA como sin MFA.

#### Scenario: Callback sin MFA emite evento
- GIVEN callback exitoso con `MfaEnabled=false`
- WHEN se generan tokens
- THEN `UsuarioAutenticado` se emite con `metodo="claveunica"`, `ip` real

#### Scenario: Callback con MFA emite evento
- GIVEN callback exitoso con `MfaEnabled=true`
- WHEN se genera mfaToken
- THEN `UsuarioAutenticado` se emite con `metodo="claveunica"`, `ip` real
