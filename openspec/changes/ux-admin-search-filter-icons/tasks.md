# Tasks: UX Admin — Searchable Combobox + Icon Action Buttons

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~250 (new: ~150, modified: ~100) |
| 400-line budget risk | Low |
| Chained PRs recommended | No |
| Suggested split | Single PR |
| Delivery strategy | auto-chain |
| Chain strategy | stacked-to-main |

Decision needed before apply: No
Chained PRs recommended: No
Chain strategy: stacked-to-main
400-line budget risk: Low

### Suggested Work Units

| Unit | Goal | Notes |
|------|------|-------|
| 1 | Foundation (SearchableSelect + IconButton + exports) | No deps, base for all replacements |
| 2 | AdminUsuariosPage: selects + action buttons | Depends on Unit 1; includes test updates |
| 3 | Remaining 6 admin pages: icon button swaps | Depends on IconButton; pages are independent |

## Phase 1: Foundation

- [x] 1.1 Create `ui/src/components/molecules/SearchableSelect.tsx` — generic `<T>` combobox with keyboard nav (↓↑→Esc), ARIA combobox/listbox/option, inline dropdown `z-50`, controlled `value`/`onChange`, `allLabel` for filter selects
- [x] 1.2 Create `ui/src/components/atoms/IconButton.tsx` — atom composing `Button(ghost|danger|secondary, sm)` + `Icon` + `Tooltip`, square override `h-9 w-9 p-0 shrink-0`, `aria-label` from tooltip, support `disabledTooltip?: string` for disabled-with-reason scenarios
- [x] 1.3 Export both from `ui/src/components/{atoms,molecules}/index.ts`

## Phase 2: AdminUsuariosPage — Core

- [x] 2.1 Replace 4 native `<select>` (filter rol, filter depto, form rol, form deptoId) with `<SearchableSelect>` in `AdminUsuariosPage.tsx`; filter selects use `allLabel`, form selects use `watch`/`setValue` per RHF pattern
- [x] 2.2 Replace 5 text action buttons (Editar, Activar/Desactivar, Bloquear, Restablecer contraseña) with `<IconButton>` using correct icon/tooltip/variant per icon mapping

## Phase 3: Remaining admin pages — Surgical replacements

- [x] 3.1 `AdminDepartamentosPage.tsx`: 3 text actions → IconButton (Editar=edit, toggle=x/check, Eliminar=trash danger)
- [x] 3.2 `AdminRolesPage.tsx`: 2 text actions → IconButton (Editar=edit, Eliminar=trash danger with `disabledTooltip` for system roles)
- [x] 3.3 `AdminConfiguracionPage.tsx`: 1 text action → IconButton (Editar=edit)
- [x] 3.4 `AdminAuditoriaPage.tsx`: 1 text action → IconButton (Ver detalle=eye)
- [x] 3.5 `AdminIntegracionesPage.tsx`: 1 text action → IconButton (Editar config=settings)
- [x] 3.6 `AdminRespaldosPage.tsx`: 3 text actions → IconButton (Ver historial=clock, Descargar=download, Restaurar=refresh-cw)

## Phase 4: Testing

- [x] 4.1 Write SearchableSelect unit tests: renders options, filters on input, keyboard ↓↑EnterEsc, click-outside close, empty/no-options state, ARIA attributes presence, disabled interaction prevention
- [x] 4.2 Write IconButton unit tests: renders SVG icon, tooltip on hover/focus, onClick fires, disabled blocks click + hides tooltip, aria-label matches tooltip
- [x] 4.3 Update `AdminUsuariosPage.test.tsx`: replace text queries (`getAllByText('Bloquear')`) with role queries (`getAllByRole('button', {name: /bloquear/i})`); adjust `getAllByText('TI')` test for SearchableSelect (combobox input vs option text)
