# Proposal: UX Admin — Searchable Combobox + Icon Action Buttons

## Intent

Admin pages use native `<select>` elements (no search/filter) and text label buttons ("Editar", "Eliminar", etc.) in action columns. This creates a clunky UX — role/department dropdowns with 10+ items require scrolling, and text buttons clutter dense tables. The change makes selects searchable and replaces action text with icon-only buttons with tooltips.

## Scope

### In Scope
- **Searchable combobox**: Replace 4 native `<select>` elements in `AdminUsuariosPage.tsx` (filter × 2, form × 2) with a searchable dropdown
- **Icon action buttons**: Replace text button labels in action columns across all 7 admin pages with icon-only buttons + tooltips
- **2 new components**: `SearchableSelect` (generic combobox), `IconButton` (icon-only button with Tooltip)

### Out of Scope
- No changes to DataGrid organism (admin tables stay raw `<table>`)
- No external UI library installs (keep zero-dep convention)
- No backend changes — this is frontend-only
- No changes to Select.tsx atom (leave as-is for forms that don't need search)

## Capabilities

### New Capabilities
- `searchable-select`: Generic combobox with text input, filtered dropdown, keyboard navigation, click-outside close
- `icon-button`: Icon-only button wrapping Button + Icon + Tooltip with accessible labels

### Modified Capabilities
- `admin-user-management`: UI requirements for searchable combobox on role/department selects
- `ui-layout-system`: IconButton integrated into admin action column layouts

## Approach

### SearchableCombobox
Create `SearchableSelect.tsx` as a molecule generalizing the `UserSearchSelect.tsx` pattern: text input → client-side filter → dropdown → keyboard nav (arrows, enter, esc) → click-outside close. Replace native `<select>` in both filter bar and modal form of `AdminUsuariosPage.tsx`.

### IconButton
Create `IconButton.tsx` composing `Button` (ghost variant) + `Icon` + `Tooltip`. Define a mapping: `Editar→edit, Eliminar→trash, Ver→eye, Descargar→download, Restaurar→refresh-cw, etc.`. Apply across all 7 admin pages in their action columns.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `ui/src/components/molecules/SearchableSelect.tsx` | **New** | Generic combobox molecule |
| `ui/src/components/atoms/IconButton.tsx` | **New** | Icon + tooltip button atom |
| `ui/src/components/atoms/Icon.tsx` | None | All icons already exist |
| `ui/src/pages/admin/AdminUsuariosPage.tsx` | Modified | 4 selects → SearchableSelect; action text → IconButton |
| `ui/src/pages/admin/AdminDepartamentosPage.tsx` | Modified | Action text → IconButton |
| `ui/src/pages/admin/AdminRolesPage.tsx` | Modified | Action text → IconButton |
| `ui/src/pages/admin/AdminConfiguracionPage.tsx` | Modified | Action text → IconButton |
| `ui/src/pages/admin/AdminAuditoriaPage.tsx` | Modified | Action text → IconButton |
| `ui/src/pages/admin/AdminIntegracionesPage.tsx` | Modified | Action text → IconButton |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Modified | Action text → IconButton |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| SearchableSelect breaks existing form state | Low | Keep same `value`/`onChange` interface; test each replacement |
| Missing icons for action labels | Low | Icon.tsx has all needed icons per exploration |
| Tooltip not visible on mobile | Med | Use `aria-label` as fallback; tooltip on focus as well |
| Keyboard nav regression | Low | Follow existing UserSearchSelect pattern; test arrows/enter/esc |

## Rollback Plan

Revert each admin page file independently. Keep `SearchableSelect.tsx` and `IconButton.tsx` but undo imports and replacements per page. Each page is a separate file — no cross-cutting breaks.

## Dependencies

- None. Zero external dependencies. All icons exist in `Icon.tsx`. Pattern exists in `UserSearchSelect.tsx`.

## Success Criteria

- [ ] SearchableSelect renders, filters options on type, selects via click/keyboard, closes on outside click
- [ ] All 4 native `<select>` in AdminUsuariosPage are replaced — no `<select>` elements remain
- [ ] All 7 admin pages show icon-only action buttons with matching tooltips on hover/focus
- [ ] Existing form submission still works (same value/onChange contract)
- [ ] No regressions in existing admin functionality (filter, CRUD, pagination)
