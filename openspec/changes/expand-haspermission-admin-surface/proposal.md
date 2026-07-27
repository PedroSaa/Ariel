# Proposal: Expand HasPermission to Admin Surface

## Intent

Expand the proven `[HasPermission]` pilot from `AdminUsuariosController` to 7 additional Seguridad/Administración controllers. `[Authorize(Roles="Administrador")]` stays as fallback — no breaking changes, no broad migration.

## Scope

### In Scope
- Add `[HasPermission]` attributes to all actions in 7 controllers: Departamentos, Auditoría, Configuración, Integraciones, Respaldos, Roles, Permisos
- Integration tests proving allow + deny for each new permission
- Delta specs updating auth requirements in all 7 affected domain specs
- Update `permission-management` spec documenting expanded coverage

### Out of Scope
- Controllers outside Seguridad/Administración remain role-gated
- Permission seed changes (all 15 admin permissions already seeded in `connect-rbac-source-of-truth`)
- UI or frontend changes
- Removing or weakening existing `[Authorize(Roles="Administrador")]`

## Capabilities

### New Capabilities
None.

### Modified Capabilities
- `permission-management`: Expand `[HasPermission]` coverage requirement to include all admin controllers (Departamentos, Auditoría, Configuración, Integraciones, Respaldos, Roles, Permisos)

## Approach

3 delivery waves matching risk tiers from exploration:

| Wave | Controllers | Risk | Permission |
|------|-------------|------|------------|
| 1 | Departamentos, Auditoría, Configuración | Low | `admin.departamentos`, `admin.auditoria.ver`, `admin.configuracion` |
| 2 | Integraciones, Respaldos | Medium | `admin.integraciones`, `admin.respaldos` |
| 3 | Roles, Permisos | Higher | `admin.roles.{ver,crear,editar,eliminar,permisos}` |

Each wave: add `[HasPermission]` attribute to each action → update integration tests to assert permission checking → update domain spec → verify all tests pass.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `AdminDepartamentosController` | Modified | +`[HasPermission("admin.departamentos")]` on all 7 actions |
| `AdminAuditoriaController` | Modified | +`[HasPermission("admin.auditoria.ver")]` on all 4 actions |
| `AdminConfiguracionController` | Modified | +`[HasPermission("admin.configuracion")]` on all 3 actions |
| `AdminIntegracionesController` | Modified | +`[HasPermission("admin.integraciones")]` on all 4 actions |
| `AdminRespaldosController` | Modified | +`[HasPermission("admin.respaldos")]` on all 12 actions |
| `RolesController` | Modified | +5 granular permissions (ver/crear/editar/eliminar/permisos) |
| `PermisosController` | Modified | +`[HasPermission("admin.roles.ver")]` (read-only, reuses existing) |
| `*ControllerTests.cs` (7 files) | Modified | Add deny scenarios per HasPermission pattern from pilot |
| `openspec/specs/*/spec.md` (7 specs) | Modified | Update auth requirement lines |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| 403 false positives if permission missing from role | Low | Administrador role already owns all `admin.*` permissions in seed |
| Grant drift if seed modified independently | Low | Define exact permission constants in code — seed stays in sync |

## Rollback Plan

Revert per wave: `git revert <wave-commit>`, remove `[HasPermission]` attribute from affected controllers, restore test assertions. Each wave is independently revertible without affecting other controllers.

## Dependencies

- `connect-rbac-source-of-truth` pilot (completed) — provides `[HasPermission]` handler, seed data, and test pattern
- `permission-management` spec — already defines `[HasPermission]` behavior

## Success Criteria

- [ ] All 7 controllers have `[HasPermission]` attribute on every action
- [ ] Integration tests in each `*ControllerTests.cs` prove allow (free via existing `[Authorize]` coverage) AND explicit deny for non-Administrador user without the permission
- [ ] All 1080+ existing tests pass unchanged
