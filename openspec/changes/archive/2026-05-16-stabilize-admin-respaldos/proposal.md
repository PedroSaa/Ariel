# Proposal: Stabilize Admin Respaldos

## Intent

Three bugs break the backup trigger: frontend calls `POST /admin/respaldos` but backend serves `/trigger` (404 at runtime); frontend `RespaldoDto` lacks `tamanioBytes` and `ruta`; spec documents wrong trigger path. Zero test coverage. Align frontend, spec, and add regression safety nets.

## Scope

### In Scope
- Fix `triggerRespaldo()` URL → `/admin/respaldos/trigger`
- Add `tamanioBytes`, `ruta` to frontend `RespaldoDto`
- Add size + path columns to backup table
- Fix spec trigger path
- 4 test files: 2 handler, 1 controller, 1 UI page

### Out of Scope
- Real backup engine (upload, storage, encryption)
- Download/delete/resume endpoints
- Other admin modules
- Backend behavior changes

## Capabilities

### New Capabilities
None.

### Modified Capabilities
- `admin-respaldos`: trigger path corrected from `POST /api/admin/respaldos` to `POST /api/admin/respaldos/trigger`

## Approach

Two delivery slices:

1. **Fix drift**: frontend URL (`/admin/respaldos` → `/trigger`), DTO fields (`tamanioBytes`, `ruta`), table columns, spec path. Frontend + spec only. No backend changes. Trigger currently returns 404 — highest user impact.

2. **Add tests**: 2 Application handler tests (TriggerRespaldo, ListRespaldos), 1 API controller test, 1 UI page test. Follow established patterns from `AdminUsuarios` and `AdminDepartamentos`.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `ui/src/lib/api/admin/adminRespaldosApi.ts` | Modified | Fix trigger URL, add DTO fields |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Modified | Add size + path columns |
| `openspec/specs/admin-respaldos/spec.md` | Modified | Fix trigger path in scenarios |
| `api/**/Respaldos/**/*HandlerTests.cs` (×2) | New | Application handler tests |
| `api/**/AdminRespaldosControllerTests.cs` | New | Controller integration test |
| `ui/.../AdminRespaldosPage.test.tsx` | New | UI page test |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| JSON field name mismatch | Low | ASP.NET serializes camelCase by default — matches TS naming |

## Rollback Plan

`git revert` the change commit. All changes line-localized or additive (test files). No DB migrations, no config, no data loss.

## Dependencies

- Test patterns from `AdminUsuarios` (Application + Controller + UI)
- Spec format from existing `admin-respaldos/spec.md`

## Success Criteria

- [ ] `triggerRespaldo()` sends `POST /admin/respaldos/trigger` → 201
- [ ] Frontend `RespaldoDto` includes `tamanioBytes` and `ruta`
- [ ] Table renders size and path columns
- [ ] Spec shows `POST /api/admin/respaldos/trigger`
- [ ] All 4 test files pass
- [ ] Existing tests unaffected
