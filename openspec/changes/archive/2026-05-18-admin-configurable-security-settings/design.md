# Design: Admin-Configurable Security Settings

## Technical Approach

4-slice delivery: (1) `ISecurityPolicyService` as a cached runtime reader, (2) replace hardcoded constants in auth pipeline consumers, (3) grouped Seguridad section in UI, (4) backend range validation. Each slice is independently revertible — Slice 1 is a no-op addition, Slice 2 switches consumers one by one, and the final two slices are pure surface enforcement.

## Architecture Decisions

### Decision: ISecurityPolicyService — Interface in Application, Implementation in Infrastructure

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Pure Application impl | Needs `IMemoryCache` = layer leak | ❌ |
| Infra impl + Domain interface | `JwtProvider` (Domain interface) would depend on Application interface = circular | ❌ |
| Interface in `Application/Common/Interfaces/`, impl in `Infrastructure/Auth/` | Clean layer boundary, follows `IPasswordHasher`/`ITotpService` pattern | ✅ |

**Rationale**: Consistent with existing pattern (`IPasswordHasher`, `ITotpService`). `IMemoryCache` stays in Infrastructure. `JwtProvider` can receive `ISecurityPolicyService` directly since both are registered in Infrastructure DI.

### Decision: Singleton + IServiceScopeFactory for cache-aside

`ISecurityPolicyService` implementation is **Singleton** with `IMemoryCache` (also Singleton). On cache miss, it opens a scope via `IServiceScopeFactory` to resolve `IConfiguracionRepository` — a standard .NET pattern for cache-aside with scoped dependencies. This avoids forcing `JwtProvider` (currently Singleton) to change lifetime.

### Decision: Source of truth hierarchy

1. **ConfiguracionSistema** (runtime, admin-editable) → highest priority
2. **Hardcoded fallback defaults** (same values as seed defaults) → lowest priority

`appsettings.json` is NOT in the hierarchy for these 7 values. The `Jwt:AccessTokenExpirationMinutes` key in appsettings will be **ignored** after Slice 2 — JWT expiry comes exclusively from runtime config. Secrets (JWT Secret, API keys, connection strings) stay in infrastructure config only.

### Decision: Cache invalidation via ISecurityPolicyService.Invalidate(clave)

`UpsertConfiguracionCommandHandler` checks if the upserted clave is one of the 7 known security keys. If yes, it calls `ISecurityPolicyService.Invalidate(clave)` which calls `IMemoryCache.Remove(key)`. No event bus needed.

### Decision: Seed changes from "if-empty" to per-key upsert

Current seed uses `if (!db.AnyAsync())` — breaks when adding new keys to an existing DB. Change to foreach-key upsert: if entry exists by Clave, skip (preserves custom values); if missing, create.

### Decision: Bloquear() accepts parameter, PasswordPolicyValidator accepts arguments

`Usuario.Bloquear(int lockoutDurationMinutes)` — entity stays pure, no service dependency. `PasswordPolicyValidator.Validate(password, minLength, requireUpper, requireSpecial)` — static utility remains parameterized. Callers inject `ISecurityPolicyService` to pass values.

## Data Flow

```
Admin UI ──PUT /api/admin/configuracion──→ UpsertConfiguracionCommandHandler
                                                  │
                                           if security key ──→ ISecurityPolicyService.Invalidate(clave)
                                                  │
                                            ┌─────▼──────┐
                                            │ PostgreSQL  │
                                            └─────┬──────┘
                                                  │
    JwtProvider ◄─── ISecurityPolicyService ◄─────┘
    LoginHandler ◄─── ISecurityPolicyService ◄─────┘
    TotpService  ◄─── ISecurityPolicyService ◄─────┘
    Validators   ◄─── ISecurityPolicyService ◄─────┘
         │             │
         │        ┌────▼─────┐
         │        │IMemoryCache│
         │        └────┬─────┘
         │             │ (miss → scope → repo → cache + return)
         └─────────────┘
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Application/Common/Interfaces/ISecurityPolicyService.cs` | **Create** | Interface: typed getters + `Invalidate(clave)` |
| `api/DocFlow.Infrastructure/Auth/SecurityPolicyService.cs` | **Create** | Singleton impl: cache-aside via `IMemoryCache` + `IServiceScopeFactory` |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modify | Register `ISecurityPolicyService` as Singleton |
| `api/DocFlow.Infrastructure/Auth/JwtProvider.cs` | Modify | Inject `ISecurityPolicyService`, use `GetJwtExpirationMinutes()` at token-gen time |
| `api/DocFlow.Domain/Entities/Usuario.cs` | Modify | `Bloquear(int lockoutDurationMinutes)` — remove hardcoded 30 |
| `api/DocFlow.Application/Auth/Commands/Login/LoginCommand.cs` | Modify | Inject `ISecurityPolicyService`, use runtime lockout threshold + duration |
| `api/DocFlow.Infrastructure/Auth/TotpService.cs` | Modify | Inject `ISecurityPolicyService`, compute `VerificationWindow` from `GetTotpWindowSeconds()` |
| `api/DocFlow.Application/Common/PasswordPolicyValidator.cs` | Modify | Accept `(password, minLength, requireUpper, requireSpecial)` params |
| `api/DocFlow.Application/Admin/Configuracion/Commands/UpsertConfiguracion/UpsertConfiguracionCommand.cs` | Modify | Inject `ISecurityPolicyService`, call `Invalidate()` after security key upsert |
| `api/DocFlow.Application/Admin/Configuracion/Commands/UpsertConfiguracion/UpsertConfiguracionCommandValidator.cs` | Modify | Add range validation for 7 security keys — reject out-of-range ints, non-bool strings |
| `api/DocFlow.Application/Admin/Configuracion/DTOs/ConfiguracionDto.cs` | Modify | Add optional `Grupo`, `Tipo`, `MinValue`, `MaxValue` fields |
| `api/DocFlow.Application/Admin/Configuracion/Queries/ListConfiguracion/ListConfiguracionQuery.cs` | Modify | Populate Grupo/Tipo/Min/Max from security key definition map |
| `api/DocFlow.Infrastructure/Data/DataSeeder.cs` | Modify | Change to per-key upsert, add 7 security seed entries |
| `ui/src/lib/api/admin/adminConfiguracionApi.ts` | Modify | Update `ConfiguracionDto` type with new fields |
| `ui/src/pages/admin/AdminConfiguracionPage.tsx` | Modify | Group by `grupo`, render Seguridad section with range hints, no password input |
| `ui/src/pages/admin/AdminConfiguracionPage.test.tsx` | Modify | Add security section rendering test |
| `api/DocFlow.Application.Tests/Auth/LoginCommandLockoutTests.cs` | Modify | Update tests for runtime lockout values |
| `api/DocFlow.Infrastructure.Tests/Auth/JwtProviderTests.cs` | Modify | Update for config-driven expiry |
| `api/DocFlow.Infrastructure.Tests/Auth/TotpServiceTests.cs` | Modify | Update for config-driven window |

## Interfaces / Contracts

```csharp
// api/DocFlow.Application/Common/Interfaces/ISecurityPolicyService.cs
namespace DocFlow.Application.Common.Interfaces;

public interface ISecurityPolicyService
{
    int GetLockoutMaxAttempts();
    int GetLockoutDurationMinutes();
    int GetJwtExpirationMinutes();
    int GetTotpWindowSeconds();
    int GetPasswordMinLength();
    bool GetPasswordRequireUpper();
    bool GetPasswordRequireSpecial();
    void Invalidate(string clave);  // called after security key upsert
}
```

```csharp
// Extended DTO
public record ConfiguracionDto(
    Guid Id,
    string Clave,
    string Valor,
    string Descripcion,
    DateTime ActualizadoEn,
    string? Grupo = null,       // "general" | "seguridad"
    string? Tipo = null,        // "int" | "bool" | "string"
    int? MinValue = null,
    int? MaxValue = null
);
```

### Security Key Definition Map (single source of truth)

```csharp
// In Application layer (or alongside SecurityPolicyService)
private static readonly Dictionary<string, SecurityKeyDef> SecurityKeys = new()
{
    ["LockoutMaxIntentos"]     = new(Tipo.Int, 1, 10, 5),
    ["LockoutDuracionMinutos"] = new(Tipo.Int, 1, 1440, 30),
    ["JwtExpirationMinutos"]   = new(Tipo.Int, 60, 1440, 480),
    ["TotpWindowSegundos"]     = new(Tipo.Int, 10, 120, 30),
    ["PasswordMinLength"]      = new(Tipo.Int, 6, 32, 8),
    ["PasswordRequireUpper"]   = new(Tipo.Bool, null, null, true),
    ["PasswordRequireSpecial"] = new(Tipo.Bool, null, null, true),
};
```

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Unit | `ISecurityPolicyService` — cache hit, cache miss, fallback default | Mock `IConfiguracionRepository`, assert returned values |
| Unit | `UpsertConfiguracionCommandValidator` — out-of-range int, non-bool | FluentValidation test with `TestValidate` |
| Unit | `PasswordPolicyValidator` — config-driven rules | Parameterized tests: minLength=12, requireUpper=false, etc. |
| Unit | `Usuario.Bloquear()` — accepts duration param | Assert `LockedUntil = now + n` |
| Integration | Upsert security key → auth behavior changes | Seed DB with custom value, assert JWT expiry matches |
| E2E | Admin UI security section rendering | Vitest + Testing Library: assert Seguridad heading, range hints, no password input |

## Migration / Rollout

1. Deploy Slice 1 first: `ISecurityPolicyService` exists, 7 keys seeded, no consumers yet. All existing auth behavior unchanged. **Safe rollback per commit.**
2. Deploy Slice 2: switch consumers one by one (`JwtProvider` → `LoginHandler` → `TotpService` → `Usuario.Bloquear` → validators). Each commit independently revertible. At any point, existing tests pass because fallback defaults match original hardcoded values.
3. Deploy Slice 3: UI groups under Seguridad.
4. Deploy Slice 4: validator rejects out-of-range. This is enforcement — not rollback-safe if an admin has already saved an out-of-range value. Mitigation: validate dates overlap with Slice 3 (admin can't save bad values before UI ships).

**Seed migration**: Existing databases (with 4 original config entries) will get the 7 new keys on next deploy because the seed changes to per-key upsert. Custom values for the original 4 are preserved.

## Open Questions

- None. All decisions resolved against spec requirements and codebase patterns.
