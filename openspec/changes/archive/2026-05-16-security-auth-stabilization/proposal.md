# Proposal: Security & Auth Stabilization

## Intent

Current auth coverage is ~38% against spec. Plaintext passwords, no lockout, no MFA, hardcoded roles, stub ClaveÚnica, and missing domain events create security risk and block production readiness. This change brings auth to spec-compliant state in 4 phases.

## Scope

### In Scope
- Usuario entity: add Rut, FailedLoginAttempts, LockedUntil, LastLogin
- Account lockout: 5 failed → 30 min block
- Password policy: min 8, upper, lower, digit, special
- MFA/TOTP: enable (QR), verify, disable + login integration
- Roles CRUD: GET/POST/PUT `/api/roles`
- Catalog extensions: formatos-documento, estados, categorias
- Real ClaveÚnica OIDC token exchange (replace stub)
- Enhanced DTOs: expiresIn, intentosRestantes, permisos, nested departamento
- 5 domain events: UsuarioAutenticado, UsuarioBloqueado, MFAActivado, SesionCerrada, RefreshTokenRotado
- Audit integration: domain events → RegistroAuditoria

### Out of Scope
- UI redesign for security pages (existing layout stays)
- FirmaGob auth integration (remains document-signing only)
- Granular permissions (RBAC stays role-based, no claims/permissions system)

## Capabilities

### Modified Capabilities
- `user-authentication`: lockout, MFA integration, password policy, enhanced DTOs, domain event emission
- `admin-user-management`: bloqueo endpoint, Rut field, password policy enforcement
- `claveunica-oidc`: real OIDC token exchange + user resolution (upgrade from stub)
- `admin-auditoria`: auth domain event handlers write to audit log

### New Capabilities
- `totp-mfa`: enable/verify/disable TOTP + QR provisioning + middleware enforcement
- `roles-management`: CRUD endpoints for roles (was hardcoded enum)
- `catalog-extensions`: GET endpoints for formatos-documento, estados, categorias

## Approach

4-phase delivery to manage risk and review size:

| Phase | Scope | Risk |
|-------|-------|------|
| **P1: Foundation** | Entity fields, lockout, password policy, enhanced DTOs, plaintext fix | High (entity migration) |
| **P2: MFA/TOTP** | TOTP service, endpoints, login integration, QR UX | Medium (new crypto) |
| **P3: Admin gaps** | Roles CRUD, bloqueo endpoint, 3 catalog endpoints | Low (CRUD patterns) |
| **P4: Observability** | 5 domain events, audit handlers, ClaveÚnica real OIDC | Medium (OIDC integration) |

Each phase includes: handlers, validators, tests, and UI updates (where applicable).

## Affected Areas

| Area | Impact |
|------|--------|
| `src/DocFlow.Domain/Entities/Usuario.cs` | Add 4 fields + factory methods |
| `src/DocFlow.Application/Auth/` | Lockout logic, MFA handlers, domain events |
| `src/DocFlow.Api/Controllers/AuthController.cs` | Enhanced DTOs, MFA endpoints |
| `src/DocFlow.Api/Controllers/AdminController.cs` | Roles CRUD, bloqueo, catalogs |
| `src/DocFlow.Infrastructure/Auth/ClaveUnicaService.cs` | Real OIDC exchange |
| `ui/src/features/auth/` | MFA UI, enhanced login form |
| `openspec/specs/user-authentication/spec.md` | Delta spec (modified) |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| EF migration impacts existing users | Med | Add nullable fields + seed migration script |
| TOTP secret generation security | Low | Follow RFC 6238 with proven library |
| ClaveÚnica OIDC breaks prod | Low | Feature-flag behind config toggle |
| Lockout DoS (attacker locks legit user) | Low | 5-fail limit per rolling window, not cumulative |

## Rollback Plan

| Phase | Rollback |
|-------|----------|
| P1 | Revert Usuario entity migration; deploy previous DLL |
| P2 | Remove MFA endpoints from AuthController routing; disable TOTP middleware |
| P3 | Remove new controller routes (no schema changes, safe revert) |
| P4 | Revert ClaveUnicaService to stub; keep events but disable audit handlers |

Global: each phase ships as independent PR. Revert per PR, not all-or-nothing.

## Success Criteria

- [ ] All 21 API endpoints return spec-compliant request/response schemas
- [ ] Account locks after 5 failed attempts, unlocks after 30 min
- [ ] TOTP QR code renders, valid 6-digit codes authenticate, invalid rejected
- [ ] Roles CRUD creates/reads/updates without 500 errors
- [ ] 3 catalog endpoints return data (not 404)
- [ ] ClaveÚnica real OIDC completes token exchange (not stub user)
- [ ] All 5 domain events fire and persist to RegistroAuditoria
- [ ] Login response includes expiresIn, intentosRestantes, permisos, departamento
- [ ] No plaintext passwords anywhere in codebase or DB
