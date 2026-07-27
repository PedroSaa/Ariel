# Proposal: Stabilize Admin Departamentos

## Intent

The Admin Departamentos module has 7 drifts between frontend and backend — including a critical 405 runtime error on activar/desactivar — plus zero test coverage across all three layers (Application, API, UI). This change aligns the frontend with the existing backend contract, adds regression safety nets, and conforms the page to project conventions (React Hook Form + Zod). No backend behavior changes.

## Scope

### In Scope
- Fix HTTP verb drift: activar/desactivar POST→PUT in `adminDepartamentosApi.ts`
- Fix `ActualizarDepartamentoData`: make `nombre`/`codigo` required (match FluentValidation)
- Add `creadoEn` to frontend `DepartamentoAdminDto` type
- Add 9 test files: 8 Application handler/validator tests + 1 API controller test
- Add UI page test following `AdminUsuariosPage.test.tsx` pattern
- Refactor `AdminDepartamentosPage` form to React Hook Form + Zod
- Add `?activo=` filter dropdown to departamentos list page

### Out of Scope
- AutoMapper profiles (Drift #6 — pure refactor with no user impact, deferred)
- `getDepartamento` endpoint integration (Drift #7 — no current UI need)
- Backend code changes (all drifts are frontend or test-only)
- Other admin modules (usuarios, proveedores, roles)
- Visual/design overhaul of the department page

## Capabilities

### New Capabilities
None — stabilization of existing functionality, no new spec-level behavior.

### Modified Capabilities
None — backend contract already matches the spec; frontend changes only align implementation. Spec is accurate and unchanged.

## Approach

Three delivery slices, ordered by user impact:

1. **Fix broken behavior** (drifts 1-2, 3 as side effect): verb change + required fields + `creadoEn` type. Highest user impact, lowest risk. 3-5 line changes in API layer.
2. **Add tests** (9 new files): Application handler/validator tests (8 files) + API controller test (1 file) + UI page test (1 file). Follow proven patterns from AdminUsuarios.
3. **Conform to conventions** (drifts 4-5): RHF+Zod form refactor + `?activo=` filter dropdown.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `ui/src/lib/api/admin/adminDepartamentosApi.ts` | Modified | Fix verb drift, required fields, `creadoEn` |
| `ui/src/pages/admin/AdminDepartamentosPage.tsx` | Modified | RHF+Zod form, activo filter |
| `ui/src/types/admin/departamentos.ts` | Modified | Add `creadoEn` field |
| `api/**/Admin/Departamentos/**/*Tests.cs` | New | 9 test files across Application + API |
| `ui/src/pages/admin/AdminDepartamentosPage.test.tsx` | New | UI page test |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| activar/desactivar currently broken (405) | Certain | Fix is 2-char change (POST→PUT), trivially correct |
| RHF+Zod refactor breaks existing form behavior | Low | Tests written before refactor; API contract doesn't change |
| New tests flaky due to test infra differences | Low | Follow exact pattern from AdminUsuarios tests (proven pattern) |

## Rollback Plan

`git revert` the change commit. All changes are additive (new test files) or line-localized fixes in the API/frontend layer. No DB migrations, no config changes, no data loss.

## Dependencies

- Existing test patterns from `AdminUsuarios` (reference for new test files)
- RHF+Zod already configured in the project (no new setup needed)

## Success Criteria

- [ ] activarDepartamento sends PUT → 200, not 405
- [ ] actualizarDepartamento sends `nombre` AND `codigo` as required strings
- [ ] Frontend `DepartamentoAdminDto` includes `creadoEn`
- [ ] All 9 new test files pass (8 Application + 1 API + 1 UI)
- [ ] AdminDepartamentosPage form uses React Hook Form + Zod with client-side validation
- [ ] Page has a filter control for `?activo=` and passes it to the API call
- [ ] Existing tests unaffected (no backend behavior changed)
