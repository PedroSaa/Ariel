# Proposal: Módulo 9 — Reportes

## Intent

Users need to generate reports and statistics on documents with configurable filters, exportable to screen (HTML table), Excel, and PDF — plus bar/pie charts for visual analysis. Currently the system has zero report infrastructure: no entity, no controller, no chart library, no report generation engine.

## Scope

### In Scope
- **Report entity** (Reporte) with type, filters (JSON), generation metadata
- **Report generation engine** — 5 report types: correlativos, rango de fechas, despacho interno, diario/mensual, documentos no recibidos
- **6 configurable filters** — fechaDesde/fechaHasta, formato, departamento, correlativoDesde/correlativoHasta, estado
- **Screen export** — HTML table in ReportsPage with filter panel + results
- **Excel export** — reuse existing ClosedXML infrastructure with report-specific columns
- **PDF export** — reuse existing QuestPDF infrastructure with report title/metadata
- **Bar/pie charts** — Recharts (MIT, 27KB gzip), integrated into ReportsPage
- **API** — `POST /api/reportes` (generate), `GET /api/reportes/{id}/descargar?formato=excel|pdf` (download)

### Out of Scope
- Scheduled reports (Hangfire) — deferred to DEBERÍA phase
- Report history persistence — deferred to DEBERÍA phase
- Custom report builder / saved report templates
- Email delivery of reports

## Capabilities

### New Capabilities
- `report-generation`: Report entity, generation queries (5 types), filter DTOs, POST /api/reportes, GET /api/reportes/{id}/descargar
- `report-charts`: Recharts integration, bar/pie chart components, ChartCard organism, stat summary tiles

### Modified Capabilities
- `data-export`: extend ExcelExportService and PdfExportService with report-aware column layouts and metadata (title = report type name, filter summary = applied filters)

## Approach

**Backend** — New Reporte entity in Domain (Id, TipoReporte enum, Filtros JSON, FechaGeneracion, UsuarioId, TotalResultados). Report generation queries in Application via EF Core with dynamic filter construction (Expression<Func<Documento,bool>>). Reuse existing ExcelExportService/PdfExportService with report-specific ExportItem mappings. Controller POST returns report metadata + inline results for screen; GET/{id}/descargar generates file on-demand.

**Frontend** — New ReportsPage with: FilterPanel (6 filters), report type dropdown, "Generar" button. Results displayed in DataGrid. Export dropdown (Excel/PDF). Chart section using Recharts `<BarChart>` and `<PieChart>` with aggregated stats (by estado, by formato, by departamento, monthly trend). No chart library currently installed — Recharts is the lightest React-compatible option (MIT, ~27KB gzip).

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `api/DocFlow.Domain/Entities/Reporte.cs` | New | Report entity |
| `api/DocFlow.Domain/Enums/TipoReporte.cs` | New | Report type enum |
| `api/DocFlow.Application/Reportes/` | New | Commands, queries, DTOs, handlers |
| `api/DocFlow.Application/Documentos/Interfaces/` | Modified | Extend ExportModels for report layouts |
| `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` | Modified | Add Reporte DbSet + config |
| `api/DocFlow.Api/Controllers/ReportesController.cs` | New | POST /api/reportes, GET /api/reportes/{id}/descargar |
| `ui/package.json` | Modified | Add `recharts` dependency |
| `ui/src/pages/ReportsPage.tsx` | Modified | Full report UI with filters, charts, export |
| `ui/src/components/organisms/ChartCard.tsx` | New | Chart wrapper organism |
| `ui/src/lib/api/reportes.ts` | New | API client functions |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Complex aggregation queries (diario/mensual) cause N+1 or performance issues | Medium | Use EF Core GroupBy with server-side evaluation; add SQL indexes on FechaDocumento, Estado, DepartamentoDestinoId |
| Recharts bundle size impacts page load | Low | Lazy-load chart components via React.lazy; Recharts is 27KB gzipped |
| On-demand file generation on every download is wasteful | Low | Add optional ETag/cache header; full caching deferred to DEBERÍA |
| PDF layout for charts is complex | Low | Charts are screen-only (DEBE); PDF is table-only |

## Rollback Plan

1. Revert `ui/package.json` to remove `recharts` dependency
2. Revert ReportsPage to stub state
3. Drop `Reportes` table via new migration if deployed, or revert migration if not deployed
4. Remove Reporte entity and controller registration
5. Export service changes are additive (new overloads) — no rollback needed for existing export paths

## Dependencies

- None — no blocking prerequisites. Completed modules (1-8, 14, 20) provide all required data and infrastructure.

## Success Criteria

- [ ] POST /api/reportes with valid filters returns results for all 5 report types
- [ ] GET /api/reportes/{id}/descargar?formato=excel produces valid .xlsx with correct columns per report type
- [ ] GET /api/reportes/{id}/descargar?formato=pdf produces valid PDF with title, timestamp, and data table
- [ ] ReportsPage renders bar chart (by estado) and pie chart (by formato) with interactive tooltips
- [ ] All 6 filters work in combination without errors
- [ ] Empty results show "Sin resultados" message (not a crash)
