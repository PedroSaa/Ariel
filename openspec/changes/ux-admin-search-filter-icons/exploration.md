# Exploration: UX Admin — Searchable Combobox + Icon Action Buttons

## Current State

### Stack Context
- **React 19** + Vite + TypeScript, **Tailwind CSS 3**, no external UI libraries (no shadcn/ui, no Material UI)
- Custom atomic design component library at `ui/src/components/atoms/`, `molecules/`, `organisms/`
- Admin pages use **raw `<table>` elements**, NOT the reusable `DataGrid` organism
- Forms use **native `<select>` elements**, NOT the custom `Select` atom
- The `Icon` atom component exists with built-in SVG paths but is used ONLY in `SearchBar.tsx`

### Combobox / Select Search
All admin pages use native `<select>` elements for dropdowns. None support search/filter:

| Page | Location | Select Type | Options |
|------|----------|-------------|---------|
| `AdminUsuariosPage.tsx` | L286-305 (filter) | Native `<select>` for **roles** | Roles catalog |
| `AdminUsuariosPage.tsx` | L307-325 (filter) | Native `<select>` for **departamentos** | Departamentos catalog |
| `AdminUsuariosPage.tsx` | L481-495 (modal form) | Native `<select>` for **rol** | Roles catalog |
| `AdminUsuariosPage.tsx` | L498-516 (modal form) | Native `<select>` for **departamentoId** | Departamentos catalog |

AdminDepartamentosPage and AdminRolesPage do NOT have role/department combobox assignments in their modals or filters.

### Action Column Text Buttons
Every admin page that shows a table uses text-based action buttons:

| Page | Actions (text) |
|------|---------------|
| `AdminUsuariosPage.tsx` (L374-401) | Editar, Desactivar/Activar, Bloquear, Restablecer contraseña |
| `AdminDepartamentosPage.tsx` (L218-236) | Editar, Desactivar/Activar, Eliminar |
| `AdminRolesPage.tsx` (L361-384) | Editar, Eliminar |
| `AdminConfiguracionPage.tsx` (L365-371) | Editar (general table only) |
| `AdminAuditoriaPage.tsx` (L184-188) | Ver detalle |
| `AdminIntegracionesPage.tsx` (L128-133) | Editar configuración |
| `AdminRespaldosPage.tsx` (L171-198) | Ver historial, Descargar, Restaurar |

### Icon Library
- **NO external icon library** (no lucide-react, heroicons, etc. in `package.json`)
- **`Icon.tsx` atom already exists** at `ui/src/components/atoms/Icon.tsx` with built-in SVG paths
- Icons available relevant to actions: `edit`, `trash`, `eye`, `download`, `refresh-cw`, `plus`, `x`, `check`, `search`, `chevron-down`
- Only 1 usage across the entire app: `SearchBar.tsx` imports `Icon`

### Existing Searchable Combobox Pattern
- **`UserSearchSelect.tsx`** at `ui/src/components/molecules/UserSearchSelect.tsx` — a combobox-style molecule that searches users by name/email
- Uses: text input + dropdown + client-side filtering + click-outside to close
- This is the EXACT pattern to follow for a generic `SearchableSelect`

### Existing Select Component
- `Select.tsx` atom exists but is a thin wrapper around `<select>` with NO search support
- It's NOT used in any admin page — they use raw `<select>` directly

### Existing DataGrid
- `DataGrid.tsx` organism exists with `ColumnDef<T>`, sort, selection, expanded rows
- NOT used in any admin page — they use raw `<table>` elements

---

## Affected Areas

### For Searchable Combobox
- `ui/src/components/atoms/Select.tsx` — current atom (no search, consider upgrading or creating new component)
- `ui/src/components/molecules/UserSearchSelect.tsx` — existing combobox pattern to replicate or generalize
- `ui/src/pages/admin/AdminUsuariosPage.tsx` — 4 native `<select>` instances (2 filters + 2 form) for roles and departamentos

### For Icon Action Buttons
- `ui/src/components/atoms/Icon.tsx` — existing icon atom (already has needed icons)
- `ui/src/components/atoms/Button.tsx` — existing button atom (needs icon integration support)
- `ui/src/pages/admin/AdminUsuariosPage.tsx` — 4-5 action buttons per row
- `ui/src/pages/admin/AdminDepartamentosPage.tsx` — 3 action buttons per row
- `ui/src/pages/admin/AdminRolesPage.tsx` — 2 action buttons per row
- `ui/src/pages/admin/AdminConfiguracionPage.tsx` — 1 action button per row
- `ui/src/pages/admin/AdminAuditoriaPage.tsx` — 1 action button per row
- `ui/src/pages/admin/AdminIntegracionesPage.tsx` — 1 action button per row
- `ui/src/pages/admin/AdminRespaldosPage.tsx` — 3 action buttons per row

---

## Approaches

### Approach A: Searchable Combobox — New `SearchableSelect` Molecule

Create a new generic `<SearchableSelect>` molecule (following the `UserSearchSelect` pattern) that:
- Renders a text input
- Shows a filtered dropdown of options on focus/type
- Supports the same API as `<select>` (value, onChange, options)
- Falls back gracefully when options aren't available
- Replaces the 4 native `<select>` instances in `AdminUsuariosPage.tsx`

**Pros:**
- Reusable across the app
- No external dependencies
- Follows existing `UserSearchSelect` pattern
- Clean separation of concerns

**Cons:**
- Need to implement keyboard navigation (arrows, enter, escape)
- Slightly more complex than a library

**Effort:** Medium

### Approach B: Searchable Combobox — Upgrade `Select` Atom

Modify the existing `Select.tsx` atom to support a `searchable` prop that adds filtering.

**Pros:**
- One component to rule all selects
- Backward compatible

**Cons:**
- Mixes native `<select>` (for simple cases) with custom dropdown (for searchable)
- The current `Select` atom isn't even used in admin pages — they use raw `<select>`
- Would need significant refactoring of the atom's API

**Effort:** Medium

### Approach C: Searchable Combobox — Use cmkd or Downshift

Install an external library like `cmdk` (Radix's command menu) or Downshift.

**Pros:**
- Battle-tested accessibility and keyboard nav
- Polymorphic component options

**Cons:**
- **Breaks the project convention** of zero external UI component libraries
- Adds 1+ dependencies
- Learning curve for a simple pattern
- Overkill for simple select-with-search

**Effort:** Low (but high convention violation)

### Recommendation (Combobox): **Approach A** — New `SearchableSelect` molecule

---

### Approach 1: Icon Actions — Create `IconButton` Atom + Replace Text

Create a new `<IconButton>` atom that wraps `<button>` + `<Icon>`, with Tooltip for the action label. Then replace the `<button>` text in each admin page's action column.

**Pros:**
- Reusable component
- Follows atomic design (new atom)
- Leverages existing `Icon` and `Tooltip` atoms
- Each page change is localized and surgical

**Cons:**
- Need to touch 7 files (but each change is small)

**Effort:** Low-Medium

### Approach 2: Icon Actions — Migrate Admin Tables to `DataGrid`

Move all admin tables from raw `<table>` to the `DataGrid` organism, and add icon renderers in the action column via `ColumnDef.render`.

**Pros:**
- Reuses existing DataGrid component
- Gets sorting, selection, responsive columns for free
- More scalable for future features

**Cons:**
- **Massive refactor** across all admin pages
- Each page has unique styling/layout in the table
- Backend pagination formats differ (some use `{items, total, page}`, others return arrays directly)
- High risk of regression

**Effort:** High

### Approach 3: Icon Actions — Inline Change Only (no new component)

Replace `<button>Editar</button>` with `<button><Icon name="edit"/></button>` directly in each file without creating a reusable component.

**Pros:**
- Fastest to implement
- No component design overhead

**Cons:**
- No reusability
- Inconsistent tooltip handling
- Missed opportunity for pattern consolidation
- Harder to maintain

**Effort:** Low (but low quality)

### Recommendation (Icons): **Approach 1** — Create `IconButton` atom + surgical replacements

---

## Recommendation Summary

1. **Searchable Combobox**: Create `ui/src/components/molecules/SearchableSelect.tsx` as a generic combobox following the `UserSearchSelect` pattern. Replace the 4 native `<select>` elements in `AdminUsuariosPage.tsx`.

2. **Icon Action Buttons**: Create `ui/src/components/atoms/IconButton.tsx` that composes `<Button>` + `<Icon>` with an accessible `Tooltip`. Then replace text buttons in all 7 admin page tables with `<IconButton name="edit" tooltip="Editar" />`.

---

## Risks

- **No existing icon button pattern**: The `Button` atom may need props for `iconOnly` or `iconPosition` to support icon buttons properly. Check `Button.tsx` before implementing.
- **Tooltip positioning in action columns**: Dense action columns with multiple icon buttons may cause tooltip overlap. Consider a hover delay or top-positioned tooltips.
- **Keyboard navigation in SearchableSelect**: The `UserSearchSelect` pattern lacks keyboard arrow navigation and Enter/Escape handling. A generic version must add this.
- **Backward compatibility**: The `Select` atom and `Button` atom must remain backward compatible.
- **Test files**: Each admin page has a `.test.tsx` companion. Tests may need updates if action buttons change from text to icon selectors.

## Key Findings

1. **The `Icon` component already has all needed icons**: `edit`, `trash`, `eye`, `download`, `x`, `check`, `refresh-cw`, `plus`, `chevron-down`. NO need to install lucide-react or any icon library.

2. **Existing pattern to follow**: `UserSearchSelect.tsx` at `ui/src/components/molecules/UserSearchSelect.tsx` is the exact searchable combobox pattern — just needs to be generalized.

3. **Admin tables use raw HTML**: None use the reusable `DataGrid` component. All action columns are inline text buttons.

4. **No external UI component libraries** are used in the project. Adding one would be a significant convention break.

5. **Only 1 admin page needs the combobox change**: `AdminUsuariosPage.tsx` (4 instances). The other admin pages don't have role/department selects.

6. **Icons need to be strategy-first**: Use a `Tooltip` wrapper so that icon-only buttons remain accessible — users need to know what the icon means.
