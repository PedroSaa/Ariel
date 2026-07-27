# Proposal: Stabilize Admin Auditoría

## Intent

Backend audit API endpoints work correctly, but the UI is broken by `PagedResult<T>` field name drift (`totalCount`/`pageNumber`/`pageSize` vs canonical `total`/`page`/`totalPaginas`) and a missing `detalle` on the frontend DTO. Zero handler tests. Goal: align frontend with backend, add coverage, consolidate paging.

## Scope

### In Scope
1. Fix `PagedResult<T>` fields in `adminAuditoriaApi.ts` to match canonical backend
2. Add `detalle?: string` to UI `RegistroAuditoriaDto`
3. Fix pagination UI field usage in `AdminAuditoriaPage.tsx`
4. Unit tests for `ListAuditoriaQueryHandler` and `GetAuditoriaQueryHandler`
5. Extract shared `PagedResult<T>` to `Application.Common` (all admin modules use one type)

### Out of Scope
- `Guid.Empty` fix in audit handlers (pre-existing)
- Connecting unused `getRegistroAuditoria` endpoint
- Firmas module's separate `PagedResult<T>` (deferred)
- Other admin modules

## Capabilities

No new or changed capabilities — pure fix + coverage.

## Approach

1. **UI PagedResult**: Replace inline type with canonical `{ items, total, page, totalPaginas }`. Extract shared `PagedResult<T>` to `ui/src/types/api.ts`.
2. **detalle**: Add optional `detalle?: string` to `RegistroAuditoriaDto`.
3. **Pagination UI**: `data.totalCount` → `data.total`, next guard uses `data.totalPaginas`.
4. **Handler tests**: xUnit + Moq under `Application.Tests/Admin/Auditoria/`. Cover: list with filters, empty list, get found, get not found.
5. **Backend**: Move `PagedResult<T>` from `Admin.Usuarios.DTOs` to `Application.Common`. Update all admin handler imports. Leave Firmas untouched.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `ui/.../adminAuditoriaApi.ts` | Modified | Fix PagedResult fields, add detalle |
| `ui/src/types/api.ts` | New | Canonical shared PagedResult<T> |
| `ui/.../AdminAuditoriaPage.tsx` | Modified | Use correct pagination fields |
| `api/.../Application.Common/PagedResult.cs` | New | Canonical shared type |
| `api/.../Admin/Usuarios/DTOs/PagedResult.cs` | Removed | Replaced by shared |
| `api/.../Admin/Auditoria/Queries/` | Modified | Update PagedResult import |
| `api/.../Application.Tests/Admin/Auditoria/` | New | Handler unit tests |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Firmas PagedResult import collision | Low | Firmas explicitly left untouched |
| Missing import updates for canonical type | Low | Grep all namespaces before removing old file |
| JSON field name mismatch | Low | ASP.NET Core camelCase default matches |

## Rollback Plan

Revert all changed files. Backend is fully functional — reverting restores broken UI, no data loss.

## Dependencies

None — self-contained.

## Success Criteria

- [ ] `AdminAuditoriaPage` shows correct pagination; next/previous works
- [ ] `detalle` present in API responses on UI DTO
- [ ] Handler tests pass: list (with filters, empty), get (found, not found)
- [ ] Backend builds with shared `PagedResult<T>` from `Application.Common`
- [ ] Existing admin modules build and work with shared type
