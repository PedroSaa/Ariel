# Exploration: Security Gap Remediation

## 1. Executive Summary

A targeted security audit of the implemented auth/security system against the OpenSpec specs revealed **7 real gaps** in the production code. Of these, **4 are production-critical fixes** (auth bypass, missing MFA enforcement, API contract gap, audit holes), **2 are important but have lower blast radius**, and **1 is a high-effort architectural enhancement** (multi-session refresh tokens) that should be deferred to a separate change.

The recommended change scope is **narrow and corrective**: fix all production-gating issues while deferring the multi-session refresh token redesign. This keeps the change focused, reviewable (~300-400 lines estimated), and safe to ship.

## 2. Gap Analysis

| # | Gap | Severity | Location | Root Cause | Spec Reference |
|---|-----|----------|----------|------------|----------------|
| G1 | **ClaveÚnica callback bypasses MFA** | 🔴 Critical | `ClaveUnicaController.Callback()` (line 43-91) | Callback never checks `usuario.MfaEnabled`; issues full JWT regardless | `user-authentication` REQ-04 (MFA enforcement), `claveunica-oidc` CU-05 |
| G2 | **RequireMfaAttribute / sensitive endpoint MFA enforcement missing** | 🔴 Critical | No file exists — missing entirely | `RequireMfaAttribute` filter was never implemented; no middleware checks MFA for sensitive endpoints | `totp-mfa` spec (Middleware Enforcement requirement) |
| G3 | **Manual admin block does not publish `UsuarioBloqueadoEvent`** | 🟡 High | `BloquearUsuarioCommandHandler` (line 8-21) | Calls `usuario.Bloquear()` but never `_mediator.Publish(new UsuarioBloqueadoEvent(...))`; also omits audit log entry | `user-authentication` REQ-12 |
| G4 | **Missing `rut` in `POST /api/admin/usuarios` request DTO** | 🟡 High | `AdminUsuariosController.cs` line 75, `CrearUsuarioRequest` (line 197-202) | Controller DTO doesn't include `Rut`; command already supports it but controller never passes it | `admin-user-management` REQ-13 ("Create user with rut") |
| G5 | **Auth audit events use `"unknown"` IP** | 🟡 High | `LoginCommand.cs:96`, `LoginMfaCommand.cs:72`, `LogoutCommand.cs:38` | Commands have no access to HTTP context; always hardcode `"unknown"` instead of real request IP | `user-authentication` REQ-12 (scenarios require IP) |
| G6 | **Password-change event/audit missing** | 🟡 Medium | `ChangePasswordCommandHandler.cs` (no events) | Handler has no `IMediator` or `IAuditoriaRepository`; clears refresh tokens silently | `user-authentication` REQ-12 (auth domain events) |
| G7 | **Duplicated MFA activation semantics** | 🟢 Low | `EnableMfaCommandHandler.cs:50` + `VerifyMfaCommandHandler.cs:60` | Both publish `MFAActivadoEvent("activar")` for a single enable→verify flow | `totp-mfa` spec |
| G8 | **Multi-session refresh tokens (1→5 active sessions)** | 🔵 Enhancement | `Usuario.cs:35-40`, `RefreshTokenCommand.cs:48-58` | Single `RefreshTokenHash` field; `SetRefreshToken()` overwrites. Full entity+handler+repo+migration redesign needed | `user-authentication` REQ-06 |

### Detailed Gap Walkthrough

#### G1 — ClaveÚnica MFA Bypass 🔴
- **The problem**: `ClaveUnicaController.Callback` (line 43-91) resolves a user by RUT, checks `if (usuario is null)` → creates or updates, then **immediately** issues JWT tokens and redirects to frontend. There is ZERO MFA awareness in this flow.
- **The consequence**: A user with `MfaEnabled=true` who logs in via ClaveÚnica receives full access tokens WITHOUT completing a second factor. MFA is completely bypassed.
- **The fix**: After user resolution, check `usuario.MfaEnabled`. If true, redirect the user to a ClaveÚnica MFA challenge page (or issue an MFA token in the redirect URL so the frontend can prompt for TOTP). The specific UX approach needs design input.
- **Complexity**: Low-Medium. The logic is contained to one controller method.

#### G2 — RequireMfaAttribute Missing 🔴
- **The problem**: The `totp-mfa` spec (line 58) requires: "The system MUST prevent access to sensitive endpoints (e.g. /api/admin/*) for users with MfaEnabled=false via a RequireMfaAttribute filter." No such attribute, middleware, or filter exists.
- **The consequence**: An administrator who has NOT enabled MFA can access ALL admin endpoints freely. There is no server-side enforcement that admins must use MFA.
- **The context**: The login flow DOES enforce MFA at login for MFA-enabled users (LoginCommand lines 78-85). But there's no post-login enforcement that MFA is even enabled.
- **The fix**: Create `RequireMfaAttribute : AuthorizeAttribute` (or `IAsyncAuthorizationFilter`). It checks either (a) a JWT claim `"mfa_completed"` or (b) reads the user's `MfaEnabled` from `ICurrentUser` (which needs to be extended) and from the database via `IUsuarioRepository`. Approach A (JWT claim) is preferred because it avoids a DB round-trip per request.
  - Requires: adding `"mfa_completed"` claim to JWT when MFA is completed during login
  - Requires: extending `ICurrentUser` with `MfaEnabled` / `MfaCompleted` 
  - Requires: applying `[RequireMfa]` to admin controllers
- **Complexity**: Medium. Multiple touchpoints (JwtProvider, ICurrentUser, new attribute), but each change is small.

#### G3 — Manual Block Audit Gap 🟡
- **The problem**: `BloquearUsuarioCommandHandler` sets `LockedUntil` but:
  1. Does NOT publish `UsuarioBloqueadoEvent` — so no audit entry is written
  2. Does NOT write any direct audit log (contrast with `ActivarUsuarioCommandHandler` and `DesactivarUsuarioCommandHandler` which call `_auditoria.AddAsync`)
- **Compare**: `LoginCommandHandler` (line 64) DOES publish `UsuarioBloqueadoEvent` on auto-block. So auto-blocks are audited, manual blocks are NOT — a dangerous gap for security investigations.
- **The fix**: Inject `IMediator` and publish `UsuarioBloqueadoEvent(usuario.Id, 30, usuario.FailedLoginAttempts)` after `usuario.Bloquear()`.
- **Complexity**: Very Low. One injected dependency, one line of code.

#### G4 — Missing RUT in Create User Request DTO 🟡
- **The problem**: `CrearUsuarioRequest` record (Controller, line 197-202) has fields: `NombreCompleto, Email, Rol, DepartamentoId, Password`. No `Rut` field. The controller's Create method (line 73-86) constructs `CrearUsuarioCommand(...)` without passing Rut.
- **But**: `CrearUsuarioCommand` (Application, line 12-19) ALREADY supports `string? Rut = null`. The mapping from `UsuarioCommand` to `Usuario` (handler, line 83-84) also supports Rut via `usuario.SetRut(cmd.Rut)`.
- **Result**: The API contract is the bottleneck — the command and handler are ready, but the HTTP-level DTO doesn't expose Rut.
- **The fix**: Add `string? Rut` to `CrearUsuarioRequest` record and pass it to the command constructor.
- **Complexity**: Very Low. One field addition, one argument pass.

#### G5 — Unknown IP in Auth Events 🟡
- **The problem**: `LoginCommandHandler` (line 96), `LoginMfaCommandHandler` (line 72), and `LogoutCommandHandler` (line 38) all publish events with `Ip: "unknown"`. The event handler logs this verbatim.
- **The cause**: Commands run in the Application layer which has no access to `HttpContext`. The `ICurrentUser` service doesn't expose the request IP.
- **The fix**: 
  1. Extend `ICurrentUser` (or create `IRequestIpProvider`) with the remote IP
  2. Populate it in `CurrentUserService` from `HttpContext.Connection.RemoteIpAddress`
  3. Inject and use it in the command handlers
- **Alternative**: Use a pipeline behavior (IPipelineBehavior) that enriches all command contexts with IP — cleaner but heavier.
- **Complexity**: Low-Medium. Small changes to 3 command handlers and 2 services/interfaces.

#### G6 — Password Change Audit Gap 🟡
- **The problem**: `ChangePasswordHandler` calls `usuario.SetPassword(...)` and `usuario.ClearRefreshToken()` but writes NO audit entry and publishes NO event.
- **The context**: Password change is a security-sensitive operation. The `user-authentication` spec REQ-12 requires domain events for auth operations, which includes password changes.
- **The fix**: Either publish a new `PasswordCambiadoEvent` (new domain event record) or write a direct audit entry via `IAuditoriaRepository`.
- **Recommended**: New `PasswordCambiadoEvent` for consistency with the domain event pattern.
- **Complexity**: Low. New event record + handler + wiring.

#### G7 — Duplicated MFA Activation Semantics 🟢
- **The problem**: `EnableMfaCommandHandler` publishes `MFAActivadoEvent("activar")` AND `VerifyMfaCommandHandler` also publishes `MFAActivadoEvent("activar")` after TOTP verification. The user goes through both steps, so two "activar" audit events are logged for one MFA activation.
- **The impact**: Minor. Audit log noise. Security investigators see two identical "MFA activado" events.
- **The fix**: Remove the publish from either `EnableMfaCommandHandler` (more logical — actual activation happens on verify) or change its event to `MFAActivadoEvent("iniciado")` or `("provisionado")`.
- **Recommended**: Remove publish from `EnableMfaCommandHandler` since activation only completes after verification.
- **Complexity**: Trivial. Remove one line.

#### G8 — Multi-Session Refresh Tokens (1→5) 🔵
- **The problem**: Current `Usuario` entity stores a single `RefreshTokenHash` + `RefreshTokenExpiry`. `SetRefreshToken()` overwrites the previous. The `RefreshTokenCommandHandler` validates a single hash. This means each new login invalidates the previous session.
- **The spec goal**: Up to 5 active sessions per user.
- **The fix**: Requires:
  - New `RefreshToken` entity (or collection navigation on Usuario)
  - Migration for new table
  - Update `Usuario.SetRefreshToken()` → add to collection
  - Update `Usuario.ClearRefreshToken()` → clear all or specific
  - Update `RefreshTokenCommandHandler` → validate against collection, mark old as consumed
  - Update `LogoutCommandHandler` → clear specific token, not all
  - Update `IJwtProvider` / refresh token generation → add unique token ID
- **Complexity**: High. 8-12 files touched, migration required, rotation logic changes.

## 3. Recommendation: Change Scope

### In Scope — Corrective Fixes

| # | Item | Priority | Effort | Dependencies |
|---|------|----------|--------|-------------|
| G1 | ClaveÚnica MFA bypass fix | P0 | Low-Med | None |
| G2 | RequireMfaAttribute + MFA JWT claim | P0 | Med | JwtProvider, ICurrentUser |
| G3 | Manual block publishes UsuarioBloqueadoEvent | P1 | Very Low | None |
| G4 | Add Rut to CrearUsuarioRequest DTO | P1 | Very Low | None |
| G5 | Real IP in auth events | P1 | Low | ICurrentUser extension |
| G6 | Password change audit event | P1 | Low | New domain event |
| G7 | Fix duplicated MFA activation semantics | P2 | Trivial | None |

### Out of Scope — Deferred

| # | Item | Rationale | When |
|---|------|-----------|------|
| G8 | Multi-session refresh tokens (1→5) | Full entity redesign, migration, rotation logic changes. Too large for a corrective change. | Separate change: `session-concurrency` or similar |
| — | Frontend MFA enforcement UI | The corrective change is backend-first; frontend updates for ClaveÚnica MFA flow should follow in a frontend slice |
| — | Full password-history/enforcement | Beyond the audit event gap; full password history is a separate feature |

## 4. Architectural Touchpoints

```
┌─────────────────────────────────────────────────────────┐
│                   Affected Layers                        │
├──────────┬──────────────────────────────────────────────┤
│ Api      │ ClaveUnicaController, AdminUsuariosController│
│          │ New: RequireMfaAttribute/Filters              │
├──────────┼──────────────────────────────────────────────┤
│ App      │ LoginCommandHandler, LoginMfaCommandHandler, │
│          │ LogoutCommandHandler, ChangePasswordHandler, │
│          │ EnableMfaCommandHandler, BloquearHandler     │
│          │ New: PasswordCambiadoEvent + handler          │
├──────────┼──────────────────────────────────────────────┤
│ Domain   │ New: PasswordCambiadoEvent record            │
│          │ ICurrentUser — extends with IP               │
│          │ IRequestIpProvider — new if split             │
├──────────┼──────────────────────────────────────────────┤
│ Infra    │ CurrentUserService — adds IP resolution      │
│          │ JwtProvider — adds mfa_completed claim       │
└──────────┴──────────────────────────────────────────────┘
```

### Key Dependencies and Risks

| Risk | Impact | Mitigation |
|------|--------|------------|
| G2 (RequireMfaAttribute) requires DB call per request if JWT claim approach not used | Performance impact on admin endpoints | **Use JWT claim approach**: add `"mfa_completed"` claim to the JWT during MFA login flow. The attribute checks the claim on the token, zero DB calls. |
| G1 (ClaveÚnica MFA) UX decision needed | Design stall | Simplest approach: redirect ClaveÚnica users to frontend MFA challenge page with an MFA token, same as regular login flow. Requires frontend cooperation. |
| G5 (IP injection) could add IHttpContextAccessor dependency to Application layer | Architecture leak | Keep IP resolution in CurrentUserService (Infrastructure), inject `ICurrentUser` interface. Application never sees HttpContext. |
| Change scope is 7 items but most are small | Change could creep | Keep it to 7 items max. If G2 feels large (JWT claims + attribute + controllers), split it to a follow-up. |

## 5. Sequencing

The safe delivery order is:

```
Phase 1 — Isolated, zero-risk fixes
  ├── G4: Add Rut to DTO (1 file, 2 lines)
  ├── G3: Bloquear event publish (1 file, 3 lines)  
  ├── G7: Remove duplicate MFA event (1 file, 1 line)
  └── G6: Password change audit (2 files: event + handler)
  
Phase 2 — Production-critical security 
  ├── G5: Real IP in events (ICurrentUser + 3 handlers)
  └── G1: ClaveÚnica MFA bypass (single controller)

Phase 3 — Architectural addition (RequireMfaAttribute)
  └── G2: JWT mfa_completed claim + attribute + controller annotations
```

Phase 1 can ship immediately with very low risk. Phase 2 is the production gate. Phase 3 is longer-lead.

## 6. Suggested Change Name

**`security-gap-remediation`**

This is a corrective change (not new feature) — the name should signal "fixing what's broken" not "adding capability."

Alternative: `security-gap-fixes`, `auth-hardening`, `mfa-enforcement`

## 7. Estimated Review Budget

| Phase | Files | Est. Lines | Risk |
|-------|-------|------------|------|
| Phase 1 | 4-5 | ~60-80 | Low |
| Phase 2 | 5-6 | ~120-180 | Medium |
| Phase 3 | 4-6 | ~150-250 | Medium |

**Total estimate**: 330-510 lines across all phases — borderline for a single PR. Recommend Phase 1 as a fast-track PR, then Phase 2+3 as a second PR. Or chain as 2 PRs.

## 8. Next Recommendation

**Ready for `sdd-propose`** with the full 7-item scope. The proposal should:
1. Define Phase 1 vs Phase 2 vs Phase 3 delivery
2. Specify the ClaveÚnica MFA UX approach (recommend: redirect with MFA token)
3. Decide JWT claim approach for RequireMfaAttribute
4. Define acceptance criteria per gap item
5. Include rollback plan (each fix is independently revertible)

The proposal should also flag G8 (multi-session tokens) as a separate, future SDD change that this one does NOT address.
