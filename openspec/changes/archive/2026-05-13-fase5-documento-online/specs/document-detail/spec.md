# Delta for document-detail

## MODIFIED Requirements

### REQ-08: Seven Tabs

The document detail page MUST display seven tabs: **Info** (metadata: format, state, correlative, number, dates, origin/destinations), **Tareas** (task list with create/edit), **Adjuntos** (attachment list with upload/download/delete), **Documento Online** (OnlyOffice embedded editor; visible only when `documento.formato` has a configured template and user has view permission), **Observaciones** (observation list with create/edit, filtered by type), **Referencias** (reference list with add/remove, including inverse references), **Historial** (timeline of changes with filter/export). Each tab SHALL load its data independently. The active tab SHALL sync to URL query param `?tab=`. The "Documento Online" tab SHALL lazy-load the `<DocumentEditor>` component only when activated.
(Previously: Six tabs — Info, Tareas, Adjuntos, Observaciones, Referencias, Historial.)

#### Scenario: Documento Online tab visible with template

- GIVEN the document's Formato has a configured OnlyOffice template
- WHEN the detail page renders
- THEN a 7th tab "Documento Online" appears between "Adjuntos" and "Observaciones"

#### Scenario: Documento Online tab hidden without template

- GIVEN the document's Formato has no configured template
- WHEN the detail page renders
- THEN only 6 tabs are shown (unchanged from previous behavior)

#### Scenario: Tab data independence

- GIVEN the document has tasks but no attachments
- WHEN the user switches to "Adjuntos" tab
- THEN the empty state "Sin adjuntos" is shown (NOT an error)
- AND switching to "Tareas" tab shows the task list normally

#### Scenario: Deep-link to Documento Online tab

- GIVEN URL `/documentos/abc-123?tab=doconline`
- WHEN the detail page loads and the format has a template
- THEN the "Documento Online" tab is active and the editor loads

#### Scenario: Deep-link ignored when no template

- GIVEN URL `/documentos/abc-123?tab=doconline`
- WHEN the detail page loads but the format has no template
- THEN the "Info" tab is active as fallback

### REQ-09: DocDetailPage with Online Tab

The `DocDetailPage` at route `/documentos/:id` MUST compose a document header (correlativo, formato, estado with Badge), DocDetailTemplate with TabPanel (7 tabs when template configured, 6 otherwise), and an action bar (cambiar estado, derivar, archivar). It SHALL fetch document detail via TanStack Query on mount, check `documento.formato.tienePlantilla` to determine tab count, and pass data to each tab panel. The page SHALL handle loading (skeleton), not-found (404 page), and error (toast + retry) states.
(Previously: Same component but always 6 tabs.)

#### Scenario: Navigate from search

- GIVEN the user is on `/documentos?fechaDesde=2024-01-01`
- WHEN they click a search result row
- THEN they navigate to `/documentos/:id`
- AND Breadcrumb shows "Documentos > CORR-12345"
- AND the page shows the full document header with badges

## ADDED Requirements

### REQ-11: TabPanel Conditional Tab Rendering

The TabPanel organism SHALL accept an optional `visible` boolean on each tab entry. When `visible=false`, the tab SHALL NOT be rendered in the tab bar. This enables the "Documento Online" tab to appear only when `documento.formato.tienePlantilla=true`.

#### Scenario: Tab hidden via visible flag

- GIVEN a tab entry `{ id: "doconline", visible: false }` is passed to TabPanel
- WHEN TabPanel renders
- THEN the "Documento Online" tab is absent from the tab bar
- AND pressing ArrowRight skips over it in keyboard navigation
