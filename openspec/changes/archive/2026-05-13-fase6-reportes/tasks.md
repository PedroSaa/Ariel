# Tasks: Módulo 9 — Reportes (fase6-reportes)

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | 1100–1400 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |
| Suggested split | PR 1 → PR 2 → PR 3 → PR 4 → PR 5 |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Domain entities, enums, all contracts | PR 1 | Base: `feature/fase6-reportes`; ~150 lines |
| 2 | EF Core config, repo, generators, DI | PR 2 | Base: PR 1 branch; ~280 lines |
| 3 | CQRS handlers, validators, DTOs, query service | PR 3 | Base: PR 2 branch; ~350 lines |
| 4 | ReportesController + integration tests | PR 4 | Base: PR 3 branch; ~130 lines |
| 5 | Frontend: types, hooks, pages, charts, tests | PR 5 | Base: PR 4 branch; ~370 lines |

## Phase 1: Domain + Application Contracts (PR 1) ✅ COMPLETE

- [x] 1.1 Create `api/DocFlow.Domain/Entities/Reporte.cs`
- [x] 1.2 Create `api/DocFlow.Domain/Enums/TipoReporte.cs`
- [x] 1.3 Create `api/DocFlow.Domain/Enums/FormatoExportacion.cs`
- [x] 1.4 Create `api/DocFlow.Domain/Interfaces/IReporteRepository.cs`
- [x] 1.5 Create `api/DocFlow.Application/Reportes/Interfaces/IReportGenerator.cs`
- [x] 1.6 Create `api/DocFlow.Application/Reportes/Interfaces/IReporteQueryService.cs`
- [x] 1.7 Modify `ExportModels.cs` — add `ReportExportMetadata` record
- [x] 1.8 Modify `IExcelExportService.cs` — add report overload
- [x] 1.9 Modify `IPdfExportService.cs` — add report overload
- [x] 1.10 Domain unit tests

## Phase 2: Infrastructure (PR 2) ✅ COMPLETE

- [x] 2.1 ReporteConfiguration.cs
- [x] 2.2 DocFlowDbContext.cs — add Reportes DbSet
- [x] 2.3 Migration — AddReporte
- [x] 2.4 ReporteRepository.cs
- [x] 2.5 ExcelReportGenerator.cs
- [x] 2.6 PdfReportGenerator.cs
- [x] 2.7 ExcelExportService.cs — report overload
- [x] 2.8 PdfExportService.cs — report overload
- [x] 2.9 DependencyInjection.cs — keyed DI
- [x] 2.10 Infrastructure tests (12)

## Phase 3: Application Core (PR 3) ✅ COMPLETE

- [x] 3.1 `FiltrosReporteDto.cs` — filter DTO
- [x] 3.2 `GenerarReporteRequestDto.cs` — request DTO
- [x] 3.3 `ReporteDto.cs` — response DTO
- [x] 3.4 `ReporteRowDto.cs` — single row DTO
- [x] 3.5 `GenerarReporteCommand.cs` + validator + handler
- [x] 3.6 `DescargarReporteCommand.cs` + validator + handler
- [x] 3.7 `GetReporteQuery.cs` + handler
- [x] 3.8 `IReportDataContext.cs` — IQueryable abstraction
- [x] 3.9 `ReporteQueryService.cs` — 5 report types
- [x] 3.10 `ReportDataContext.cs` — Infrastructure implementation
- [x] 3.11 Application tests — 4 files, 15 tests

## Phase 4: API (PR 4) ✅ COMPLETE

- [x] 4.1 Create `api/DocFlow.Api/Controllers/ReportesController.cs`: `[Authorize]`, `[Route("api/reportes")]`, inject `IMediator`.
- [x] 4.2 Implement `POST /api/reportes`: bind GenerarReporteRequestDto, send GenerarReporteCommand via MediatR, return 201 + ReporteDto.
- [x] 4.3 Implement `GET /api/reportes/{id}`: send GetReporteQuery, return 200 or 404.
- [x] 4.4 Implement `GET /api/reportes/{id}/descargar?formato=excel|pdf`: send DescargarReporteCommand, return `File(bytes, contentType)` (REQ-RPT-08).
- [x] 4.5 Write API integration test: 12 controller tests covering Generar (201/400), GetById (200/404), Descargar (excel/pdf, 400 for formato missing/invalid, 404), and authorization attributes.

## Phase 5: Frontend (PR 5)

- [ ] 5.1 Create `ui/src/types/reporte.ts`: TipoReporte, FormatoExportacion, FiltrosReporte, GenerarReporteRequest, ReporteDetalle.
- [ ] 5.2 Create `ui/src/lib/api/reportes.ts`: `generarReporte`, `getReporte`, `descargarReporte` (blob download with forced Content-Disposition).
- [ ] 5.3 Create `ui/src/hooks/useReportes.ts`: `useGenerarReporte` (TanStack mutation), `useReporte(id)` (query), `useDescargarReporte` (mutation).
- [ ] 5.4 Modify `ui/package.json`: add `"recharts": "^2.15"`.
- [ ] 5.5 Create `ui/src/components/molecules/ReportTypeSelector.tsx`: controlled radio group for 5 TipoReporte options using existing `Radio` atom.
- [ ] 5.6 Create `ui/src/components/organisms/ChartPanel.tsx`: lazy `React.lazy(() => import('recharts'))` BarChart (by format/state, REQ-CHT-01) + PieChart (by department/format, REQ-CHT-02); empty state "Sin datos para mostrar".
- [ ] 5.7 Create `ui/src/pages/ReportsPage.tsx`: compose ReportTypeSelector + FilterPanel (reuse existing) + buttons + DataGrid (reuse) + lazy ChartPanel. Export buttons trigger download (REQ-CHT-03: exports exclude charts).
- [ ] 5.8 Modify `ui/src/routes/index.tsx`: add lazy `/reportes` route under AppLayout children, matching existing pattern.
- [ ] 5.9 Write frontend test: `ChartPanel.test.tsx` — renders "Sin datos para mostrar" with empty data, renders bars with mock data (Vitest + Testing Library).
- [ ] 5.10 Write frontend test: `useReportes.test.tsx` — mutation calls API and updates query cache (renderHook + mock axios).
