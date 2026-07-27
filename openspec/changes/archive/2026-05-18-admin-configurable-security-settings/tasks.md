# Tasks: Admin-Configurable Security Settings

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~485 (19 files) |
| 400-line budget risk | Medium |
| Chained PRs recommended | Yes |
| Suggested split | 4 slices: Foundation → Backend → Frontend → Validation |
| Delivery strategy | auto-chain |
| Chain strategy | stacked-to-main |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: stacked-to-main
400-line budget risk: Medium

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | ISecurityPolicyService + seeds + DTO + DI | PR 1 → main | Foundation only; zero consumer changes, safe rollback |
| 2 | Backend hardcode replacement (JWT, lockout, TOTP, password) | PR 2 → main | One-by-one consumer swap, each revertible |
| 3 | Frontend Seguridad section | PR 3 → main | Independent of PR 2; merges to main directly |
| 4 | Upsert validation guard + cache invalidation | PR 4 → main | Enforcement layer; ships after UI so admin can't save invalid values |

## Phase 1: Foundation — ISecurityPolicyService + Seeds (Slice 1)

- [x] 1.1 RED: Write unit tests for `SecurityPolicyService` (cache hit, cache miss, fallback default)
- [x] 1.2 GREEN: Create `ISecurityPolicyService.cs` in `Application/Common/Interfaces/`
- [x] 1.3 GREEN: Create `SecurityPolicyService.cs` in `Infrastructure/Auth/` (Singleton, cache-aside via IMemoryCache + IServiceScopeFactory)
- [x] 1.4 GREEN: Register `ISecurityPolicyService` as Singleton in `Infrastructure/DependencyInjection.cs`
- [x] 1.5 GREEN: Add `Grupo`/`Tipo`/`MinValue`/`MaxValue` to `ConfiguracionDto.cs`
- [x] 1.6 GREEN: Populate new DTO fields from security key definition map in `ListConfiguracionQuery.cs`
- [x] 1.7 GREEN: Change `DataSeeder.cs` to per-key upsert + 7 new security seed entries

## Phase 2: Backend Auth Pipeline — Hardcode Replacement (Slice 2)

- [x] 2.1 RED: Update `JwtProviderTests.cs` for config-driven expiry
- [x] 2.2 GREEN: Inject `ISecurityPolicyService` into `JwtProvider`, use `GetJwtExpirationMinutes()`
- [x] 2.3 RED: Update `LoginCommandLockoutTests.cs` for runtime threshold
- [x] 2.4 GREEN: Inject service into `LoginCommand`, use runtime lockout values, pass duration to `Usuario.Bloquear()`
- [x] 2.5 RED: Update `TotpServiceTests.cs` for config-driven window
- [x] 2.6 GREEN: Inject service into `TotpService`, use `GetTotpWindowSeconds()`
- [x] 2.7 RED: Write parameterized tests for `PasswordPolicyValidator` (config-driven minLength, requireUpper, requireSpecial)
- [x] 2.8 GREEN: Accept config-driven params in `PasswordPolicyValidator`
- [x] 2.9 RED: Write tests for `Usuario.Bloquear(int lockoutDurationMinutes)` with duration param
- [x] 2.10 GREEN: Change `Usuario.Bloquear()` to accept `int lockoutDurationMinutes`

## Phase 3: Frontend — UI Seguridad Section (Slice 3)

- [x] 3.1 RED: Write Vitest test — Seguridad heading, range hints, no password input
- [x] 3.2 GREEN: Update `ConfiguracionDto` type in `adminConfiguracionApi.ts` with new fields
- [x] 3.3 GREEN: Group entries by `grupo` in `AdminConfiguracionPage.tsx`, render Seguridad section with inline range hints

## Phase 4: Validation Guard + Invalidation (Slice 4)

- [x] 4.1 RED: Write FluentValidation tests — out-of-range int, non-bool for bool keys
- [x] 4.2 GREEN: Add range validation in `UpsertConfiguracionCommandValidator.cs` for 7 security keys
- [x] 4.3 GREEN: Inject `ISecurityPolicyService` into `UpsertConfiguracionCommandHandler`, call `Invalidate(clave)` on security key upsert

## Rollback Boundaries

| Slice | Rollback | Risk |
|-------|----------|------|
| PR 1 | Revert commit — no consumers yet | None |
| PR 2 | Revert commit — fallback defaults match original hardcoded values | Low |
| PR 3 | Revert commit — backend unaffected | None |
| PR 4 | Revert commit — validation removed, existing values persist | Low — data already valid |
