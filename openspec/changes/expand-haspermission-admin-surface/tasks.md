# Tasks: Expand HasPermission to Admin Surface

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~150-200 |
| 400-line budget risk | Low |
| Chained PRs recommended | No |
| Suggested split | Single PR (3 revertible wave commits) |
| Delivery strategy | auto-chain |
| Chain strategy | stacked-to-main |

Decision needed before apply: No
Chained PRs recommended: No
Chain strategy: stacked-to-main
400-line budget risk: Low

### Suggested Work Units

| Unit | Goal | Base | Notes |
|------|------|------|-------|
| 1 | Wave 1: Departamentos, Auditoría, Configuración | main | 3 controllers, 13 HasPerm, 1 import each, 13 reflection facts |
| 2 | Wave 2: Integraciones, Respaldos | main | 2 controllers, 13 HasPerm, 1 import each, 13 reflection facts |
| 3 | Wave 3: Roles + Permisos (granular) | main | 2 controllers, 8 HasPerm (5 distinct), Delete action already exists |

## Phase 1 — Wave 1: Departamentos, Auditoría, Configuración

- [x] 1.1 RED: Add reflection tests asserting `[HasPermission]` on 13 actions (Departamentos ×7, Auditoría ×3, Configuración ×3)
- [x] 1.2 GREEN: Add `using DocFlow.Application.Common.Authorization` + `[HasPermission]` to AdminDepartamentos, AdminAuditoria, AdminConfiguracion
- [x] 1.3 REFACTOR: Full suite pass; reflection confirms 13 attributes; class-level auth unchanged
- [x] 1.4 Test: Admin-without-permission → 403 unit tests for 3 controllers (follow AdminUsuarios pilot pattern)

## Phase 2 — Wave 2: Integraciones, Respaldos

- [x] 2.1 RED: Add reflection tests asserting `[HasPermission]` on 13 actions (Integraciones ×3, Respaldos ×10)
- [x] 2.2 GREEN: Add import + `[HasPermission]` to AdminIntegracionesController (3), AdminRespaldosController (10)
- [x] 2.3 REFACTOR: Full suite pass; reflection confirms 13 attributes; wave-2 controllers verified
- [x] 2.4 Test: Admin-without-permission → 403 unit tests for 2 controllers

## Phase 3 — Wave 3: Roles + Permisos (Granular, Higher Risk)

- [x] 3.1 RED: Add reflection tests for 8 HasPermission facts (5 distinct perms on RolesController ×7 actions, PermisosController ×1)
- [x] 3.2 GREEN: Add import + `[HasPermission]` to RolesController (5 perms: ver, crear, editar, eliminar, permisos) — Delete action already implemented
- [x] 3.3 GREEN: Add `[HasPermission("admin.roles.ver")]` to PermisosController.GetAll (import already present)
- [x] 3.4 REFACTOR: Full suite pass; verify 5 distinct perms coexist with existing `[Authorize]` + `[RequireMfa]`
- [x] 3.5 Test: Deny-path integration test via WebApplicationFactory (admin without specific perm → 403)
- [x] 3.6 Test: Admin-without-permission → 403 unit tests for RolesController + PermisosController

## Phase 4 — Spec & Rollback Verification

- [x] 4.1 Verify 7 delta specs match final HasPermission values on every action
- [x] 4.2 Confirm each wave commit is independently revertible (git revert per commit)
