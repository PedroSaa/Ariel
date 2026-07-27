# Delta para totp-mfa

## ADDED Requirements

### Requirement: RequireMfaAttribute — Claim-based Enforcement (REQ-MFA-01)

El sistema DEBE proveer un `RequireMfaAttribute : AuthorizeAttribute` que valide el claim `mfa_completed` en el JWT del usuario autenticado. Si el claim no existe o es `false`, retorna `403 + { error: "MFARequired" }`. El atributo NO debe hacer round-trip a DB — solo evaluar claims del token.

#### Scenario: Admin sin MFA recibe 403
- GIVEN usuario autenticado con JWT sin claim `mfa_completed`
- WHEN accede a `[RequireMfa]` endpoint
- THEN 403 + `{ error: "MFARequired" }`

#### Scenario: Admin con MFA completo accede
- GIVEN usuario autenticado con JWT que contiene `mfa_completed: true`
- WHEN accede a `[RequireMfa]` endpoint
- THEN 200 OK

### Requirement: Claim `mfa_completed` en JWT (REQ-MFA-02)

`IJwtProvider.GenerateAccessToken` DEBE agregar claim `mfa_completed` solo cuando el usuario completa MFA en la sesión actual (login MFA flow). El claim SHALL ser `false` por defecto.

#### Scenario: Login sin MFA → claim false
- GIVEN usuario con `MfaEnabled=false`
- WHEN `GenerateAccessToken`
- THEN JWT incluye `mfa_completed: false`

#### Scenario: Login MFA exitoso → claim true
- GIVEN usuario completa MFA verify exitosamente
- WHEN `IJwtProvider` genera access token tras `POST /api/auth/login/mfa`
- THEN JWT incluye `mfa_completed: true`

### Requirement: Activación MFA semántica única (REQ-MFA-03)

`MFAActivadoEvent` DEBE publicarse SOLO desde `VerifyMfaCommandHandler` (cuando `MfaEnabled` pasa a `true`). `EnableMfaCommandHandler` NO DEBE publicar `MFAActivadoEvent` — solo almacena el secreto; la activación real ocurre en verify.

#### Scenario: Enable no emite MFAActivado
- GIVEN usuario con `MfaEnabled=false`
- WHEN POST /api/auth/mfa/enable
- THEN `MFAActivado` NO se emite; solo se almacena `MfaSecretKey`

#### Scenario: Verify exitoso emite MFAActivado
- GIVEN usuario con `MfaSecretKey` almacenado
- WHEN POST /api/auth/mfa/verify con código válido
- THEN `MFAActivado` se emite con `accion="activar"`; `MfaEnabled=true`
