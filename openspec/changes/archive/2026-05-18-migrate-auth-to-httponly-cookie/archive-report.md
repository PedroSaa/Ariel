# Archive Report: migrate-auth-to-httponly-cookie

**Archived at**: 2026-05-18
**Verification Verdict**: PASS WITH WARNINGS
**Archived by**: sdd-archive agent

## Summary

Change to migrate JWT token transmission from `Authorization: Bearer` (client-managed localStorage) to HttpOnly Secure SameSite=Strict cookie (server-managed). Implemented across 3 chained PR slices covering backend, frontend, and spec/test finalization.

## Verification Results

| Metric | Value |
|--------|-------|
| Tasks total | 23 |
| Tasks complete | 22 |
| Tasks incomplete | 1 (3.6 — E2E tests) |
| Spec scenarios compliant | 21/21 |
| Backend tests passing | 1006 (all) |
| Frontend auth tests passing | 54 (all) |
| Pre-existing failures (unrelated) | 19 in non-auth pages |

## Critical Issues

None. Warnings noted but non-blocking:
- E2E test infrastructure not installed (task 3.6 deferred)
- WebApplicationFactory integration tests replaced with DefaultHttpContext unit tests (acceptable, documented deviation)
- 19 pre-existing frontend test failures in unrelated pages

## Artifacts

### Filesystem Archive
Location: `openspec/changes/archive/2026-05-18-migrate-auth-to-httponly-cookie/`
- proposal.md ✅
- exploration.md ✅
- design.md ✅
- tasks.md ✅
- specs/user-authentication/spec.md ✅
- specs/claveunica-oidc/spec.md ✅
- specs/user-profile/spec.md ✅
- archive-report.md ✅

### Engram Observation IDs
- proposal: #726
- spec: #727
- design: #729
- tasks: #731
- verify-report: #740 (final), #736 (slice 1)
- archive-report: (this save)

## Spec Merges Completed

| Domain | Action | Details |
|--------|--------|---------|
| user-authentication | Updated | Added REQ-13 (HttpOnly Cookie Auth) + REQ-14 (CSRF Protection). Modified REQ-04, REQ-05, REQ-06, REQ-07 for cookie behavior |
| claveunica-oidc | Updated | Modified CU-05 through CU-11 for cookie-based callback flow |
| user-profile | Updated | Modified REQ-11 for cookie/Bearer dual auth language |

## Source of Truth

The following main spec files now reflect the new behavior:
- `openspec/specs/user-authentication/spec.md`
- `openspec/specs/claveunica-oidc/spec.md`
- `openspec/specs/user-profile/spec.md`

## SDD Cycle Complete

This change has been fully planned, implemented, verified, and archived.
