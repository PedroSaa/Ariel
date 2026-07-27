# Archive Report: stabilize-security-admin

**Archived**: 2026-05-16
**Status**: success
**Verify Status**: PASS WITH WARNINGS (pre-existing frontend vitest infra issue)
**Backend Tests**: 523/523 passing

## Artifacts

| Artifact | Openspec | Engram (Observation ID) | Status |
|----------|----------|-------------------------|--------|
| Proposal | `proposal.md` | #496 | ✅ |
| Spec - user-authentication | `specs/user-authentication/spec.md` | #499 | ✅ |
| Spec - user-profile | `specs/user-profile/spec.md` | #499 | ✅ |
| Spec - admin-user-management | `specs/admin-user-management/spec.md` | #499 | ✅ |
| Design | `design.md` | #503 | ✅ |
| Tasks | `tasks.md` | #505 | ✅ |
| Apply Progress | `apply-progress.md` | #508 | ✅ |
| Verify Report | *(not persisted to filesystem)* | #514 | ✅ (Engram only) |
| Archive Report | `archive-report.md` | *(this file)* | ✅ |

## Delta Spec Changes Applied

### user-authentication/spec.md
| Requirement | Change | Detail |
|-------------|--------|--------|
| REQ-04 (Login Endpoint) | Modified | Added `activo` to canonical user shape; unified 401 response for invalid/inactive |
| REQ-06 (Refresh Token) | Modified | Refresh now returns `{ accessToken, refreshToken, user }` with canonical shape; added expired/invalid refresh rejection scenario |
| REQ-07 (Logout) | Modified | Clarified logout invalidates refresh so later attempts fail; added RBAC boundary guard |

### user-profile/spec.md
| Requirement | Change | Detail |
|-------------|--------|--------|
| REQ-11 (Profile Endpoint) | Modified | Profile update now returns canonical authenticated-user shape; password change explicitly invalidates refresh sessions |
| REQ-12 (ProfilePage UI) | Modified | Added single-surface mandate: exactly one `/perfil`, no duplicate pages allowed |

### admin-user-management/spec.md
| Requirement | Change | Detail |
|-------------|--------|--------|
| REQ-13 (Admin Endpoints) | Modified | Emphasized canonical admin-user DTO; updated query params to `page&pageSize`; documented `{ items, total, page, totalPaginas }` return shape; added unsupported contract drift rejection scenario |
| REQ-15 (Authorization) | Modified | Added explicit boundary: MUST NOT expand into granular permissions or broader security redesign |

## Implementation Summary

**13/13 tasks complete** across 4 phases:
- Phase 1: Backend auth contract (5 tasks) — DTO/command alignment, canonical `AuthUserMapper`
- Phase 2: Frontend auth and profile flow (4 tasks) — AuthContext + http interceptor refresh rotation, single ProfilePage
- Phase 3: Admin usuarios alignment (3 tasks) — Backend-aligned verbs/DTOs, PagedResult canonical shape, DTO adapter extraction
- Phase 4: Route cleanup (1 task + verification) — PerfilPage deleted, routes clean

## Verified Compliance

- **16/16 spec scenarios compliant** (full matrix in verify-report #514)
- **7/7 design decisions followed**
- **523/523 backend tests passing**
- Pre-existing frontend vitest infrastructure issue documented — NOT caused by this change

## Open Items

- `UsuarioDto.Rut` uses `string.Empty` — source field not yet mapped from domain entity
- Frontend admin test file has mock isolation issues (`vi.spyOn` on `http.default` after `vi.mock`)
- `GetProfile` and `GetCurrentUser` handlers have uncovered code paths (0% coverage)
- Vitest infrastructure issue blocks frontend test execution globally
