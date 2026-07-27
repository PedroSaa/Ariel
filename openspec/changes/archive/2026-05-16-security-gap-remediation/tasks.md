# Tasks: Security Gap Remediation

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~380–450 across 20 files |
| 400-line budget risk | Medium |
| Chained PRs recommended | Yes |
| Suggested split | PR 1 (Phase 1) → PR 2 (Phase 2) → PR 3 (Phase 3) |
| Delivery strategy | ask-on-risk |
| Chain strategy | pending |

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: pending
400-line budget risk: Medium

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | DTO/event corrections (G3/G4/G6/G7) | PR 1 | base=main; ~100 lines |
| 2 | Real IP propagation + ClaveÚnica MFA (G5/G1) | PR 2 | base=main; ~150 lines |
| 3 | Claim-based MFA enforcement (G2) | PR 3 | base=main; ~130 lines |

## Phase 1: Correcciones aisladas (G3/G4/G6/G7)

- [x] 1.1 `DocFlow.Domain/DomainEvents/UsuarioBloqueadoEvent.cs` — add `string Origen` field
- [x] 1.2 `DocFlow.Domain/DomainEvents/PasswordCambiadoEvent.cs` — create `record(Guid UsuarioId, string IniciadoPor, Guid? AdminId) : INotification`
- [x] 1.3 `DocFlow.Application/Admin/Usuarios/Commands/BloquearUsuario/BloquearUsuarioCommand.cs` — inject IMediator, publish `UsuarioBloqueadoEvent(..., origen: "manual")`
- [x] 1.4 `DocFlow.Application/Auth/Commands/Login/LoginCommand.cs` — update publish with `origen: "auto"`
- [x] 1.5 `DocFlow.Application/Auth/Commands/ChangePassword/ChangePasswordCommandHandler.cs` — inject IMediator, publish `PasswordCambiadoEvent(iniciadoPor: "usuario")`
- [x] 1.6 `DocFlow.Application/Admin/Usuarios/Commands/ResetPasswordUsuario/ResetPasswordUsuarioCommand.cs` — inject IMediator, publish `PasswordCambiadoEvent(iniciadoPor: "admin")`
- [x] 1.7 `DocFlow.Application/Auth/EventHandlers/PasswordCambiadoHandler.cs` — create handler → write `RegistroAuditoria` entry
- [x] 1.8 `DocFlow.Application/Auth/EventHandlers/UsuarioBloqueadoHandler.cs` — include `origen` in Detalle string
- [x] 1.9 `DocFlow.Application/Auth/Commands/Mfa/EnableMfaCommand.cs` — remove `_mediator.Publish(MFAActivadoEvent)`
- [x] 1.10 `DocFlow.Api/Controllers/AdminUsuariosController.cs` — add `string? Rut` to `CrearUsuarioRequest` record
- [x] 1.11 Tests: BloquearEvent origen, PasswordCambiadoEvent, EnableMfa no-emit, CreateUser rut, BloqueadoHandler Detalle

## Phase 2: Seguridad producción (G5/G1)

- [x] 2.1 `DocFlow.Application/Common/Interfaces/ICurrentUser.cs` — add `string? IpAddress { get; }`
- [x] 2.2 `DocFlow.Infrastructure/Services/CurrentUserService.cs` — implement IpAddress from `HttpContext.Connection.RemoteIpAddress`
- [x] 2.3 `DocFlow.Application/Auth/Commands/Login/LoginCommand.cs` — inject ICurrentUser, use real IP in UsuarioAutenticadoEvent
- [x] 2.4 `DocFlow.Application/Auth/Commands/Login/LoginMfaCommand.cs` — inject ICurrentUser, use real IP
- [x] 2.5 `DocFlow.Application/Auth/Commands/Logout/LogoutCommand.cs` — inject ICurrentUser, use real IP in SesionCerradaEvent; remove try/catch
- [x] 2.6 `DocFlow.Api/Controllers/ClaveUnicaController.cs` — inject IMediator + IHttpContextAccessor; branch on MfaEnabled; emit UsuarioAutenticadoEvent with IP both paths
- [x] 2.7 Tests: ICurrentUser IP unit test, ClaveUnica callback MFA flow integration test

## Phase 3: Enforce MFA arquitectónico (G2)

- [x] 3.1 `DocFlow.Domain/Interfaces/IJwtProvider.cs` — add `bool mfaCompleted = false` param to `GenerateTokens`
- [x] 3.2 `DocFlow.Infrastructure/Auth/JwtProvider.cs` — add claim `"mfa_completed"`: `mfaCompleted ? "true" : "false"`
- [x] 3.3 `DocFlow.Api/Filters/RequireMfaAttribute.cs` — create `: AuthorizeAttribute` checking claim → 403 `{ error: "MFARequired" }`
- [x] 3.4 `DocFlow.Application/Auth/Commands/Login/LoginMfaCommand.cs` — call `GenerateTokens(usuario, mfaCompleted: true)`
- [x] 3.5 `DocFlow.Application/Auth/Commands/RefreshToken/RefreshTokenCommand.cs` — call `GenerateTokens(usuario, mfaCompleted: usuario.MfaEnabled)`
- [x] 3.6 `DocFlow.Api/Controllers/AdminUsuariosController.cs` — add `[RequireMfa]` attribute on controller/actions
- [x] 3.7 Tests: RequireMfaAttribute claim check (4 tests), JwtProvider claim generation (4 tests), LoginMfa mfaCompleted:true (1 test), RefreshToken MFA propagation (2 tests), AdminUsuarios RequireMfa attribute (1 test) = 12 new tests
