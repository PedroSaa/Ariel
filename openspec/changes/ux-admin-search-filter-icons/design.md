# Design: UX Admin — Searchable Combobox + Icon Action Buttons

## Technical Approach

Two new components + surgical replacements across 7 admin pages. **SearchableSelect** generalizes the `UserSearchSelect` pattern into a generic combobox. **IconButton** composes `Button` + `Icon` + `Tooltip` into an accessible icon-only action trigger. Replacements touch no backend, no external deps, no `DataGrid`.

| Component | Based on | Location |
|-----------|----------|----------|
| SearchableSelect | `UserSearchSelect.tsx` pattern | `ui/src/components/molecules/SearchableSelect.tsx` |
| IconButton | `Button.tsx` + `Icon.tsx` + `Tooltip.tsx` | `ui/src/components/atoms/IconButton.tsx` |

---

## Architecture Decisions

### Decision: SearchableSelect as controlled generic molecule

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Upgrade `Select` atom | Mixes native/custom; atom already unused here | Rejected |
| Install `cmdk`/Downshift | Breaks zero-dep convention | Rejected |
| **New `SearchableSelect<T>`** | Reusable, follows existing pattern, generic | **Adopted** |

**Rationale**: Generic on `T` avoids coupling to any domain type. Same `value`/`onChange` contract as native `<select>` for drop-in replacement. RHF integration uses `watch`/`setValue` (already the pattern for `departamentoId` on line 501).

### Decision: IconButton as atom composing Button + Icon + Tooltip

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Inline icon in each page | No reusability, inconsistent tooltips | Rejected |
| DataGrid migration | Massive refactor, high regression risk | Rejected |
| **New `IconButton` atom** | Reusable, follows atomic design, leverages existing atoms | **Adopted** |

**Rationale**: Uses Button `ghost` variant + `sm` size with square override (`h-9 w-9`). Tooltip wraps for accessible label. Each page replacement is a 1-line change from `<button>Editar</button>` to `<IconButton name="edit" tooltip="Editar" />`.

---

## Data Flow

```
SearchableSelect flow:

User types → input onChange → setInputValue → filter(options, inputValue) → setFiltered
            → setOpen(true) → dropdown renders filtered list
Keyboard ↓/↑ → setHighlightedIndex
Enter → onChange(highlightedOption) → setOpen(false) → setInputValue('')
Escape → setOpen(false)
Tab/blur → setOpen(false)
Click-outside → setOpen(false)
```

---

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `ui/src/components/molecules/SearchableSelect.tsx` | **Create** | Generic combobox molecule |
| `ui/src/components/atoms/IconButton.tsx` | **Create** | Icon-only button atom |
| `ui/src/components/molecules/index.ts` | Modify | Export SearchableSelect |
| `ui/src/components/atoms/index.ts` | Modify | Export IconButton |
| `ui/src/pages/admin/AdminUsuariosPage.tsx` | Modify | 4 selects → SearchableSelect; text actions → IconButton |
| `ui/src/pages/admin/AdminDepartamentosPage.tsx` | Modify | 3 text actions → IconButton |
| `ui/src/pages/admin/AdminRolesPage.tsx` | Modify | 2 text actions → IconButton (conditional disabled) |
| `ui/src/pages/admin/AdminConfiguracionPage.tsx` | Modify | 1 text action → IconButton |
| `ui/src/pages/admin/AdminAuditoriaPage.tsx` | Modify | 1 text action → IconButton |
| `ui/src/pages/admin/AdminIntegracionesPage.tsx` | Modify | 1 text action → IconButton |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Modify | 3 text actions → IconButton |
| `ui/src/pages/admin/AdminUsuariosPage.test.tsx` | Modify | Update action queries from text to aria-label |

---

## Interfaces

### SearchableSelect

```tsx
interface SearchableSelectProps<T> {
  options: T[];
  value: string;
  onChange: (value: string, option: T) => void;
  getOptionLabel: (option: T) => string;
  getOptionValue: (option: T) => string;
  placeholder?: string;
  disabled?: boolean;
  loading?: boolean;
  noOptionsText?: string;
  /** Empty-option label for filter selects (e.g. "Todos los roles") */
  allLabel?: string;
}
```

Internal state: `inputValue`, `open`, `highlightedIndex`. Keyboard handled via `onKeyDown` on the input — ArrowUp/ArrowDown adjust `highlightedIndex` (wrapping), Enter picks selection, Escape closes, Tab closes.

**Aria attributes**: `role="combobox"`, `aria-expanded`, `aria-activedescendant={option.id}`, `aria-autocomplete="list"`, dropdown `role="listbox"`, items `role="option"`.

**Edge cases**:
- `loading` + empty → show spinner text
- `options.length === 0` (loaded) → show `noOptionsText` / `allLabel` empty
- Very long labels → `truncate` + `max-w` on option + `title` attribute
- `disabled` → input disabled, no dropdown interaction
- Options update async (TanStack Query) → `useEffect` re-filters when `options` reference changes

**Render pattern**: Inline dropdown (same as `UserSearchSelect`), `absolute z-50 mt-1`. No portal — container is `relative`. z-index 50 works because admin modals use `z-50` from `ModalDialog`.

### IconButton

```tsx
import type { IconName } from '../atoms/Icon';

interface IconButtonProps extends Omit<ButtonHTMLAttributes<HTMLButtonElement>, 'children'> {
  name: IconName;
  tooltip: string;
  variant?: 'ghost' | 'danger' | 'secondary';
  size?: number; // Icon size, default 18
  loading?: boolean;
}
```

Renders: `<Tooltip content={tooltip}><Button variant={variant} size="sm" className="h-9 w-9 p-0 shrink-0"><Icon name={name} size={size} /></Button></Tooltip>`.

**Square sizing**: `sm` Button (px-3 py-1.5) overridden with `h-9 w-9 p-0`. The `shrink-0` prevents compression in flex layouts. Tooltip fires on hover AND focus (existing Tooltip behavior).

---

## Icon Mapping

| Action | Icon | Tooltip | Variant |
|--------|------|---------|---------|
| Editar | `edit` | "Editar" | ghost |
| Eliminar | `trash` | "Eliminar" | danger |
| Ver detalle | `eye` | "Ver detalle" | ghost |
| Descargar | `download` | "Descargar" | ghost |
| Restaurar | `refresh-cw` | "Restaurar" | ghost |
| Restablecer contraseña | `refresh-cw` | "Restablecer contraseña" | ghost |
| Desactivar | `x` | "Desactivar" | secondary |
| Activar | `check` | "Activar" | ghost |
| Bloquear | `alert-circle` | "Bloquear" | danger |
| Ver historial | `clock` | "Ver historial" | ghost |

**Conditional rendering** (Activar ↔ Desactivar):

```tsx
{user.activo ? (
  <IconButton name="x" tooltip="Desactivar" variant="secondary" onClick={...} />
) : (
  <IconButton name="check" tooltip="Activar" variant="ghost" onClick={...} />
)}
```

---

## AdminUsuariosPage Changes Detail

### Select replacements (4 → 0 native `<select>` remaining)

| Line | Current | Replacement |
|------|---------|-------------|
| 289-298 | `<select>` for filter rol | `<SearchableSelect options={roles} value={filters.rol} onChange={(v) => { setFilters(f => ({...f, rol: v})); setPage(1); }} getOptionLabel={r => r.nombre} getOptionValue={r => r.nombre} allLabel="Todos los roles" />` |
| 310-318 | `<select>` for filter departamento | Same pattern with `getOptionValue={d => d.id}`, `allLabel="Todos los departamentos"` |
| 483-488 | `<select>` for form rol | `<SearchableSelect {...form.register('rol')} ...>` → use explicit `value={form.watch('rol')}` + `onChange={(v) => form.setValue('rol', v)}` |
| 500-508 | `<select>` for form departamentoId | Same `watch`/`setValue` pattern (already used for departamentoId) |

### Error-state fallback for unavailable catalogs

The current `roles ? <select> : <Tooltip placeholder>` pattern is replaced by passing `disabled` or empty options. `SearchableSelect` handles the `loading` state internally. If catalog API fails, the component shows `noOptionsText`.

### Action column (5 buttons per row)

| Current | Replacement |
|---------|-------------|
| `<button>Editar</button>` | `<IconButton name="edit" tooltip="Editar" onClick={() => openEditar(user)} />` |
| Conditional `Desactivar`/`Activar` | Conditional `<IconButton name="x" tooltip="Desactivar" variant="secondary" />` / `<IconButton name="check" tooltip="Activar" />` |
| `<button>Bloquear</button>` | `<IconButton name="alert-circle" tooltip="Bloquear" variant="danger" onClick={() => openBloquear(user)} />` |
| `<button>Restablecer contraseña</button>` | `<IconButton name="refresh-cw" tooltip="Restablecer contraseña" onClick={() => openReset(user)} />` |

---

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Unit — SearchableSelect | Renders options, filters on input, keyboard nav (↓↑EnterEsc), selects via click/Enter, closes on outside click/Escape, `noOptionsText` when empty, loading state | React Testing Library + userEvent. Mock `options` prop directly (no API) |
| Unit — IconButton | Renders icon, shows tooltip on hover/focus, calls onClick, disabled state | RTL + userEvent. Verify aria-label fallback |
| Integration — AdminUsuariosPage | Replace action-text queries with aria-label queries | Update existing tests: `screen.getAllByText('Bloquear')` → `screen.getAllByRole('button', { name: /bloquear/i })` |
| Integration — AdminUsuariosPage | Replace `<select>` option queries with SearchableSelect queries | Existing catalog placeholder tests may need adjustment for role/department filter queries |

**Key test adjustments**:
- `screen.getAllByText('Bloquear')` → `screen.getAllByRole('button', { name: /bloquear/i })` (matches aria-label from tooltip)
- `screen.getAllByText('TI').toHaveLength(2)` — this currently matches both filter option AND table cell. With SearchableSelect, the filter renders a search input + dropdown, so the TI text in the filter changes. Need `getAllByRole('option')` approach or `container.querySelector`.
- Role/department filter queries for "Supervisor", "Jefatura", "Finanzas" will change from `<select>` to SearchableSelect — the option text is inside the dropdown `<ul>` now.

---

## Migration / Rollout

No migration required. Each page file is independently revertible. New components (`SearchableSelect`, `IconButton`) stay in the codebase even if a specific page needs rollback.

Deliver in a single PR (under 400 lines with these surgical changes). Chaining not needed unless `AdminUsuariosPage.tsx` changes exceed 200 lines (unlikely — most replacements are 1:1).

---

## Open Questions

- [ ] Should `SearchableSelect` use a portal for the dropdown when rendered inside a modal? Current modal uses inline content — z-50 may conflict. Test in modal context.
- [ ] `AdminRolesPage.tsx` has a disabled "Eliminar" for system roles with a Tooltip explaining why — does `IconButton` need a `disabledTooltip` prop to show a reason when disabled?
