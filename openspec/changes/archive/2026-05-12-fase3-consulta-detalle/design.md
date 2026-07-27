# Design: Fase 3 — Consulta y Detalle de Documento

## Technical Approach

3 PRs. PR1: new `DocumentsController` + `SearchDocumentosQuery` (unrestricted, no `DestinatarioId` filter) + `IDocumentoRepository.SearchAsync` + export interfaces. PR2: `SearchDocPage` (FilterPanel mode=search, sortable DataGrid, Pagination) + `DocDetailPage` (DocDetailTemplate + extracted TabPanel with 6 tabs + keyboard nav) + custom hooks. PR3: `ExcelExportService` (ClosedXML) + `PdfExportService` (QuestPDF) + `GET /api/documentos/export` + frontend download via DropdownMenu.

---

## Architecture Decisions

### Decision 1: Sort State Location

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Component state only | Simpler code, no deep-linking | ❌ Rejected |
| URL query params + controlled DataGrid | Deep-linking, browser back/forward, shares via URL | ✅ **Chosen** |

**Rationale**: REQ-05 requires URL sync. Multi-column sort (`sort=fecha,correlativo&dir=desc,asc`) is URL-expressible naturally. Pattern matches filter-in-URL approach already in spec.

### Decision 2: TabPanel — Extract vs Duplicate

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Duplicate tab logic in new DocDetailPage | No risk of breaking InboxPage expanded-row | ❌ Rejected |
| Extract standalone `TabPanel` + refactor DocumentoDetalle to use it | Single source of truth, adds keyboard nav once | ✅ **Chosen** |

**Rationale**: `DocumentoDetalle` already has tab array + `activeTab` state. Extracting a controlled `TabPanel` organism (`tabs: {id, label, icon, count}[], activeTab, onTabChange`) adds keyboard nav (ArrowLeft/Right, Tab-to-content) to both inbox expand-row and detail page. Backward compat via same prop shape.

### Decision 3: Repository Split — New `IDocumentoRepository`

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Extend `IBandejaRepository` with `SearchAsync` | Less files, but mixes concerns (user-scoped vs global) | ❌ Rejected |
| New `IDocumentoRepository` for unrestricted ops | Clean separation; bandeja stays user-scoped | ✅ **Chosen** |

**Rationale**: `IBandejaRepository.GetBandejaAsync` filters by `DestinatarioId`. The search endpoint must return ALL documents globally. A separate interface prevents accidental filter leakage. Reuses `DocFlowDbContext` — just no `DestinatarioId` WHERE clause.

### Decision 4: Export Libraries

| Format | Option | License | Decision |
|--------|--------|---------|----------|
| Excel | ClosedXML | MIT | ✅ |
| Excel | EPPlus | Commercial (v5+) | ❌ |
| PDF | QuestPDF | MIT (community) | ✅ |
| PDF | iTextSharp | AGPL | ❌ |

**Rationale**: Both chosen libraries are MIT-licensed, actively maintained, and have fluent APIs that match .NET 9 patterns. QuestPDF community license covers all export needs (no commercial features required).

---

## Data Flow

### PR1 — Search Backend

```
GET /api/documentos?remitente=X&estado=Y&sort=fecha&dir=desc&pagina=1&tamanoPagina=50
    │
    ▼
DocumentsController.GetDocumentos(SearchDocumentosQuery)
    │
    ▼
SearchDocumentosQueryHandler
    │  Validates: fechaDesde ≤ fechaHasta (FluentValidation)
    │  Maps: sort params → LINQ OrderBy expression tree
    ▼
IDocumentoRepository.SearchAsync(filters, sort, pagination)
    │  No DestinatarioId filter — unrestricted
    │  EF Core: IQueryable with dynamic OrderBy
    ▼
DocFlowDbContext → PaginatedResponse<DocumentoSearchItemDto>
```

### PR2 — Search + Detail Frontend

```
SearchDocPage
    │ URL params ↔ filters + sort + pagina state
    ├── FilterPanel (mode="search")
    │     └── +remitente, +estado, +departamento, full-text
    ├── DataGrid (sortKey, sortDir, onSort)
    │     └── Click header: 3-state toggle asc→desc→none + ↑↓ indicators
    ├── Pagination (existing, no changes)
    └── Row click → navigate(`/documentos/${id}`)

DocDetailPage /documentos/:id
    │ TanStack Query → GET /api/documentos/{id}
    ├── Document header (Badge: estado, formato, prioridad)
    ├── TabPanel (extracted organism)
    │     ├── Info | Tareas | Adjuntos | Observaciones | Referencias | Historial
    │     └── Keyboard: ← → moves tab focus, Tab enters content
    └── Action bar (estado transitions)
```

### PR3 — Export

```
SearchDocPage → DropdownMenu "Exportar"
    ├── "Excel (.xlsx)" → GET /api/documentos/export?format=excel&{same search filters}
    └── "PDF"          → GET /api/documentos/export?format=pdf&{same search filters}
        │
        ▼
DocumentsController.GetExport(format, filters)
    │  Switches on format → IExcelExportService / IPdfExportService
    ▼
ExportService.Generate(IEnumerable<DocumentoSearchItemDto>)
    │  Excel: ClosedXML → workbook with styled header row + data rows
    │  PDF:   QuestPDF → title + timestamp + filter summary + table with page breaks
    ▼
FileContentResult (Content-Type + Content-Disposition: attachment)
```

---

## File Changes

### PR1 — Search Backend (4 create, 2 modify)

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Domain/Interfaces/IDocumentoRepository.cs` | Create | `SearchAsync`, `GetDetalleAsync` — no DestinatarioId filter |
| `api/DocFlow.Application/Documentos/Queries/SearchDocumentos/` | Create | `SearchDocumentosQuery` + Handler + Validator |
| `api/DocFlow.Application/Documentos/DTOs/DocumentoSearchItemDto.cs` | Create | Lightweight grid DTO (11 fields + indicadores) |
| `api/DocFlow.Application/Export/IExcelExportService.cs` | Create | Interface: `byte[] Export(IEnumerable<DocumentoSearchItemDto>)` |
| `api/DocFlow.Application/Export/IPdfExportService.cs` | Create | Interface: `byte[] Export(IEnumerable<DocumentoSearchItemDto>, ExportMetadata)` |
| `api/DocFlow.Infrastructure/Repositories/DocumentoRepository.cs` | Create | EF Core impl of `IDocumentoRepository` |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modify | Register `IDocumentoRepository`, export services |
| `api/DocFlow.Api/Controllers/DocumentsController.cs` | Create | `GET /api/documentos` + `GET /api/documentos/{id}` |

### PR2 — Search + Detail Frontend (7 create, 3 modify)

| File | Action | Description |
|------|--------|-------------|
| `ui/src/pages/SearchDocPage.tsx` | Create | Composes FilterPanel(mode=search) + DataGrid + Pagination |
| `ui/src/pages/DocDetailPage.tsx` | Create | Document header + TabPanel + action bar, TanStack Query |
| `ui/src/components/templates/DocDetailTemplate.tsx` | Create | Stateless layout: header slot, action bar slot, tab content slot |
| `ui/src/components/organisms/TabPanel.tsx` | Create | Controlled tabs with keyboard nav (ArrowLeft/Right, Tab) |
| `ui/src/hooks/useSearchDocuments.ts` | Create | TanStack Query hook: filters→URL params, sort, pagination |
| `ui/src/lib/api/documentos.ts` | Create | `searchDocumentos`, `getDocumentoDetalle` API functions |
| `ui/src/types/documento.ts` | Create | `DocumentoSearchFilters`, `DocumentoSearchItem`, `SortState` types |
| `ui/src/components/organisms/DataGrid.tsx` | Modify | Add `sortKey`, `sortDir`, `onSort` props; ↑↓ indicators in headers |
| `ui/src/components/organisms/FilterPanel.tsx` | Modify | Add `mode` prop; search mode shows remitente, estado, departamento |
| `ui/src/components/organisms/DocumentoDetalle.tsx` | Modify | Delegate tab rendering to extracted `TabPanel` organism |
| `ui/src/routes/index.tsx` | Modify | Add `/documentos` + `/documentos/:id` routes (after `/documentos/nuevo`) |

### PR3 — Export (3 create, 2 modify)

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Infrastructure/Services/ExcelExportService.cs` | Create | ClosedXML: styled header row, auto-width columns |
| `api/DocFlow.Infrastructure/Services/PdfExportService.cs` | Create | QuestPDF: title, timestamp, filter summary, paginated table |
| `api/DocFlow.Api/Controllers/DocumentsController.cs` | Modify | Add `GET /api/documentos/export?format=excel\|pdf` |
| `ui/src/pages/SearchDocPage.tsx` | Modify | Export DropdownMenu button, download handlers via blob |
| `ui/src/lib/api/documentos.ts` | Modify | Add `exportDocumentos(format, filters)` → blob download |

---

## Interfaces / Contracts

### Backend: IDocumentoRepository

```csharp
public interface IDocumentoRepository
{
    Task<(IReadOnlyList<Documento> Items, int Total)> SearchAsync(
        string? remitente, string? estado, string? departamento,
        DateOnly? fechaDesde, DateOnly? fechaHasta,
        string? formato, string? materia, string? busqueda,
        string[] sortColumns, string[] sortDirections,
        int pagina, int tamanoPagina, CancellationToken ct);
    Task<Documento?> GetDetalleAsync(Guid id, CancellationToken ct);
}
```

### Backend: Export Interfaces

```csharp
public interface IExcelExportService { byte[] Export(IEnumerable<DocumentoSearchItemDto> items); }
public interface IPdfExportService  { byte[] Export(IEnumerable<DocumentoSearchItemDto> items, ExportMetadata meta); }
public record ExportMetadata(string Title, string Timestamp, string FilterSummary);
```

### Frontend: DataGrid Sort Props (added to DataGridProps)

```typescript
sortKey?: string;
sortDir?: 'asc' | 'desc';
onSort?: (key: string) => void;  // 3-state toggle: asc→desc→none
```

### Frontend: TabPanel Props

```typescript
interface TabDef { id: string; label: string; icon?: ReactNode; count?: number; }
interface TabPanelProps {
  tabs: TabDef[];
  activeTab: string;
  onTabChange: (id: string) => void;
}
```

### Routing Caveat

`GET /api/documentos/export` must be defined BEFORE `GET /api/documentos/{id}` in the controller to prevent "export" from being captured as a GUID parameter. Same pattern as React Router (`/documentos/nuevo` before `/documentos/:id`).

---

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Unit — Application | `SearchDocumentosQueryValidator` rejects fechaDesde > fechaHasta | xUnit + FluentValidation |
| Unit — Application | Handler maps sort params to correct DB calls | xUnit + Moq repository |
| Unit — Infrastructure | `DocumentoRepository.SearchAsync` generates correct SQL | xUnit + InMemory EF (verified via SQL capture) |
| Integration | `GET /api/documentos` returns all docs (not just user's) | WebApplicationFactory + seeded multi-user data |
| Integration | Export endpoints return correct Content-Type | WebApplicationFactory |
| Unit — Frontend | `DataGrid` sort toggle `asc→desc→none` | Vitest + Testing Library (click header 3x) |
| Component — Frontend | `TabPanel` keyboard ArrowRight moves focus | Vitest + fireEvent.keyDown |
| Component — Frontend | `FilterPanel(mode="search")` shows extended filters | Vitest + render |

---

## Migration / Rollout

**No database migration** — read-only queries on existing schema. All new indexes (if needed) are additive.

**Rollback**: Remove new controllers/routes/pages. NuGet packages (ClosedXML, QuestPDF) can be removed from `.csproj` without side effects.

**Route ordering**: Ensure `/documentos/nuevo` remains before `/documentos/:id` in router; `export` route before `{id}` in controller.

---

## Open Questions

- [ ] `GET /api/documentos/{id}` vs `/{id}/detalle` — spec says both. Standardize on `/{id}` with nested relations included?
- [ ] Sort columns: restrict to predefined whitelist (fecha, correlativo, remitente, estado, formato) or allow arbitrary entity properties?
- [ ] PDF export with 500+ rows: stream generation vs buffered — QuestPDF supports both; which for first iteration?
