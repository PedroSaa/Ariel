# Design: Security & Auth Stabilization

## Technical Approach

Four delivery phases, each independently mergeable. Backend-first with UI updates per phase. Follows existing Clean Architecture patterns: Domain entities → Application handlers/infrastructure services → API controllers → React UI.

---

## Phase 1 — Foundation

### Architecture Decisions

| Decision | Choice | Alternatives | Rationale |
|----------|--------|-------------|-----------|
| Rut field type | `string` in entity, validated via existing `Rut` ValueObject | New value object column | Entity field is simple string; validation at API boundary via `Rut.Create()` keeps EF mapping trivial |
| Refresh token storage | Replace plaintext `RefreshToken` with `RefreshTokenHash` (SHA256) | Keep plaintext (current leaking state) | OWASP guidance — stored tokens MUST be hashed |
| Password policy location | Shared `PasswordPolicyValidator` static method | Inline in each command validator | Single source of truth, reused by LoginCommand, CrearUsuarioCommand, ResetPasswordCommand |
| Lockout counter | In-memory on `Usuario` entity + DB persistence | Redis counter | Consistent with entity-as-aggregate-root pattern; survives restarts |

### File Changes

| File | Action |
|------|--------|
| `Domain/Entities/Usuario.cs` | Add `Rut`, `FailedLoginAttempts`, `LockedUntil`, `LastLogin`, `RefreshTokenHash`, `MfaEnabled`, `MfaSecretKey`. Replace `SetRefreshToken` to hash token. Add `IncrementFailedLogin`, `ResetFailedLogin`, `Bloquear` methods. |
| `Infrastructure/Data/Configurations/UsuarioConfiguration.cs` | Add new columns mapping |
| `Application/Auth/Commands/Login/LoginCommand.cs` | Inject `IPasswordHasher`, implement lockout check (5 fails → LockedUntil = UTC+30min), emit `UsuarioAutenticado`/`UsuarioBloqueado` domain events |
| `Application/Auth/Commands/Login/LoginCommandValidator.cs` | Add password policy rules |
| `Application/Auth/DTOs/LoginResultDto.cs` | Add `ExpiresIn`, `IntentosRestantes`, `Permisos`, `Departamento` (nested) |
| `Application/Auth/DTOs/UsuarioDto.cs` | Change `DepartamentoId` to nested `DepartamentoDto { Id, Nombre }`. Add `Rut`, `IntentosRestantes` |
| `Application/Auth/DTOs/AuthUserMapper.cs` | Map new fields, resolve departamento name |
| `Application/Common/PasswordPolicyValidator.cs` | **Create** — shared password rules |
| `Application/Admin/Usuarios/Commands/CrearUsuario/CrearUsuarioCommand.cs` | Inject `IPasswordHasher`. Add `Rut` to Create. Hash password before store. |
| `Application/Admin/Usuarios/DTOs/UsuarioAdminDto.cs` | Add `Rut` field |
| `Domain/Interfaces/IUsuarioRepository.cs` | Add `GetByRutAsync(string rut)` |
| `Domain/Interfaces/IJwtProvider.cs` | Add `HashRefreshToken` to contract |

### Data Flow

```
LoginCommand
  → Validate credentials & lockout check
  → [Failed < 5] → VerifyPassword → GenerateTokens → Save refresh hash → Return LoginResultDto
  → [Failed >= 5] → Set LockedUntil → Return 401
CrearUsuarioCommand
  → Validate password policy → Hash password → Create Usuario with Rut → Save
```

---

## Phase 2 — MFA/TOTP

### Architecture Decisions

| Decision | Choice | Alternatives | Rationale |
|----------|--------|-------------|-----------|
| TOTP library | `OtpNet` NuGet | Manual RFC 6238 impl | Battle-tested, MIT license, used government-wide in CL |
| MFA verification window | -1, 0, +1 (3 intervals of 30s) | Single window | Tolerates clock skew without weakening security |
| MfaToken in login | Short-lived JWT (5 min) signed with server secret | Session/cache key | Stateless, no extra storage, self-validating |

### File Changes

| File | Action |
|------|--------|
| `Infrastructure/Auth/TotpService.cs` | **Create** — wraps OtpNet, `GenerateSecret()`, `ValidateCode(secret, code)` |
| `Application/Auth/Commands/Mfa/EnableMfaCommand.cs` | **Create** — generate secret, store `MfaSecretKey`, return `provisioningUri` + `secretKey` |
| `Application/Auth/Commands/Mfa/VerifyMfaCommand.cs` | **Create** — validate TOTP code, set `MfaEnabled=true`, emit `MFAActivado` |
| `Application/Auth/Commands/Mfa/DisableMfaCommand.cs` | **Create** — clear secret, set `MfaEnabled=false`, emit `MFAActivado(desactivar)` |
| `Application/Auth/Commands/Login/LoginMfaCommand.cs` | **Create** — accepts `{ mfaToken, code }`, validates TOTP, issues JWT |
| `Api/Controllers/AuthController.cs` | Add 4 endpoints: `POST mfa/enable`, `/verify`, `/disable`, `POST login/mfa` |
| `ui/src/lib/api/auth.ts` | Add MFA API functions |
| `ui/src/contexts/AuthContext.tsx` | Add `requiresMfa`, `mfaToken` to login flow |
| `ui/src/pages/LoginPage.tsx` | Add MFA code step after password verification |

### Data Flow

```
Login (MFA user)
  → Validate password → Return { requiresMfa: true, mfaToken }
  → Client shows MFA input → POST login/mfa { mfaToken, code }
  → Validate TOTP → Issue JWT → Redirect
```

---

## Phase 3 — Admin Gaps

### Architecture Decisions

| Decision | Choice | Rationale |
|----------|--------|-----------|
| Roles as DB entity | New `Rol` entity table | Enables CRUD; existing `RolUsuario` enum stays for domain |
| Bloqueo endpoint | `PUT /api/admin/usuarios/{id}/bloquear` → sets `LockedUntil=UTC+30min` | Consistent with spec |
| Catalog endpoints | 3 GET queries via existing `ICatalogosRepository` | No schema changes needed |

### File Changes

| File | Action |
|------|--------|
| `Api/Controllers/RolesController.cs` | **Create** — GET/POST/PUT `/api/roles` |
| `Api/Controllers/CatalogosController.cs` | **Create** — GET `/api/formatos-documento`, `/api/estados`, `/api/categorias` |
| `Api/Controllers/AdminUsuariosController.cs` | Add `PUT {id}/bloquear` endpoint |
| `Application/Admin/Usuarios/Commands/BloquearUsuarioCommand.cs` | **Create** — sets LockedUntil |
| `Domain/Entities/Rol.cs` | **Create** — Id, Nombre, Descripcion |

---

## Phase 4 — Observability

### Architecture Decisions

| Decision | Choice | Alternatives | Rationale |
|----------|--------|-------------|-----------|
| Domain events as MediatR `INotification` | Follow existing pipeline | Custom event bus | No new infra; MediatR already wired, notifications are async fire-and-forget |
| ClaveÚnica real OIDC | `HttpClient` POST to `ClaveUnica:TokenUrl` + JWKS validation via `Microsoft.IdentityModel.Protocols` | Manual JWT decode | Reuse existing `Microsoft.IdentityModel.Tokens` (already a dependency for JWT) |
| Feature flag for ClaveÚnica | `ClaveUnica:Enabled` config toggle | Always-on | Safe rollback, same pattern as `Features:Firmas` |

### File Changes

| File | Action |
|------|--------|
| `Domain/DomainEvents/UsuarioAutenticadoEvent.cs` | **Create** — `record` with `UsuarioId`, `Ip`, `Metodo` |
| `Domain/DomainEvents/UsuarioBloqueadoEvent.cs` | **Create** — `UsuarioId`, `DuracionMinutos`, `IntentosFallidos` |
| `Domain/DomainEvents/MfaActivadoEvent.cs` | **Create** — `UsuarioId`, `Accion` (activar/desactivar) |
| `Domain/DomainEvents/SesionCerradaEvent.cs` | **Create** — `UsuarioId`, `Ip` |
| `Domain/DomainEvents/RefreshTokenRotadoEvent.cs` | **Create** — `UsuarioId`, `TokenExpirado` |
| `Application/Auth/EventHandlers/` | **Create** — 5 `INotificationHandler<T>`, each writes to `IAuditoriaRepository` |
| `Infrastructure/Services/ClaveUnicaService.cs` | Replace stub with real OIDC: POST token endpoint, validate JWKS, map claims via `RUT_UNICO`→`Rut` |
| `Application/Integraciones/IClaveUnicaService.cs` | Add `ExchangeCodeAsync(code)` → `ClaveUnicaUserResult { Rut, Nombre, Email }` |
| `Api/Controllers/ClaveUnicaController.cs` | Replace demo user resolution with real user lookup/creation by Rut |

---

## Testing Strategy

| Layer | What | How |
|-------|------|-----|
| Unit — Domain | Entity lockout logic, password hashing, TOTP code validation | xUnit + Moq, pure logic tests |
| Unit — Application | Login lockout flow, MFA flow, password policy validation | xUnit + Moq for handler tests |
| Integration — API | All 21 endpoints, lockout scenario, MFA enable→verify→disable | WebApplicationFactory + Testcontainers PostgreSQL |
| Integration — ClaveÚnica | OIDC token exchange (mocked HTTP) | WireMock for token/JWKS endpoints |
| UI — Component | MFA code input step, enhanced login form | Vitest + Testing Library |

## Migration

- EF Core migration: add nullable `rut`, `failed_login_attempts`, `locked_until`, `last_login`, `refresh_token_hash`, `mfa_enabled`, `mfa_secret_key`. Existing users get `Rut` = null (require admin update).
- Seed migration script to backfill `Rut` for existing users if possible.

## Open Questions

- None — spec is unambiguous, patterns are well-established in codebase.
