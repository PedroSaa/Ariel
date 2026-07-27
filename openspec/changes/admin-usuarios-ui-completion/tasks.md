# Tasks: Completar superficie UI de Admin Usuarios

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~150 |
| 400-line budget risk | Low |
| Chained PRs recommended | No |
| Suggested split | Single PR |
| Delivery strategy | single-pr |
| Chain strategy | size-exception |

Decision needed before apply: No
Chained PRs recommended: No
Chain strategy: size-exception
400-line budget risk: Low

## Phase 1: API Layer — `adminUsuariosApi.ts`

- [x] 1.1 Add `rut: string` to `UsuarioAdminDto`, `departamentoId?: string` to `ListUsuariosParams`, `rut: string` to `CrearUsuarioData`
- [x] 1.2 Add `bloquearUsuario(id: string): Promise<void>` calling `http.put('/admin/usuarios/${id}/bloquear')`
- [x] 1.3 Pass `filters.departamentoId` in `getUsuarios()` params serialization

## Phase 2: Page Component — `AdminUsuariosPage.tsx`

- [x] 2.1 Import `bloquearUsuario` and `getDepartamentosCatalogo`; add filter state and include in `queryKey: ['admin', 'usuarios', page, filters]`
- [x] 2.2 Add `useQuery(['catalogos', 'departamentos'], getDepartamentosCatalogo)` and `bloquearMut` mutation
- [x] 2.3 Add filter bar: rol `<select>`, departamento `<select>` from catalog, activo `<Toggle>`
- [x] 2.4 Add RUT column (`<th>` + `<td>`) and "Bloquear" button with `window.confirm` in table
- [x] 2.5 Add RUT `<input>` in create modal; show RUT as read-only text in edit modal
- [x] 2.6 Replace departamento placeholder with real `<select>` from catalog query; show placeholder + tooltip on error

## Phase 3: Tests — `AdminUsuariosPage.test.tsx`

- [x] 3.1 Add `rut` to test fixtures; add `bloquearUsuario` to `vi.mock`; mock `getDepartamentosCatalogo`
- [x] 3.2 Test: RUT column renders; departamento filter populated from catalog
- [x] 3.3 Test: bloquear with confirm calls mutation; bloquear with cancel does NOT call
- [x] 3.4 Test: catalog offline shows placeholder text

## Implementation Order

Start with API layer (adds RUT/bloquear/departamentoId contracts) → page component (consumes new contracts, adds UI) → tests (verify new behavior). Each phase depends on the previous. Single-commit or sequential commits within a single PR.

## Review Workload Forecast

- Estimated changed lines: ~150
- 400-line budget risk: Low
- Chained PRs recommended: No
- Delivery strategy: single-pr
- Decision needed before apply: No

## Next Step

Ready for implementation (sdd-apply). Single PR, no chaining needed.
