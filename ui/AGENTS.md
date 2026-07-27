### Stack UI

**Stack confirmado:**
- React 19 + Vite + TypeScript estricto
- React Router v7 (SPA con lazy loading)
- Context + useReducer (estado global cliente: auth, preferencias, theme)
- TanStack Query (estado servidor: datos desde API REST)
- Tailwind CSS (estilos utilitarios, sin shadcn/ui)
- Axios (HTTP client con interceptors para JWT)
- React Hook Form + Zod (formularios y validación)
- Vitest + Testing Library (tests unitarios y de componentes)

**Arquitectura split:**
- Solo presentación e interacción en frontend
- Lógica de negocio, persistencia e integraciones en backend (.NET 9)
- Comunicación vía REST API con tipos desde OpenAPI/Swagger

---

### Atomic Design Structure

```
ui/src/
├── components/
│   ├── atoms/              # Elementos básicos e indivisibles
│   │   ├── Button.tsx
│   │   ├── Input.tsx
│   │   ├── Label.tsx
│   │   ├── Select.tsx
│   │   ├── Badge.tsx
│   │   ├── Icon.tsx
│   │   ├── Spinner.tsx
│   │   ├── Checkbox.tsx
│   │   ├── Radio.tsx
│   │   ├── Toggle.tsx
│   │   ├── Tooltip.tsx
│   │   ├── Avatar.tsx
│   │   ├── Divider.tsx
│   │   ├── Datepicker.tsx
│   │   └── index.ts
│   ├── molecules/          # Combinación de átomos con propósito
│   │   ├── SearchBar.tsx
│   │   ├── FormField.tsx
│   │   ├── DataTableCell.tsx
│   │   ├── Breadcrumb.tsx
│   │   ├── FileUploader.tsx
│   │   ├── DropdownMenu.tsx
│   │   ├── Pagination.tsx
│   │   ├── BadgeGroup.tsx
│   │   ├── AlertToast.tsx
│   │   ├── SignaturePad.tsx
│   │   ├── RichTextEditor.tsx
│   │   ├── FilterChip.tsx
│   │   └── index.ts
│   ├── organisms/          # Secciones complejas de UI
│   │   ├── Header.tsx
│   │   ├── Sidebar.tsx
│   │   ├── DataGrid.tsx
│   │   ├── DocumentCard.tsx
│   │   ├── InboxPanel.tsx
│   │   ├── DocumentForm.tsx
│   │   ├── FilterPanel.tsx
│   │   ├── ActionBar.tsx
│   │   ├── TabPanel.tsx
│   │   ├── ModalDialog.tsx
│   │   ├── DrawerPanel.tsx
│   │   ├── Stepper.tsx
│   │   ├── Timeline.tsx
│   │   ├── TreeView.tsx
│   │   ├── ThemeSwitcher.tsx
│   │   └── index.ts
│   └── templates/          # Layouts de página
│       ├── AppLayout.tsx          # Layout principal autenticado (Header + Sidebar + Content)
│       ├── AuthLayout.tsx         # Layout de login (centrado, sin sidebar)
│       ├── PortalLayout.tsx       # Layout portal ciudadano (público)
│       ├── InboxTemplate.tsx      # Estructura bandeja (filtros + grilla)
│       ├── DocDetailTemplate.tsx  # Estructura detalle documento (tabs)
│       ├── FormTemplate.tsx       # Estructura formulario de registro
│       └── index.ts
├── pages/                   # Páginas específicas (instancias de template + datos)
│   ├── InboxPage.tsx
│   ├── RegisterDocPage.tsx
│   ├── SearchDocPage.tsx
│   ├── DocDetailPage.tsx
│   ├── ExpedientesPage.tsx
│   ├── ArchiversPage.tsx
│   ├── ReportsPage.tsx
│   ├── ProvidersPage.tsx
│   ├── RRHHPage.tsx
│   ├── PortalPage.tsx
│   └── LoginPage.tsx
├── hooks/                   # Custom hooks globales
│   ├── useAuth.ts
│   ├── useTheme.ts
│   ├── useDebounce.ts
│   ├── useMediaQuery.ts
│   └── usePagination.ts
├── contexts/                # Contextos globales
│   ├── AuthContext.tsx       # Auth + JWT + roles
│   ├── ThemeContext.tsx      # Tema (claro/oscuro + paleta)
│   └── PreferencesContext.tsx
├── lib/                     # Utilidades y configuración
│   ├── http.ts              # Axios instance + interceptors
│   ├── api/                 # Funciones API tipadas por módulo
│   │   ├── documentos.ts
│   │   ├── auth.ts
│   │   ├── bandeja.ts
│   │   ├── expedientes.ts
│   │   └── ...
│   ├── utils.ts
│   └── constants.ts
├── routes/                  # Configuración de rutas
│   ├── index.tsx
│   ├── protected.tsx
│   └── public.tsx
└── types/                   # Interfaces y tipos globales
    ├── documento.ts
    ├── auth.ts
    ├── expediente.ts
    └── api.ts
```

---

### Theming

**Modo Claro (por defecto):**

| Elemento | Color |
|----------|-------|
| Fondo principal | `#FFFFFF` |
| Fondo secundario | `#F5F5F5` |
| Texto principal | `#333333` |
| Bordes | `#DDDDDD` |
| Acento primario | `#0066CC` |

**Modo Oscuro:**

| Elemento | Color |
|----------|-------|
| Fondo principal | `#1a1a2e` |
| Fondo secundario | `#16213e` |
| Texto principal | `#E8E8E8` |
| Bordes | `#2D3748` |
| Acento primario | `#4DA8DA` |

**Temas disponibles:**
- `corporate-clean` — Tema corporativo limpio
- `modern-saas` — Tema moderno estilo SaaS
- `government-formal` — Tema gubernamental formal (default)
- `material-design` — Tema Material Design

**Implementación:**
- `ThemeContext` con estado global vía useReducer
- Toggle visible en configuración de usuario
- Cambio instantáneo sin recarga
- Persistencia en perfil de usuario (vía API)
- Paletas definidas como variables CSS en Tailwind `tailwind.config.ts`
- Soporte para logos institucionales por tenant

---

### Convenciones

**Estado:**
- **TanStack Query** para toda comunicación con API REST (cache, refetch, mutations)
- **Context + useReducer** solo para estado global de cliente (auth, theme, preferencias)
- Estado local con `useState` / `useReducer` para UI efímera

**Componentes:**
- Atomics puros (sin lógica de negocio, sin efectos)
- Moléculas con lógica de interacción (validación, drag & drop, etc.)
- Organismos conectados a TanStack Query o Context
- Templates sin estado, solo estructura layout + slots (`children`/props)
- Pages son el único lugar que conecta templates con datos

**Formularios:**
- React Hook Form para manejo de formularios
- Zod schemas para validación (coinciden con DTOs del backend)
- FormField molecule wrappeando RHF + error display

**API:**
- Axios instance en `lib/http.ts` con interceptors para:
  - Attach JWT desde AuthContext
  - Refresh token automático en 401
  - Error handling global (toast)
- Funciones API tipadas en `lib/api/` separadas por módulo
- Tipos generados desde OpenAPI Swagger del backend

**Routing:**
- React Router v7 con layout routes (anidados)
- Lazy loading (`React.lazy`) por página
- `ProtectedRoute` component para rutas que requieren auth + roles
- Portal ciudadano en ruta `/portal/*` (layout público separado)

**Tests:**
- Vitest + Testing Library
- Tests por componente (storybook-style)
- Tests de hooks con `renderHook`
- Mocks de TanStack Query y Context con wrappers

---

### Componentes UI (desde especificación)

| # | Componente | Tipo | Descripción |
|---|------------|------|-------------|
| 1 | Header | Organism | Barra superior con nav, usuario, notificaciones |
| 2 | Sidebar | Organism | Menú lateral con módulos |
| 3 | DataGrid | Organism | Grilla de datos con sort, filtros, paginación |
| 4 | FormField | Molecule | Label + Input + Error |
| 5 | TabPanel | Organism | Pestañas de navegación |
| 6 | Breadcrumb | Molecule | Navegación de migas de pan |
| 7 | ModalDialog | Organism | Ventanas emergentes |
| 8 | Tooltip | Atom | Información contextual al hover |
| 9 | Badge | Atom | Etiquetas e indicadores (T, I, A, R, O, F) |
| 10 | DropdownMenu | Molecule | Menús desplegables |
| 11 | Datepicker | Atom | Selector de fechas con rango |
| 12 | FileUploader | Molecule | Carga de archivos drag & drop |
| 13 | Stepper | Organism | Asistente de pasos (wizard) |
| 14 | Timeline | Organism | Línea de tiempo (historial, bitácora) |
| 15 | DocumentCard | Organism | Tarjeta de documento en bandeja |
| 16 | TreeView | Organism | Vista de árbol (expedientes, carpetas) |
| 17 | Pagination | Molecule | Paginación de resultados |
| 18 | AlertToast | Molecule | Notificaciones toast |
| 19 | Spinner | Atom | Indicador de carga |
| 20 | DrawerPanel | Organism | Panel deslizante lateral |
| 21 | SearchBar | Molecule | Barra de búsqueda full-text |
| 22 | FilterPanel | Organism | Panel de filtros expandible |
| 23 | ActionBar | Organism | Barra de acciones sobre documentos |
| 24 | RichTextEditor | Molecule | Editor de texto enriquecido |
| 25 | SignaturePad | Molecule | Panel de firma electrónica |
| 26 | ThemeSwitcher | Organism | Selector de tema claro/oscuro |

---

### OpenCode Skill Integration

**Intent → Skill Mapping (UI-specific):**

- UI work → `frontend-ui-engineering`
- API calls / integración → `api-and-interface-design`
- Feature completo → `spec-driven-development` + `incremental-implementation`
- Bug visual / comportamiento → `debugging-and-error-recovery`
- Refactoring de componentes → `code-simplification`
- Code review → `code-review-and-quality`

**Core Rules (same as root AGENTS.md):**
- If a task matches a skill, invoke it via `skill` tool
- Never implement directly if a skill applies
- Always follow the skill instructions exactly
