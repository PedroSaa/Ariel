# Tasks: Fase 3 — Consulta y Detalle de Documento

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | 1400–1800 |
| 400-line budget risk | High |
| Suggested split | PR1 → PR2 → PR3 |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High

---

## PR1: Search Backend — base: `feature/fase3-consulta-detalle`

### Domain & DTOs
- [x] T3.1.1 Create `IDocumentoRepository.cs` — `SearchAsync` + `GetDetalleAsync` (unrestricted)
- [x] T3.1.2 Create `DocumentoSearchItemDto.cs` (11 fields + IndicadoresDto) + `PaginatedResult<T>` generic
- [x] T3.1.3 Create `IExcelExportService.cs` + `IPdfExportService.cs` + `ExportMetadata` interfaces (completed in PR3)

### Queries & Handlers
- [x] T3.1.4 Create `SearchDocumentosQuery` + Validator (date range, pagina>0) + Handler
- [x] T3.1.5 Create `GetDocumentoDetalleQuery` + Handler (no UsuarioId; 404 on missing)

### Infrastructure & API
- [x] T3.1.6 Create `DocumentoRepository.cs` — EF Core impl with dynamic sort
- [x] T3.1.7 Create `DocumentsController.cs` — `GET /api/documentos` + `GET /api/documentos/{id}`
- [x] T3.1.8 Modify `DependencyInjection.cs` — register `IDocumentoRepository` + export interfaces

### Tests
- [x] T3.1.9 Unit: Validator rejects fechaDesde>fechaHasta; Handler returns paginated results (Moq)
- [ ] T3.1.10 Integration: `GET /api/documentos` returns all docs, not user-scoped

---

## PR2: Search+Detail Frontend — base: PR1 branch

### Types & API
- [x] T3.2.1 Create `types/search.ts` — `DocumentoSearchItem`, `DocumentoSearchFilters`, `SortState`
- [x] T3.2.2 Extend `lib/api/documentos.ts` — `searchDocumentos(params)`, `getDocumentoDetalle(id)`

### Components
- [x] T3.2.3 Modify `DataGrid.tsx` — add `sortKey|sortDir|onSort` props; 3-state header toggle with ↑/↓ indicators
- [x] T3.2.4 Modify `FilterPanel.tsx` — add `mode` prop; search mode adds remitente, estado, departamento fields
- [x] T3.2.5 Create `TabPanel.tsx` organism — controlled tabs; ArrowLeft/Right keyboard nav; Tab-to-content
- [x] T3.2.6 Refactor `DocumentoDetalle.tsx` — delegate tab rendering to extracted `TabPanel`

### Pages & Hooks
- [x] T3.2.7 Create `useSearchDocuments.ts` — TanStack Query; filters+sort→URL; debounced full-text
- [x] T3.2.8 Create `SearchDocPage.tsx` — FilterPanel(search)+DataGrid(sort)+Pagination; row click→`/:id`
- [x] T3.2.9 Create `DocDetailTemplate.tsx` — stateless: header slot, action bar slot, tab slot
- [x] T3.2.10 Create `DocDetailPage.tsx` — doc header, TabPanel 6 tabs, action bar; ?tab= deep-link
- [x] T3.2.11 Modify `routes/index.tsx` — `/documentos` + `/:id` after `/documentos/nuevo`

### Tests
- [x] T3.2.12 Component test: DataGrid sort toggle; TabPanel ArrowRight/Tab keyboard nav
- [x] T3.2.13 Component test: FilterPanel search mode renders extended fields
- [x] T3.2.14 Hook test: `useSearchDocuments` builds URL params from filters

---

## PR3: Export — base: PR2 branch

### Backend
- [x] T3.3.1 Create `ExcelExportService.cs` (ClosedXML) + `PdfExportService.cs` (QuestPDF)
- [x] T3.3.2 Modify `DocumentsController.cs` — `GET /api/documentos/export?format=excel|pdf` BEFORE `{id}`

### Frontend
- [x] T3.3.3 Extend `lib/api/documentos.ts` — `exportDocumentos(format, filters)` → blob
- [x] T3.3.4 Modify `SearchDocPage.tsx` — DropdownMenu export; disabled+Spinner; Toast

### Tests
- [x] T3.3.5 Unit: ExcelExportService header-only row for 0 items
- [x] T3.3.6 Integration: Export returns correct Content-Type; invalid format→400
