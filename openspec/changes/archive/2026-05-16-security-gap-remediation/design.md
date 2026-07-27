# Design: Security Gap Remediation

## Technical Approach

Seven independent corrections grouped into 3 phases by risk. Phase 1 (G3/G4/G6/G7) is low-risk DTO/event wiring. Phase 2 (G5/G1) propagates real IP and ClaveÚnica MFA handoff. Phase 3 (G2) adds `[RequireMfa]` enforcement via JWT claims. Every fix is independently reversible — no schema changes, no migrations.

---

## Architecture Decisions

| Decision | Options | Tradeoff | Choice |
|---|---|---|---|
| MFA enforcement mechanism | **Claim-based** vs DB lookup | Claim = 0 extra I/O at enforcement time; DB = accurate but adds latency per request. Claim loses precision on refresh — `RefreshTokenCommandHandler` checks `usuario.MfaEnabled` once (already in-memory after DB read), no extra round-trip. | **Claim-based** — `mfa_completed` claim in JWT. `GenerateTokens(Usuario, bool mfaCompleted = false)` |
| IP propagation to Application | **Extend `ICurrentUser`** vs new `IRequestIpService` | `ICurrentUser` already carries request-scoped context (UserId, Email, Rol). Adding `IpAddress` keeps abstraction count low. New service = cleaner SRP but more wiring. | **Extend `ICurrentUser`** — add `string? IpAddress`. `CurrentUserService` resolves from `HttpContext.Connection.RemoteIpAddress` |
| ClaveÚnica MFA handoff | **Reuse MFA token flow** vs custom redirect | Existing `GenerateMfaToken` + frontend already handles `requiresMfa=true` for password login. Reusing means zero new UI patterns. | **Reuse existing MFA token** — same contract as `POST /api/auth/login` MFA response |
| `UsuarioBloqueadoEvent` extensibility | **Add `Origen` field** vs new event type | New field is additive (existing consumers handle it or ignore). New type doubles maintenance. | **Add `string Origen`** to existing record. Login publishes `"auto"`, BloquearHandler publishes `"manual"` |

---

## Data Flow

### ClaveÚnica callback with MFA
```
GET /callback → exchange code → GetByRutAsync
  ├─ MfaEnabled=false → GenerateTokens → 302 with access+refresh tokens
  └─ MfaEnabled=true  → GenerateMfaToken → 302 with requiresMfa=true + mfaToken
Both paths: publish UsuarioAutenticadoEvent(ip, metodo="claveunica")
```

### IP propagation chain
```
HttpContext.Connection.RemoteIpAddress
  → CurrentUserService.IpAddress  (Infrastructure)
    → ICurrentUser.IpAddress       (Application interface)
      → LoginCommandHandler        (publishes event with real IP)
      → LogoutCommandHandler       (publishes SesionCerrada with real IP)
      → ClaveUnicaController       (direct from HttpContext in Api layer)
```

---

## File Changes

### Phase 1 — Correcciones aisladas (G3/G4/G6/G7)

| File | Action | What |
|---|---|---|
| `Domain/DomainEvents/UsuarioBloqueadoEvent.cs` | Modify | Add `string Origen` field |
| `Domain/DomainEvents/PasswordCambiadoEvent.cs` | **Create** | `record(Guid UsuarioId, string IniciadoPor, Guid? AdminId) : INotification` |
| `Application/Admin/Usuarios/Commands/BloquearUsuario/BloquearUsuarioCommand.cs` | Modify | Inject `IMediator`, publish `UsuarioBloqueadoEvent` with `origen="manual"` |
| `Application/Auth/Commands/Login/LoginCommand.cs` | Modify | Update event to `new UsuarioBloqueadoEvent(..., "auto")` |
| `Application/Auth/Commands/ChangePassword/ChangePasswordCommandHandler.cs` | Modify | Inject `IMediator`, publish `PasswordCambiadoEvent(iniciadoPor="usuario")` |
| `Application/Admin/Usuarios/Commands/ResetPasswordUsuario/ResetPasswordUsuarioCommand.cs` | Modify | Inject `IMediator`, publish `PasswordCambiadoEvent(iniciadoPor="admin")` |
| `Application/Auth/EventHandlers/PasswordCambiadoHandler.cs` | **Create** | `INotificationHandler<PasswordCambiadoEvent>` → write auditoria |
| `Application/Auth/EventHandlers/UsuarioBloqueadoHandler.cs` | Modify | Include `origen` in Detalle string |
| `Application/Auth/Commands/Mfa/EnableMfaCommand.cs` | Modify | **Remove** `_mediator.Publish(MFAActivadoEvent)` — keep only in VerifyMfa |
| `Api/Controllers/AdminUsuariosController.cs` | Modify | Add `string? Rut` to `CrearUsuarioRequest`, pass to `CrearUsuarioCommand` |

### Phase 2 — Seguridad producción (G5/G1)

| File | Action | What |
|---|---|---|
| `Application/Common/Interfaces/ICurrentUser.cs` | Modify | Add `string? IpAddress { get; }` |
| `Infrastructure/Services/CurrentUserService.cs` | Modify | Implement `IpAddress` → `HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"` |
| `Application/Auth/Commands/Login/LoginCommand.cs` | Modify | Inject `ICurrentUser`, use `_currentUser.IpAddress ?? "unknown"` in events |
| `Application/Auth/Commands/Login/LoginMfaCommand.cs` | Modify | Inject `ICurrentUser`, use real IP in UsuarioAutenticadoEvent |
| `Application/Auth/Commands/Logout/LogoutCommand.cs` | Modify | Inject `ICurrentUser`, use real IP in SesionCerradaEvent (remove try/catch) |
| `Api/Controllers/ClaveUnicaController.cs` | Modify | Inject `IMediator` + `IHttpContextAccessor`. Branch on `MfaEnabled`. Emit `UsuarioAutenticadoEvent` with real IP both paths |

### Phase 3 — Enforce MFA (G2)

| File | Action | What |
|---|---|---|
| `Domain/Interfaces/IJwtProvider.cs` | Modify | `GenerateTokens(Usuario, bool mfaCompleted = false)` |
| `Infrastructure/Auth/JwtProvider.cs` | Modify | Add claim `"mfa_completed"`: `mfaCompleted ? "true" : "false"` |
| `Api/Filters/RequireMfaAttribute.cs` | **Create** | `: AuthorizeAttribute`, checks `"mfa_completed"` claim == `"true"`, returns `403 { error: "MFARequired" }` |
| `Application/Auth/Commands/Login/LoginMfaCommand.cs` | Modify | Call `_jwtProvider.GenerateTokens(usuario, mfaCompleted: true)` |
| `Application/Auth/Commands/RefreshToken/RefreshTokenCommand.cs` | Modify | Call `_jwtProvider.GenerateTokens(usuario, mfaCompleted: usuario.MfaEnabled)` |
| `Api/Controllers/AdminUsuariosController.cs` | Modify | Add `[RequireMfa]` attribute |

---

## Interfaces / Contracts

### New event record
```csharp
// Domain/DomainEvents/PasswordCambiadoEvent.cs
public record PasswordCambiadoEvent(
    Guid UsuarioId,
    string IniciadoPor,   // "usuario" | "admin"
    Guid? AdminId         // null when user self-changes
) : INotification;
```

### Extended event record
```csharp
// Domain/DomainEvents/UsuarioBloqueadoEvent.cs  (modified)
public record UsuarioBloqueadoEvent(
    Guid UsuarioId,
    int DuracionMinutos,
    int IntentosFallidos,
    string Origen          // "auto" | "manual" — ADDED
) : INotification;
```

### JWT claim addition
```csharp
// In JwtProvider.GenerateTokens, appended to claims[]
new Claim("mfa_completed", mfaCompleted ? "true" : "false")
```

### RequireMfaAttribute contract
```
[RequireMfa] on controller/action
  → checks HttpContext.User.HasClaim("mfa_completed", "true")
  → fail: 403 JSON { error: "MFARequired" }
```

---

## Testing Strategy

| Layer | What | Approach |
|---|---|---|
| Unit | G3 — Bloquear publishes event with origen="manual" | Mock `IMediator` on handler, verify `UsuarioBloqueadoEvent` with `Origen == "manual"` |
| Unit | G6 — PasswordCambiadoEvent on change/reset | Mock `IMediator`, verify event published with correct `IniciadoPor` |
| Unit | G7 — EnableMfa no longer emits event | Verify `IMediator.Publish` is NOT called for `MFAActivadoEvent` |
| Unit | G2 — RequireMfaAttribute rejects missing claim | Test attribute directly with `DefaultHttpContext` + mocked `ClaimsPrincipal` |
| Unit | G2 — mfa_completed claim in JWT | Unit test `JwtProvider.GenerateTokens` with `mfaCompleted: true/false`, decode token and assert claim |
| Unit | G5 — IP resolution from CurrentUserService | Mock `IHttpContextAccessor` with `RemoteIpAddress` set, verify `IpAddress` returns correct value |
| Integration | G1 — ClaveÚnica callback MFA flow | `WebApplicationFactory` test: callback with `MfaEnabled=true` user → verify 302 contains mfaToken (no JWT) |
| Integration | G4 — Create user with rut | `WebApplicationFactory` test: POST with rut → verify 201 + user has rut |
| Unit | G3 — BloqueadoHandler includes origen in Detalle | Verify audit detail string contains `origen` |

---

## Review Workload / Slicing

**Forecast**: ~380-450 changed lines across 20 files.

**Decision needed before apply**: Yes
**Chained PRs recommended**: Yes — slice by phase (3 PRs)
**400-line budget risk**: Medium (Phase 1 + Phase 2 combined exceed 300)

**Recommended PR slices**:
1. **PR #1**: Phase 1 — `origen` on BloqueadoEvent, `PasswordCambiadoEvent`, `Rut` in CrearUsuarioRequest, remove duplicate MFA event (~100 lines)
2. **PR #2**: Phase 2 — `ICurrentUser.IpAddress`, IP propagation across handlers, ClaveÚnica MFA branching (~150 lines)
3. **PR #3**: Phase 3 — `RequireMfaAttribute`, `mfa_completed` claim in JWT, attribute on admin controllers (~130 lines)

Each slice is independently verifiable, has its own tests, and has autonomous scope.

---

## Open Questions

- [ ] Which admin controllers beyond `AdminUsuariosController` should get `[RequireMfa]`? Proposal says "admin controllers" — all under `/api/admin`?
- [ ] `ResetPasswordUsuarioCommandHandler` already writes a direct audit entry. Should this be replaced by the event handler, or exist alongside it? Spec says both should emit `PasswordCambiadoEvent`.
- [ ] ClaveÚnica callback for MFA: the `mfaToken` needs a `returnUrl` preserved. The spec says "302 a /portal/claveunica/callback con requiresMfa=true y mfaToken" — does the existing frontend `/portal/claveunica/callback` already handle this param?
