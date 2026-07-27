# Propuesta: Security Gap Remediation

## Problema

El sistema auth implementado tiene **7 brechas de seguridad** respecto a sus propias specs. Cuatro son críticas: ClaveÚnica emite JWT sin validar MFA, no existe `RequireMfaAttribute`, el bloqueo manual no audita, y la API admin omite `rut` en creación. Las restantes (IP `unknown`, password-change sin evento, duplicación MFA) erosionan la pista de auditoría.

## Por qué ahora / Riesgo producción

- **G1 + G2**: Cualquier usuario con MFA habilitado puede saltarse el segundo factor vía ClaveÚnica, y cualquier admin sin MFA accede a endpoints sensibles. Son puertas abiertas en producción.
- **G3 + G6**: Sin eventos de auditoría, un bloqueo manual o cambio de contraseña es invisible para investigación forense.
- **G5**: IP ficticia (`unknown`) invalida cualquier auditoría de autenticación.

## Objetivos

1. Cerrar las 4 brechas de seguridad críticas (G1, G2, G3, G4)
2. Restaurar integridad de la pista de auditoría (G5, G6, G7)
3. Mantener cada fix independientemente reversible

## No objetivos

- Multi-sesión refresh tokens (1→5) — cambio estructural grande, será cambio separado
- Rediseño frontend MFA — backend-first; UI ClaveÚnica MFA se aborda en fase frontend
- Historial de contraseñas completo — fuera del alcance de esta corrección

## Fases propuestas

| Fase | Items | Esfuerzo | Riesgo | Archivos |
|------|-------|----------|--------|----------|
| **1 — Correcciones aisladas** | G3 (bloqueo evento), G4 (rut DTO), G6 (password event), G7 (MFA duplicado) | ~60-80 líneas | Bajo | 4-5 |
| **2 — Seguridad producción** | G5 (IP real), G1 (ClaveÚnica MFA) | ~120-180 líneas | Medio | 5-6 |
| **3 — Enforce MFA arquitectónico** | G2 (RequireMfaAttribute + claim JWT) | ~150-250 líneas | Medio | 4-6 |

## Capacidades

### Modificadas
- `user-authentication`: enforcement MFA en login (REQ-04), dominio eventos para bloqueo/cambio password (REQ-12), IP real en eventos de auditoría (REQ-12)
- `claveunica-oidc`: validación MFA en callback CU-05
- `totp-mfa`: implementación RequireMfaAttribute (Middleware Enforcement) + limpieza semántica activación duplicada
- `admin-user-management`: exposición `rut` en payload create (REQ-13)

## Enfoque técnico

- **G1**: En `ClaveUnicaController.Callback`, tras resolver usuario, validar `MfaEnabled`. Si true → redirect a frontend con MFA token (flujo existente de login/mfa), no emitir JWT directo.
- **G2**: `RequireMfaAttribute : AuthorizeAttribute` que valida claim `mfa_completed` en JWT (sin round-trip DB). Agregar claim `mfa_completed` en `IJwtProvider` cuando se completa MFA.
- **G3/G6**: Publicar `UsuarioBloqueadoEvent` y nuevo `PasswordCambiadoEvent` vía `IMediator`.
- **G4**: Agregar `string? Rut` a `CrearUsuarioRequest` y pasarlo al command.
- **G5**: Extender `ICurrentUser` con IP remota; `CurrentUserService` la resuelve desde `HttpContext.Connection.RemoteIpAddress`.
- **G7**: Remover publish `MFAActivadoEvent` de `EnableMfaCommandHandler` (solo en `VerifyMfaCommandHandler`).

## Áreas afectadas

| Capa | Impacto | Archivos |
|------|---------|----------|
| Api | Modificado | `ClaveUnicaController.cs`, `AdminUsuariosController.cs` |
| Api | Nuevo | `RequireMfaAttribute.cs` |
| Application | Modificado | `LoginCommandHandler`, `LoginMfaCommandHandler`, `LogoutCommandHandler`, `ChangePasswordHandler`, `EnableMfaCommandHandler`, `BloquearUsuarioCommandHandler` |
| Application | Nuevo | `PasswordCambiadoEvent.cs` (+ handler) |
| Domain | Modificado | `ICurrentUser.cs` (extiende con IP) |
| Domain | Nuevo | `PasswordCambiadoEvent` record |
| Infrastructure | Modificado | `CurrentUserService.cs`, `JwtProvider.cs` |

## Riesgos

| Riesgo | Probabilidad | Mitigación |
|--------|-------------|------------|
| G2 requiere DB call si no se usa claim JWT | Baja | Usar claim `mfa_completed` — 0 DB calls |
| G1 UX decision (ClaveÚnica MFA redirect) | Media | Usar mismo flujo MFA token existente; frontend ya soporta challenge |
| G5 leak HttpContext a Application | Baja | IP resuelta en Infrastructure (`CurrentUserService`); Application solo ve interfaz |

## Rollback

Cada fix es independientemente reversible. Estrategia: desplegar por fase. Si una fase falla, revertir solo esa fase. No hay cambios de esquema ni migraciones.

## Criterios de éxito

- [ ] ClaveÚnica con `MfaEnabled=true` no emite JWT directo — redirige a challenge MFA
- [ ] `[RequireMfa]` en admin controllers rechaza 403 usuarios sin MFA
- [ ] Bloqueo manual escribe `UsuarioBloqueadoEvent` (mismo que auto-bloqueo)
- [ ] `POST /api/admin/usuarios` acepta y persiste `rut`
- [ ] Eventos de login/logout/MFA registran IP real, no `"unknown"`
- [ ] Cambio de password produce evento de auditoría
- [ ] Activación MFA genera un solo evento (no duplicado)
