# UX Admin — Searchable Combobox + Icon Action Buttons — Spec

## 1. searchable-select (New — Full Spec)

### Requirement: Filterable dropdown with keyboard nav

SearchableSelect MUST render an input with filtered dropdown, supporting `options: {value, label}[]`, `value`, `onChange(value)`, `placeholder`, `disabled`. It SHALL support ArrowDown/ArrowUp/Enter/Escape keyboard nav, close on click-outside, and show full list when input is cleared.

#### Scenario: Type filters options
- GIVEN 10+ options
- WHEN user types "ope"
- THEN only options containing "ope" appear in dropdown

#### Scenario: ArrowDown highlights next
- GIVEN open dropdown with filtered options
- WHEN user presses ArrowDown twice
- THEN the second option has highlight via aria-activedescendant

#### Scenario: Enter confirms selection
- GIVEN a highlighted option
- WHEN user presses Enter
- THEN onChange(value) fires, dropdown closes

#### Scenario: Click-outside closes
- GIVEN open dropdown
- WHEN user clicks outside
- THEN dropdown closes, input retains value

#### Scenario: Clear restores full list
- GIVEN filtered dropdown showing 3 of 10 options
- WHEN user clears input
- THEN all 10 options reappear

#### Scenario: Empty results state
- GIVEN no option matches typed text
- THEN dropdown shows "No se encontraron resultados"

#### Scenario: Disabled state
- GIVEN disabled=true
- WHEN user clicks input
- THEN dropdown does not open, cursor-not-allowed

### Requirement: ARIA combobox pattern

The component MUST implement role="combobox", aria-expanded, aria-activedescendant, role="listbox" on container, role="option" on each item.

#### Scenario: ARIA attributes when open
- GIVEN open dropdown
- THEN input has role="combobox" and aria-expanded="true"
- AND container has role="listbox", each item role="option"

## 2. icon-button (New — Full Spec)

### Requirement: Icon-only button with tooltip

IconButton MUST render Button(variant="ghost") + Icon + Tooltip. It SHALL accept `icon: IconName`, `tooltip: string`, `onClick`, `disabled`, `variant`, `size`. It MUST set `aria-label` from tooltip text.

#### Scenario: Renders icon-only square
- GIVEN icon="edit", tooltip="Editar usuario"
- WHEN rendered
- THEN button has aria-label="Editar usuario", SVG icon inside, no visible text

#### Scenario: Tooltip on hover and focus
- GIVEN an IconButton
- WHEN user hovers OR button receives focus
- THEN Tooltip appears with the tooltip text after short delay

#### Scenario: Click fires action
- GIVEN onClick handler
- WHEN user clicks
- THEN onClick is called

#### Scenario: Disabled
- GIVEN disabled=true
- THEN button has pointer-events:none, opacity-50
- AND Tooltip does NOT appear

## 3. admin-user-management (Modified — Delta)

### MODIFIED: UsuariosPage UI (REQ-14)

Role/departamento filter selects in filter bar, and rol/departamentoId selects in modal form, SHALL use SearchableSelect (not native `<select>`). Action column buttons SHALL render as IconButton per action type.

(Previously: Native `<select>` elements; text label buttons)

#### Scenario: Filter selects replaced
- GIVEN AdminUsuariosPage filter bar
- THEN role filter is SearchableSelect(all roles), departamento filter is SearchableSelect(all departamentos)
- WHEN user selects a role
- THEN DataGrid filters by that role

#### Scenario: Form selects replaced
- GIVEN create/edit modal
- THEN rol field is SearchableSelect, departamentoId field is SearchableSelect
- WHEN form submits
- THEN payload includes selected rol and departamentoId values

#### Scenario: Action column buttons
- GIVEN a user row
- THEN Editar is IconButton(icon="edit", tooltip="Editar usuario")
- AND Activar/Desactivar is IconButton with appropriate toggle icon
- AND Bloquear is IconButton(icon="lock", tooltip="Bloquear usuario")
- AND Restablecer contraseña is IconButton(icon="key", tooltip="Restablecer contraseña")

## 4. ui-layout-system (Modified — Delta)

### MODIFIED: Action columns in admin pages

All 7 admin pages SHALL replace text action buttons with IconButton using correct icon per action type and descriptive tooltip text.

(Previously: Text label buttons in action columns)

#### Scenario: AdminDepartamentosPage
- GIVEN a row
- THEN Editar→icon="edit" tooltip="Editar departamento"
- AND Activar/Desactivar→toggle icon with tooltip
- AND Eliminar→icon="trash" tooltip="Eliminar departamento"

#### Scenario: AdminRolesPage
- THEN Editar→icon="edit" tooltip="Editar rol"
- AND Eliminar→icon="trash" tooltip="Eliminar rol"

#### Scenario: AdminConfiguracionPage
- THEN Editar→icon="edit" tooltip="Editar configuración"

#### Scenario: AdminAuditoriaPage
- THEN Ver detalle→icon="eye" tooltip="Ver detalle de evento"

#### Scenario: AdminIntegracionesPage
- THEN Editar configuración→icon="settings" tooltip="Editar configuración"

#### Scenario: AdminRespaldosPage
- THEN Ver historial→icon="clock" tooltip="Ver historial de respaldo"
- AND Descargar→icon="download" tooltip="Descargar respaldo"
- AND Restaurar→icon="refresh-cw" tooltip="Restaurar desde respaldo"
