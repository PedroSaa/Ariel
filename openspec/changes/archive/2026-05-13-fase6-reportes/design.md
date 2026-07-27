# Design: Módulo 9 — Reportes

## Technical Approach

CQRS + strategy for 5 report types; dynamic `IQueryable<Documento>` with conditional `.Where()` clauses (no raw SQL). Report queries live in Application handlers, reusing `IDocumentoRepository` for flat queries and direct `DbContext` access (via `IReportDataContext`) for aggregation queries (DiarioMensual, RangoFechas, DespachoInterno). Excel/PDF reuse ClosedXML/QuestPDF via extended `IExcelExportService`/`IPdfExportService` overloads. Frontend: lazy-loaded Recharts (`React.lazy`) for charts, TanStack Query for API state.

## Architecture Decisions

| Decision | Choice | Alternative(s) | Rationale |
|----------|--------|----------------|-----------|
| Query source | Application-layer query service (`IReporteQueryService`) with DbContext for aggregations; `IDocumentoRepository` for flat queries | Put queries in Infrastructure repo | Application owns use-case logic; aggregations are business rules, not persistence concerns |
| Export extension | Extend `IExcelExportService`/`IPdfExportService` with report overloads accepting `IReadOnlyList<Dictionary<string, object>>` + `ReportExportMetadata` | Separate report-only export services | Existing services already configured (ClosedXML license, QuestPDF). Additive overloads = zero risk to document export paths |
| Generator pattern | `IReportGenerator` with `Task<byte[]> GenerateAsync(IReadOnlyList<Dictionary<string, object>> rows, ReportExportMetadata meta)` — `ExcelReportGenerator` delegates to `IExcelExportService`, `PdfReportGenerator` to `IPdfExportService` | One generator with switch | Strategy enables per-format customization (e.g., PDF pagination, Excel auto-width) without bloated switch |
| Charts | Recharts v2 (`BarChart`, `PieChart`), lazy-loaded via `React.lazy` + `Suspense` | Nivo, visx | Recharts is lightest (27KB gzip), MIT, no D3 peer dependency |
| Filter persistence | `Reporte.Filtros` as JSON string (System.Text.Json), deserialized in handler | Nullable columns per filter | Extensible: adding filters doesn't require migration. Matches user's explicit design |

## Data Flow

```
Browser                      API (.NET 9)                        DB
  │                             │                                  │
  ├─POST /api/reportes────────→├─GenerarReporteHandler            │
  │  {tipo, filtros}           ├─Validate [FluentValidation]      │
  │                             ├─Build IQueryable<Documento>      │
  │                             ├─Query DB (flat or GroupBy)──────→│
  │                             ├─Save Reporte entity─────────────→│
  │                             ├─If Pantalla: return data inline  │
  │                             ├─If Excel/PDF: Generate file      │
  │                             ├─Store path in ArchivoRuta────────→│
  │←──ReporteDto + data────────┤                                  │
  │                             │                                  │
  ├─GET /api/reportes/{id}/───→├─GetReporteHandler                │
  │  descargar?formato=excel   ├─Load Reporte from DB─────────────→│
  │                             ├─Re-query data (same filters)─────→│
  │                             ├─IReportGenerator.GenerateAsync   │
  │←──.xlsx / .pdf bytes───────┤                                  │
```

## File Changes

### Domain (NEW)
| File | Description |
|------|-------------|
| `api/DocFlow.Domain/Entities/Reporte.cs` | `Id(Guid)`, `Tipo(TipoReporte)`, `Filtros(string,JSON)`, `FechaGeneracion`, `GeneradoPorId(FK→Usuario)`, `FormatoExportacion(FormatoExportacion)`, `ArchivoRuta(string?)` |
| `api/DocFlow.Domain/Enums/TipoReporte.cs` | `Correlativo, RangoFechas, DespachoInterno, DiarioMensual, NoRecibidos` |
| `api/DocFlow.Domain/Enums/FormatoExportacion.cs` | `Pantalla, Excel, PDF` |
| `api/DocFlow.Domain/Interfaces/IReporteRepository.cs` | `AddAsync, GetByIdAsync` |

### Application (NEW)
| Folder/File | Description |
|-------------|-------------|
| `Reportes/Commands/GenerarReporte/` | Command + FluentValidation validator + handler (build query, save entity, optionally generate file) |
| `Reportes/Commands/DescargarReporte/` | Command + validator + handler (re-query, generate via IReportGenerator) |
| `Reportes/Queries/GetReporte/` | Query + handler |
| `Reportes/DTOs/` | `ReporteDto`, `GenerarReporteRequestDto` (tipo + all 6 nullable filters + formato), `FiltrosReporteDto` |
| `Reportes/Interfaces/IReportGenerator.cs` | `Task<byte[]> GenerateAsync(...)` |
| `Reportes/Interfaces/IReporteQueryService.cs` | `Task<IReadOnlyList<Dictionary<string, object>>> QueryAsync(TipoReporte, filtros)` |

### Application (MODIFIED)
| File | Change |
|------|--------|
| `Documentos/Interfaces/IExcelExportService.cs` | Add `byte[] Export(IReadOnlyList<Dictionary<string, object>> rows, ReportExportMetadata meta)` overload |
| `Documentos/Interfaces/IPdfExportService.cs` | Same pattern — report-aware overload |
| `Documentos/Interfaces/ExportModels.cs` | Add `ReportExportMetadata` record (Title, GeneratedAt, FilterSummary, ColumnDefinitions) |

### Infrastructure (NEW)
| File | Description |
|------|-------------|
| `Data/Configurations/ReporteConfiguration.cs` | snake_case, `docflow` schema, `reportes` table |
| `Repositories/ReporteRepository.cs` | EF Core CRUD |
| `Services/ExcelReportGenerator.cs` | Wraps `IExcelExportService`, maps rows to ClosedXML with dynamic columns |
| `Services/PdfReportGenerator.cs` | Wraps `IPdfExportService`, QuestPDF table with dynamic columns |
| `Data/Migrations/*_AddReporte.cs` | Migration |

### Infrastructure (MODIFIED)
| File | Change |
|------|--------|
| `Data/DocFlowDbContext.cs` | Add `DbSet<Reporte> Reportes` |
| `Services/ExcelExportService.cs` | Implement report overload |
| `Services/PdfExportService.cs` | Implement report overload |
| `DependencyInjection.cs` | Register `IReporteRepository`, `IReportGenerator` (both), `IReporteQueryService` |

### API (NEW)
| File | Description |
|------|-------------|
| `Controllers/ReportesController.cs` | `POST /api/reportes`, `GET /api/reportes/{id}`, `GET /api/reportes/{id}/descargar?formato=excel\|pdf` |

### Frontend (NEW)
| File | Description |
|------|-------------|
| `ui/src/types/reporte.ts` | `ReporteDetalle`, `GenerarReporteRequest`, `FiltrosReporte`, `TipoReporte`, `FormatoExportacion` |
| `ui/src/lib/api/reportes.ts` | `generarReporte`, `getReporte`, `descargarReporte` |
| `ui/src/hooks/useReportes.ts` | `useGenerarReporte` (mutation), `useReporte` (query), `useDescargarReporte` (mutation) |
| `ui/src/pages/ReportsPage.tsx` | FilterPanel + ReportTypeSelector + export buttons + DataGrid + lazy ChartPanel |
| `ui/src/components/organisms/ChartPanel.tsx` | Lazy-loaded Recharts `BarChart` + `PieChart`, empty-state handling |
| `ui/src/components/molecules/ReportTypeSelector.tsx` | Radio group for 5 report types |

### Frontend (MODIFIED)
| File | Change |
|------|--------|
| `ui/src/routes/index.tsx` | Add lazy `/reportes` route under AppLayout |
| `ui/package.json` | Add `recharts` dependency |

## Endpoints

| Method | Route | Auth | Returns |
|--------|-------|------|---------|
| `POST` | `/api/reportes` | Required | `ReporteDto` + inline data (screen) or file metadata |
| `GET` | `/api/reportes/{id}` | Required | `ReporteDto` |
| `GET` | `/api/reportes/{id}/descargar?formato=excel\|pdf` | Required | `.xlsx` or `.pdf` bytes |

## Testing Strategy

| Layer | What | Approach |
|-------|------|----------|
| Domain unit | `Reporte` entity creation | xUnit |
| Application unit | Command/Query handlers with mocked repos + services | xUnit + Moq |
| Application unit | FluentValidation validators (6 rules: at-least-one-filter, date range ≤365d, inicio≤fin, etc.) | FluentValidation test helpers |
| Infrastructure | `ReportExportService` overloads (Excel columns match report type) | xUnit + ClosedXML/QuestPDF |
| API integration | Controller endpoints with WebApplicationFactory | WebApplicationFactory |
| Frontend unit | `ChartPanel` empty/filled states; `ReportTypeSelector` render | Vitest + Testing Library |
| Frontend integration | `useReportes` hook with mocked API | Vitest + renderHook |

## Migration

Additive: one new table `reportes`. No data migration. Rollback via `dotnet ef database update <previous>`. Export service changes are additive (new overloads) — zero risk to existing export paths.

## Open Questions

- None
