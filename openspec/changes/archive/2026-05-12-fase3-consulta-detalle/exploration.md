# Exploration: fase3-consulta-detalle — Consulta y Detalle de Documento

## Current State

### Backend (API .NET 9 — Clean Architecture)

**BandejaController (`/api/bandeja`)** — full-featured inbox controller:
- `GET /api/bandeja` — bandeja search with query params: `subBandeja`, `fechaDesde`, `fechaHasta`, `busqueda`, `formato`, `numero`, `correlativo`, `materia`, `destinoInterno`, `pagina`, `tamanoPagina`. Sorted by Pendiente-first, then fecha desc.
- `GET /api/bandeja/{id}/detalle` — full document detail with nested adjuntos, tareas, historial, observaciones, referencias.
- `POST /api/bandeja/{id}/recibir|derivar|reenviar|devolver|archivar|anular|destacar` — state machine actions.

**BandejaRepository** — EF Core query with filtering. Supports:
- Date range, full-text search (materia, remitente, numero), formato, numero, correlativo, materia, destinoInterno (by departamento name/code).
- Always filtered by `DestinatarioId == usuarioId` (inbox-only).
- Missing filters: `remitente` (standalone, not only in busqueda), `estado`, `departamento` (originator, not destination).

**GetDocumentoDetalle** — full joins: movimientos, tareas, adjuntos, observaciones, referencias + usuario name resolution.

**No DocumentsController** — no dedicated search endpoint (`GET /api/documentos` with filters). The specs (Module 3 API) call for `GET /api/documentos` for search, but currently all queries go through BandejaController which is scoped to the logged-in user's inbox.

**No export endpoints** — no Excel/PDF generation anywhere.

### Frontend (React 19 + TypeScript + Tailwind)

**Existing components relevant to Module 3/5:**

| Component | Type | Status | Gap |
|-----------|------|--------|-----|
| `FilterPanel` | Organism | ✅ Exists | Inbox-scoped (date, search, formato, numero, correlativo, materia, destinoInterno). Missing: remitente, destinatario, estado, departamento filters needed for search page. |
| `DataGrid` | Organism | ✅ Exists | Column defs, selection, row click, expanded rows, skeleton loading, empty state. **Missing**: column sorting (no `onSort` callback, no sort indicators, no sort state). |
| `Pagination` | Molecule | ✅ Exists | pagina, totalPaginas, tamanoPagina controls. |
| `BadgeGroup` | Molecule | ✅ Exists | T/I/A/R/O/F indicators. |
| `DocumentoDetalle` | Organism | ✅ Exists (partial) | 8 tabs inline in expanded row. JAMStack approach: all tabs in a single component with internal state. Not a standalone `TabPanel` organism. No drag & drop for adjuntos. No observacion type filter. No referencia inverse display. |
| `InboxTemplate` | Template | ✅ Exists | Inbox-specific (sub-bandejas, action bar). **Not reusable** for search page. |
| `InboxPage` | Page | ✅ Exists | Full inbox page with derivate modal, toast, row expansion. |
| **TabPanel** | Organism | ❌ Missing | Specs reference it as standalone; tabs are inline in DocumentoDetalle. |
| **SearchDocPage** | Page | ❌ Missing | Route `/documentos` not defined in router. |
| **DocDetailPage** | Page | ❌ Missing | Route `/documentos/:id` not defined in router. |
| **DocDetailTemplate** | Template | ❌ Missing | Template for detail page with tabs. |
| **Export (Excel/PDF)** | Feature | ❌ Missing | No backend endpoints, no frontend buttons, no DropdownMenu export items. |
| **Timeline** | Organism | ❌ Missing | Specs reference it; historial is custom-built in DocumentoDetalle. |

**Router (`ui/src/routes/index.tsx`):** Only 3 routes: `/login`, `/inbox`, `/documentos/nuevo`. No `/documentos` (search) or `/documentos/:id` (detail).

**useBandeja hook:** Tightly coupled to inbox — uses `prefsKey` in sessionStorage, defaults to 25 items per page, always scoped to the user's bandeja. Would need a separate `useDocumentSearch` hook or abstracted useSearch hook.

### Types

- `BandejaItem` — inbox row shape. Can be reused for search results.
- `DocumentoDetalle` — full detail DTO. Aligned with backend `DocumentoDetalleDto`.
- `FiltrosBandeja` — inbox filter shape. Needs a separate `FiltrosBusqueda` type with `remitente`, `destinatario`, `estado`, `departamento`.

---

## Affected Areas

### Backend
- `api/DocFlow.Api/Controllers/BandejaController.cs` — `GET /api/bandeja` endpoint currently scoped to inbox. Either create a separate search endpoint or extend with a `modo=busqueda` flag.
- `api/DocFlow.Domain/Entities/Documento.cs` — entity is complete. May need navigation properties for remitente/departamento if search filters require joins.
- `api/DocFlow.Infrastructure/Repositories/BandejaRepository.cs` — `GetBandejaAsync` always filters by `DestinatarioId`. Needs an unrestricted search mode.
- **New**: `api/DocFlow.Api/Controllers/DocumentosController.cs` — or extend BandejaController.
- **New**: export service/endpoint for Excel (ClosedXML/EPPlus) and PDF (QuestPDF/MigraDoc).

### Frontend
- `ui/src/routes/index.tsx` — add `/documentos` and `/documentos/:id` routes.
- `ui/src/components/organisms/FilterPanel.tsx` — extend for search-specific filters (remitente, destinatario, estado, departamento).
- `ui/src/components/organisms/DataGrid.tsx` — add column sorting (sortable headers, `onSort` callback, asc/desc indicators).
- `ui/src/components/organisms/DocumentoDetalle.tsx` — refactor tabs into `TabPanel` organism; promote detalle to full page.
- **New**: `ui/src/pages/SearchDocPage.tsx` — `/documentos` page.
- **New**: `ui/src/pages/DocDetailPage.tsx` — `/documentos/:id` page.
- **New**: `ui/src/components/organisms/TabPanel.tsx` — standalone tab component.
- **New**: `ui/src/components/templates/DocDetailTemplate.tsx` — detail page layout.
- **New**: `ui/src/hooks/useDocumentSearch.ts` — hook for search page (TanStack Query + filters + sort + pagination).
- **New**: `ui/src/lib/api/documentos.ts` — API functions for search, export.
- `ui/src/types/bandeja.ts` — add `FiltrosBusqueda` type.

---

## Approaches

### 1. Extend Existing BandejaController (Minimal Change)

Reuse `GET /api/bandeja` with a `modo=busqueda` param that removes the `DestinatarioId` filter. Add `remitente`, `destinatario`, `estado`, `departamento` query params.

- **Pros**: Minimal backend change, no new controller, reuses existing repository.
- **Cons**: BandejaController becomes bloated, mixes inbox and search concerns, violates single-responsibility. Search/busqueda should not be in a "bandeja" controller.
- **Effort**: Low

### 2. Separate DocumentsController for Search (Recommended)

Create a dedicated `DocumentosController` with `GET /api/documentos` for unrestricted search with all Module 3 filters. Also serves as the detail endpoint `GET /api/documentos/{id}`. Create a separate `IBusquedaRepository` or extend `IDocumentoRepository`.

- **Pros**: Clean separation of inbox vs search. Follows specs exactly. Each controller has a clear responsibility. Search is not tied to the logged-in user's documents.
- **Cons**: More files, but well-organized.
- **Effort**: Medium

### 3. Hybrid — Use Existing Detail Endpoint, New Search Endpoint

Keep `GET /api/bandeja/{id}/detalle` for detail. Add only a new search endpoint. Split frontend API client to call different controllers.

- **Pros**: Less backend refactoring. Detail is already working.
- **Cons**: Detail is on `/bandeja/{id}/detalle` which is inbox-scoped. Better to move to `/documentos/{id}` per specs.
- **Effort**: Medium

---

## Recommendation

**Approach 2 — Separate DocumentsController for search + detail.**

Rationale:
1. The specs explicitly define `GET /api/documentos` as the search endpoint (Module 3).
2. The existing BandejaController is an inbox — it should stay scoped to the user's received documents.
3. A dedicated `IDocumentoRepository` with search capabilities can serve both the search page and future modules (reportes, referencias).
4. Frontend needs a `/documentos` page and `/documentos/:id` page regardless. The backend should match.
5. The detail endpoint `GET /api/bandeja/{id}/detalle` can be migrated to `GET /api/documentos/{id}` or kept as alias until migration completes.

### PR Strategy Recommendation

This change is LARGE (multiple modules combined). Splitting into **3 PRs** protects reviewer focus:

| PR | Scope | Est. Lines |
|----|-------|------------|
| **PR #1**: Search Backend | DocumentsController, repository, search query, filters, sort, pagination. DTOs for search results. Tests. | ~400 |
| **PR #2**: Search & Detail Frontend | SearchDocPage, DocDetailPage, TabPanel organism, DocDetailTemplate, DataGrid sorting, FilterPanel refactor, export UI. | ~500+ |
| **PR #3**: Export (Excel/PDF) | Backend export service, endpoints, frontend download logic. | ~300 |

If PR #2 exceeds 400 lines, further split frontend into:
- PR #2a: Search page (FilterPanel + DataGrid sorting + SearchDocPage)
- PR #2b: Detail page (TabPanel + DocDetailTemplate + DocDetailPage)

---

## Risks

- **Export dependencies**: ClosedXML/EPPlus (Excel) and QuestPDF/MigraDoc (PDF) require NuGet packages. Must confirm licensing (EPPlus v5+ requires commercial license for non-LGPL use).
- **Performance**: Unrestricted search on large document sets may need database indexing on `materia`, `remitente`, `fecha_documento`. Current indexes unknown.
- **TabPanel extraction**: DocumentoDetalle has tabs tightly coupled to data fetching. Extracting TabPanel as a reusable organism requires careful interface design to not break existing inbox expanded-row behavior.
- **Sorting state**: DataGrid currently has no sorting. Adding it requires coordinating sort state between the hook, query params, and API call — and keeping it in sync with pagination resets.
- **Route conflicts**: Adding `/documentos` and `/documentos/:id` must not conflict with `/documentos/nuevo` (already exists). Router order matters.

---

## Ready for Proposal

**Yes.** The codebase is well-structured and all prerequisites exist (entities, basic components, patterns). The gaps are clear and measurable. Recommend proceeding to `sdd-propose` with the recommended 3-PR split and the DocumentsController approach.
