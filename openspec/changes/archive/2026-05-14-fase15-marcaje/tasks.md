# Tasks: marcaje (fase15-marcaje)

## Review Workload Forecast
| Field | Value |
|-------|-------|
| Estimated changed lines | 620-820 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR1 Domain + interfaces + domain tests -> PR2 Application + infrastructure + API + handler tests -> PR3 Frontend + controller tests + migration note |
| Delivery strategy | auto-chain |
| Chain strategy | stacked-to-main |
| PR1 focus | `api/DocFlow.Domain`, `api/DocFlow.Domain.Tests`; low integration risk, ~160-220 lines |
| PR2 focus | `api/DocFlow.Application`, `api/DocFlow.Infrastructure`, `api/DocFlow.Api`, handler/repository tests; highest risk, ~260-360 lines |
| PR3 focus | `ui/src/**`, `api/DocFlow.Api.Tests`, `openspec/changes/fase15-marcaje/migration-note.md`; route gating + UX states, ~200-260 lines |
| Review gate note | Review endpoints/routes stay gated when `RRHH`/`Jefatura` role support or claim normalization is not ready; do not expose them as general availability |
| Safe rollout note | Team review summary is implemented only for `Administrador`; `RRHH`/`Jefatura` remain explicitly gated pending auth normalization |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: stacked-to-main
400-line budget risk: High

## Phase 1: PR1 - Domain + interfaces + domain tests
- [x] 1.1 Create `api/DocFlow.Domain/Enums/TipoMarcaje.cs` with only `Entrada` and `Salida`.
- [x] 1.2 Create `api/DocFlow.Domain/Entities/Marcaje.cs` with immutable fields and `Registrar` factory using server timestamp, `FechaLocal`, `DepartamentoId`, `RegistradoPor`, and optional `Ubicacion`.
- [x] 1.3 Create `api/DocFlow.Domain/Interfaces/IMarcajeRepository.cs` for add, last mark, today, paged history, and department summary contracts from the design.
- [x] 1.4 Add `api/DocFlow.Domain.Tests/Entities/MarcajeTests.cs` for enum shape, valid registration, invalid employee/field guards, and no extra attendance logic.

## Phase 2: PR2 - Application + infrastructure + API + handler tests
- [x] 2.1 Create `api/DocFlow.Application/Marcajes/**` commands, queries, DTOs, and validators for `POST /api/marcajes`, `GET /api/marcajes/hoy`, `GET /api/marcajes/historial`, and optional review summary/detail queries.
- [x] 2.2 Implement duplicate-consecutive rejection, active employee validation, pagination, and department filtering in handlers; keep review handlers gated if `RRHH`/`Jefatura` support is not ready.
- [x] 2.3 Add `api/DocFlow.Infrastructure/Data/Configurations/MarcajeConfiguration.cs`, `Repositories/MarcajeRepository.cs`, `Data/DocFlowDbContext.cs`, and `DependencyInjection.cs` for table, indexes, DbSet, and repository wiring.
- [x] 2.4 Create `api/DocFlow.Api/Controllers/MarcajesController.cs` with thin MediatR endpoints; expose review routes only behind `Admin` and ready role support, otherwise keep them blocked/dependency-gated.
- [x] 2.5 Add `api/DocFlow.Application.Tests/Marcajes/**` handler tests for success, duplicate rejection, invalid employee, empty history, pagination metadata, and forbidden review scope; add repository tests in `api/DocFlow.Infrastructure.Tests/Repositories/MarcajeRepositoryTests.cs` for today/history/department filters.

## Phase 3: PR3 - Frontend + controller tests + migration note
- [x] 3.1 Create `ui/src/types/marcajes.ts`, `ui/src/lib/api/marcajes.ts`, and `ui/src/hooks/useMarcajes.ts` for register, today, history, and the shipped `Administrador`-only team summary call.
- [x] 3.2 Add `ui/src/pages/marcajes/MarcajesPage.tsx`, `MarcajesHoyPage.tsx`, and the shipped `Administrador`-only `MarcajesEquipoPage.tsx` plus route wiring in `ui/src/routes/index.tsx`.
- [x] 3.3 Update `ui/src/components/templates/ProtectedRoute.tsx` and layout-linked navigation so `/marcajes` works, loading/empty/forbidden states exist, and review entry points stay hidden for every non-`Administrador` user while `RRHH`/`Jefatura` support is still missing.
- [x] 3.4 Add `api/DocFlow.Api.Tests/Controllers/MarcajesControllerTests.cs` and `ui/src/pages/marcajes/__tests__/*` for 201/200/403/422 mappings plus loading, empty, forbidden, admin-visible, and loaded team-summary UI scenarios from the specs.
- [x] 3.5 Create `openspec/changes/fase15-marcaje/migration-note.md` documenting pending build/migration work: add `marcajes` table migration after apply and verify commands once backend build execution is available.
