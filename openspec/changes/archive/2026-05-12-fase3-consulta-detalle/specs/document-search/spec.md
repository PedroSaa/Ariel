# document-search Specification

## Purpose

Advanced document search with multi-field filters, column sorting, and server-side pagination. The search is unrestricted — it does NOT scope results to the logged-in user's inbox (no `DestinatarioId` filter). This is distinct from the inbox which shows only the user's received documents.

## Requirements

### REQ-01: Unrestricted Search Endpoint

The system MUST provide `GET /api/documentos` accepting query parameters for filters, sort, and pagination. The endpoint SHALL NOT filter by `DestinatarioId` — all documents in the system are searchable. Results SHALL be returned as a paginated list with total count.

#### Scenario: Basic unrestricted search

- GIVEN any authenticated user
- WHEN the user sends `GET /api/documentos`
- THEN all documents in the system are returned (not scoped to inbox)
- AND results include `totalCount`, `page`, `pageSize` metadata

#### Scenario: Search with no results

- GIVEN filters that match no documents
- WHEN the user sends `GET /api/documentos?materia=xyz_nonexistent`
- THEN the response returns `data: []` and `totalCount: 0` with HTTP 200

### REQ-02: Filter DTOs

The system MUST support the following query parameters on `GET /api/documentos`: `remitente` (string, partial match), `destinatario` (string, partial match), `estado` (enum), `departamento` (string), `fechaDesde` / `fechaHasta` (ISO date range), `formato` (enum), and `materia` (full-text search in document subject). All filters are optional; omitting a filter means no restriction on that field. The backend SHALL validate date range: `fechaDesde` MUST NOT be after `fechaHasta`.

#### Scenario: Combined filters

- GIVEN the user fills remitente="Municipalidad" and estado="Pendiente"
- WHEN the search is submitted
- THEN results include only documents matching BOTH criteria
- AND the URL reflects query params `?remitente=Municipalidad&estado=Pendiente`

#### Scenario: Invalid date range

- GIVEN `fechaDesde` is after `fechaHasta`
- WHEN the search is submitted
- THEN the API returns 400 Bad Request with a validation error message

### REQ-03: Column Sorting

The DataGrid organism MUST support clickable column headers that toggle sort direction (asc → desc → unsorted). The sort state SHALL include `sortKey` (column identifier) and `sortDir` (`asc` | `desc`). Visual indicators (↑/↓ arrows) SHALL appear on the active sort column. Multi-column sort MAY be supported via the API (`sort=fecha,correlativo&dir=desc,asc`).

#### Scenario: Sort by column

- GIVEN search results displayed in DataGrid
- WHEN the user clicks the "Fecha documento" column header
- THEN results are sorted ascending by that column, and ↑ indicator appears
- WHEN the user clicks the same header again
- THEN sort direction toggles to descending, ↓ indicator appears

#### Scenario: Sort indicator on unsorted column

- GIVEN DataGrid with sortable columns
- WHEN no column is the active sort
- THEN no sort indicator is shown on any column header

### REQ-04: Pagination

The system MUST support server-side pagination with `pagina` (page number, 1-based) and `tamanoPagina` (page size, default 50). The response SHALL include `totalCount` (total matching documents) for calculating total pages. Changing page number SHALL trigger a new API call. Page size options SHALL be 25, 50, 100.

#### Scenario: Navigate pages

- GIVEN 200 documents match the current filters with page size 50
- WHEN the user clicks "Next page"
- THEN page 2 is loaded showing results 51–100
- AND the Pagination molecule shows "Página 2 de 4"

#### Scenario: Empty first page

- GIVEN search returns 0 results
- WHEN the DataGrid renders
- THEN the empty state message "No se encontraron documentos" is shown
- AND the Pagination component is hidden

### REQ-05: SearchDocPage

The SearchDocPage MUST compose FilterPanel (configured in `mode="search"` with all 10 filters), DataGrid (with sortable columns: Correlativo, Fecha ingreso, Formato, Número, Remitente, Destinatario, Estado, Fecha documento), and Pagination. Filters SHALL sync to URL query params. Row click SHALL navigate to `/documentos/:id`. The page SHALL show skeleton loading and empty/error states.

#### Scenario: Full search flow

- GIVEN the user navigates to `/documentos`
- WHEN they enter filters and click "Buscar"
- THEN results appear in DataGrid sorted by default (fecha desc)
- AND URL updates to `?fechaDesde=...&fechaHasta=...&pagina=1`
- WHEN they click a result row
- THEN they navigate to `/documentos/:id`

#### Acceptance Criteria

- [ ] `GET /api/documentos` returns paginated results without DestinatarioId filter
- [ ] All 8 query filters (remitente, destinatario, estado, departamento, fechaDesde, fechaHasta, formato, materia) work independently and combined
- [ ] Column sort toggles asc/desc with visual indicators
- [ ] Pagination shows correct page, total, and respects page size
- [ ] `/documentos` renders SearchDocPage with FilterPanel + DataGrid + Pagination
