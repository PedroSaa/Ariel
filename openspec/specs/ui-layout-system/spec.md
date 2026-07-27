# UI Layout System Specification

## Purpose

Layout templates with extracted Header/Sidebar organisms and AuthLayout, enabling composability and consistent authenticated/unauthenticated page structure.

## Requirements

### Requirement: Header Organism Extraction (REQ-05-01)

The system MUST extract the Header from the monolithic AppLayout into a standalone organism component at organisms/Header.tsx. The Header SHALL accept props for title, user name, user role, onLogout callback, and children for the right-side actions area. The rendered output MUST be identical to the current inline Header in AppLayout.

#### Scenario: Header renders identically after extraction

- GIVEN the current AppLayout with inline Header HTML
- WHEN Header is extracted to organisms/Header.tsx and AppLayout composes it
- THEN the rendered output matches the previous inline HTML pixel-for-pixel (snapshot test)

#### Scenario: Header accepts props

- GIVEN a Header with title="Sistema de Gestión Documental", userName="Juan Pérez", userRole="Administrador", onLogout={fn}
- WHEN rendered
- THEN the header displays "Sistema de Gestión Documental", "Juan Pérez", "Administrador"
- AND clicking "Cerrar sesión" calls onLogout

#### Scenario: Header renders with ThemeSwitcher as child

- GIVEN a Header with <ThemeSwitcher /> in its actions slot
- WHEN rendered
- THEN ThemeSwitcher appears in the header's right section

### Requirement: Sidebar Organism Extraction (REQ-05-02)

The system MUST extract the Sidebar from the monolithic AppLayout into a standalone organism component at organisms/Sidebar.tsx. The Sidebar SHALL accept props for navItems (array of {to, label}), userName, userRole, and optionally a brand label. The rendered output MUST be identical to the current inline Sidebar in AppLayout.

#### Scenario: Sidebar renders identically after extraction

- GIVEN the current AppLayout with inline Sidebar HTML
- WHEN Sidebar is extracted to organisms/Sidebar.tsx and AppLayout composes it
- THEN the rendered output matches the previous inline HTML (snapshot test)

#### Scenario: Sidebar navigation items

- GIVEN a Sidebar with navItems=[{to:'/inbox', label:'Bandeja'}, {to:'/documentos', label:'Documentos'}]
- WHEN rendered
- THEN NavLink components are rendered for each item
- AND the active item has the "bg-blue-700 text-white font-medium" styling

#### Scenario: Sidebar user display

- GIVEN a Sidebar with userName="María López" and userRole="Usuario"
- WHEN rendered
- THEN the sidebar footer shows "María López" (bold) and "Usuario" below it

### Requirement: TabPanel Organism (REQ-05-03)

The system MUST provide a TabPanel organism component that renders an accessible tab navigation with panels. It SHALL support controlled tabs (activeTab/onTabChange), lazy rendering of panel content, and ARIA roles (tablist, tab, tabpanel).

#### Scenario: Switch active tab

- GIVEN a TabPanel with 3 tabs: [{key:'detalle', label:'Detalle'}, {key:'tareas', label:'Tareas'}, {key:'adjuntos', label:'Adjuntos'}]
- WHEN the user clicks the "Tareas" tab
- THEN onTabChange is called with 'tareas'
- AND the "Tareas" tab has aria-selected="true"
- AND only the Tareas panel content is rendered

#### Scenario: Keyboard navigation

- GIVEN a TabPanel with 3 tabs and focus on the first tab
- WHEN ArrowRight is pressed
- THEN focus moves to the second tab
- WHEN ArrowLeft is pressed
- THEN focus moves back to the first tab

#### Scenario: Default active tab

- GIVEN a TabPanel with defaultTab="tareas"
- WHEN rendered
- THEN the "Tareas" tab is active and its panel is shown

### Requirement: AuthLayout Template (REQ-05-04)

The system MUST provide an AuthLayout template at templates/AuthLayout.tsx that renders a centered layout without sidebar, suitable for login, MFA, and other authentication pages. It SHALL center content vertically and horizontally, display the DocFlow Infinity brand, and support children as slot content.

#### Scenario: AuthLayout renders centered content

- GIVEN an AuthLayout with <LoginForm /> as children
- WHEN rendered
- THEN the layout has no sidebar, content is centered both vertically and horizontally
- AND the DocFlow Infinity brand (text or logo) appears at the top of the centered card

#### Scenario: AuthLayout does not render sidebar or full header

- GIVEN an AuthLayout
- WHEN rendered
- THEN no <aside> (sidebar) element is present
- AND no full Header (with logout) is present
- AND only a minimal brand/logo appears

### Requirement: AppLayout Refactor (REQ-05-05)

The system MUST refactor AppLayout to compose Header and Sidebar as organisms instead of inline JSX. The refactored AppLayout SHALL import and render Header and Sidebar from their organism files, passing auth state via props. The functional behavior MUST remain identical — InboxPage and all existing pages MUST render without visual or behavioral changes.

#### Scenario: AppLayout composition preserves behavior

- GIVEN the refactored AppLayout using <Header /> and <Sidebar /> organisms
- WHEN navigating to /inbox
- THEN InboxPage renders identically to the pre-refactor version (layout, sidebar navigation, header content, Outlet rendering)

#### Scenario: Import paths resolve

- GIVEN AppLayout.tsx imports Header from '../organisms/Header' and Sidebar from '../organisms/Sidebar'
- WHEN the application builds
- THEN no import resolution errors occur and the bundle compiles successfully

## Acceptance Criteria

- Header and Sidebar are standalone organisms with typed props
- Header renders identically to previous inline version (snapshot test)
- Sidebar renders identically to previous inline version (snapshot test)
- AppLayout composes Header + Sidebar + Outlet without inline duplication
- AuthLayout renders centered login layout without sidebar
- TabPanel supports controlled tabs, ARIA roles, and keyboard navigation
- All existing pages (InboxPage, etc.) render identically after refactor