# Proposal: Admin-Configurable Security Settings

## Intent

Lockout threshold/duration, JWT expiry, TOTP window, and password policy are hardcoded or appsettings-only. Admins need runtime control via `ConfiguracionSistema` without redeploys. Secrets (JWT Secret, API keys) stay in infrastructure config — never admin-editable.

## Scope

### In Scope
- Typed `ISecurityPolicyService` reading `ConfiguracionSistema` with in-memory cache
- 7 new seed entries with safe defaults + backend validation guard (min/max)
- Replace hardcoded constants in `LoginCommand`, `JwtProvider`, `TotpService`, `Usuario.Bloquear`, password validation
- Typed security section in `AdminConfiguracionPage` (grouped, labeled, range-validated)

### Out of Scope
- Secrets in `ConfiguracionSistema` (JWT Secret, API keys, connection strings)
- Admin entering raw passwords on config page (policy numbers only)
- New UI page — reuse `AdminConfiguracionPage`
- BCrypt/PasswordHasher (already PBKDF2, unchanged)

## Capabilities

### New Capabilities
None.

### Modified Capabilities
- `admin-configuracion`: add security keys (7 seeds), section grouping in UI, range validation
- `user-authentication`: policy values read from runtime config instead of hardcoded/appsettings constants

## Approach

4 chained slices:

| # | Deliverable | Risk |
|---|------------|------|
| 1 | `ISecurityPolicyService` — runtime reader + cache + seeds + fallback | Low |
| 2 | Replace backend hardcodes (lockout, JWT, TOTP, password validation) | Medium |
| 3 | Frontend: typed security section in `AdminConfiguracionPage` | Low |
| 4 | FluentValidation guard: reject out-of-range security values | Low |

## Affected Areas

| Area | Impact |
|------|--------|
| `api/DocFlow.Infrastructure/Auth/JwtProvider.cs` | Read expiry from runtime config |
| `api/DocFlow.Domain/Entities/Usuario.cs` | `Bloquear()` injects lockout duration |
| `api/DocFlow.Application/Auth/Commands/Login/` | Lockout threshold from runtime |
| `api/DocFlow.Infrastructure/Auth/TotpService.cs` | TOTP window from runtime |
| `ui/src/pages/admin/AdminConfiguracionPage.tsx` | Add grouped security section |
| `ui/src/lib/api/admin/adminConfiguracionApi.ts` | Typed helpers for security keys |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Invalid values break auth | Low | Range validation + safe fallback defaults |
| Config fetch latency | Low | In-memory cache, invalidate on upsert |

## Rollback Plan

Per slice: revert the commit. Hardcoded defaults remain as fallback until last sub-step of Slice 2 — safe rollback at any point.

## Dependencies

- `ConfiguracionSistema` entity + admin-configuracion CRUD (shipped)

## Success Criteria

- [ ] 7 security keys seedable via existing idempotent mechanism
- [ ] Admin UI change reflects in auth behavior without redeploy
- [ ] Out-of-range values (e.g. lockout=0) rejected by backend
- [ ] Secrets never accessible via admin config endpoints
- [ ] Existing auth tests pass with default and custom values
