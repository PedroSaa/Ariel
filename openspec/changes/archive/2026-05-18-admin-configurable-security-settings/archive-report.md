# Archive Report: admin-configurable-security-settings

**Archived**: 2026-05-18
**Verification Verdict**: PASS
**Tasks complete**: 23/23

## Lineage (Engram Observation IDs)

| Artifact | Observation ID |
|----------|---------------|
| Proposal | #751 |
| Spec | #753 |
| Design | #754 |
| Tasks | #756 |
| Verify Report | #760 |
| Archive Report | (current, see topic_key) |

## Specs Synced

| Domain | Action | Details |
|--------|--------|---------|
| admin-configuracion | Updated | 4 ADDED requirements (Security Policy Keys, Editable vs Non-Editable, Range Validation, UI Security Section Grouping); 2 MODIFIED requirements (Seed Data: 4→11 entries, UI Configuración Page Tests: 2→3 scenarios) |
| user-authentication | Updated | 2 ADDED requirements (ISecurityPolicyService REQ-15, TOTP Window REQ-16); 4 MODIFIED requirements (REQ-03 JWT expiry, REQ-04 login lockout, REQ-08 Usuario lockout, REQ-11 password policy) |

## Archive Contents

- proposal.md ✅
- specs/admin-configuracion/spec.md ✅
- specs/user-authentication/spec.md ✅
- design.md ✅
- tasks.md ✅ (23/23 tasks complete)
- archive-report.md ✅

## Source of Truth Updated

- `openspec/specs/admin-configuracion/spec.md` — now includes security policy configuration requirements
- `openspec/specs/user-authentication/spec.md` — now includes ISecurityPolicyService and config-driven behavior

## Key Outcomes

- **ISecurityPolicyService** created as cached runtime reader (Singleton, cache-aside via IMemoryCache + IServiceScopeFactory)
- **7 new seed entries** with safe defaults and range validation
- **Backend hardcodes replaced**: JwtProvider, LoginCommand, TotpService, PasswordPolicyValidator, Usuario.Bloquear all read from runtime config
- **Frontend**: Typed Seguridad section in AdminConfiguracionPage with range hints
- **Validation**: FluentValidation guard rejects out-of-range security values
- **Cache invalidation**: UpsertConfiguracionCommandHandler calls ISecurityPolicyService.Invalidate() on security key changes
- **24/24 spec scenarios compliant**, 829 backend tests + 5 frontend tests pass

## SDD Cycle Complete

The change has been fully planned, implemented, verified, and archived.
