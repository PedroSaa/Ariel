# document-detail Specification

## Purpose

Full document detail view with tabbed navigation. Users access it by clicking a result row from the search page or inbox, seeing all document information organized in tabs. The TabPanel organism is extracted as a reusable component from the existing inline tabs in DocumentoDetalle.

## Requirements

### REQ-06: Document Detail Endpoint

The system MUST provide `GET /api/documentos/{id}/detalle` returning the complete document DTO including metadata, movimientos, tareas, adjuntos, observaciones, referencias, and historial. This endpoint SHALL reuse the existing `DocumentoDetalleDto` structure. If the document ID does not exist, the endpoint SHALL return 404.

#### Scenario: Load document detail

- GIVEN a document with ID "abc-123" exists
- WHEN the user requests `GET /api/documentos/abc-123/detalle`
- THEN the response includes all nested entities: metadata, tasks, attachments, observations, references, history
- AND resolvable user names (e.g., asignado a, remitente) are included

#### Scenario: Document not found

- GIVEN document ID "nonexistent" does not exist
- WHEN `GET /api/documentos/nonexistent/detalle` is called
- THEN API returns 404 with error message "Documento no encontrado"

### REQ-07: TabPanel Organism

The system MUST provide a reusable `TabPanel` organism extracted from the existing `DocumentoDetalle` inline tabs. It SHALL support: array of tabs (`{ id, label, content }`), accessible keyboard navigation (ArrowLeft/ArrowRight to switch, Tab to enter content), `activeTab` controlled state, and `onTabChange` callback. Active tab styling SHALL be visually distinct. The TabPanel SHALL render only the active tab's content (lazy by default, with a `preload` option for eager).

#### Scenario: Keyboard navigation

- GIVEN TabPanel with 3 tabs ("Info", "Tareas", "Adjuntos")
- WHEN the user focuses the tab bar and presses ArrowRight
- THEN focus moves to the next tab and its panel becomes visible
- WHEN the user presses Tab
- THEN focus moves into the active panel's content

#### Scenario: Controlled tab state

- GIVEN TabPanel with `activeTab="tareas"`
- WHEN the DocDetailPage mounts
- THEN the "Tareas" tab is active and its content is visible
- WHEN the user clicks "Adjuntos"
- THEN `onTabChange("adjuntos")` is called, and URL updates to `?tab=adjuntos`

### REQ-08: Six Tabs

The document detail page MUST display six tabs: **Info** (metadata: format, state, correlative, number, dates, origin/destinations), **Tareas** (task list with create/edit), **Adjuntos** (attachment list with upload/download/delete), **Observaciones** (observation list with create/edit, filtered by type), **Referencias** (reference list with add/remove, including inverse references), **Historial** (timeline of changes with filter/export). Each tab SHALL load its data independently. The active tab SHALL sync to URL query param `?tab=`.

#### Scenario: Tab data independence

- GIVEN the document has tasks but no attachments
- WHEN the user switches to "Adjuntos" tab
- THEN the empty state "Sin adjuntos" is shown (NOT an error)
- AND switching to "Tareas" tab shows the task list normally

#### Scenario: Deep-link to specific tab

- GIVEN URL `/documentos/abc-123?tab=historial`
- WHEN the detail page loads
- THEN the "Historial" tab is active and history data is fetched

### REQ-09: DocDetailPage

The `DocDetailPage` at route `/documentos/:id` MUST compose a document header (correlativo, formato, estado with Badge), DocDetailTemplate with TabPanel (6 tabs), and an action bar (cambiar estado, derivar, archivar). It SHALL fetch document detail via TanStack Query on mount and pass data to each tab panel. The page SHALL handle loading (skeleton), not-found (404 page), and error (toast + retry) states.

#### Scenario: Navigate from search

- GIVEN the user is on `/documentos?fechaDesde=2024-01-01`
- WHEN they click a search result row
- THEN they navigate to `/documentos/:id`
- AND Breadcrumb shows "Documentos > CORR-12345"
- AND the page shows the full document header with badges

### REQ-10: DocDetailTemplate Layout

The `DocDetailTemplate` SHALL provide the structural layout for the detail page: header slot (document info + badges), action bar slot (buttons), and tab content slot (TabPanel). The template itself is stateless — it receives data via props/slots. It SHALL use responsive layout: single column on mobile, full width on desktop.

#### Scenario: Template structure

- GIVEN DocDetailTemplate receives header, actions, and tabs as props
- WHEN rendered by DocDetailPage
- THEN header is at the top with document badge indicators (T/I/A/R/O/F)
- THEN action bar is positioned between header and tabs
- THEN TabPanel fills the remaining content area

#### Acceptance Criteria

- [ ] `GET /api/documentos/{id}/detalle` returns full detail DTO with all nested entities
- [ ] TabPanel organism supports accessible keyboard navigation (ArrowLeft/Right, Tab)
- [ ] Six tabs render independently with their own loading/empty states
- [ ] `/documentos/:id` renders DocDetailPage with DocDetailTemplate + TabPanel + header
- [ ] Active tab syncs to URL `?tab=` query param
