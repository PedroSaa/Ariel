## Implementation Progress

**Change**: fase15-marcaje
**Mode**: Standard

### Completed Tasks
- [x] 1.1 Create `api/DocFlow.Domain/Enums/TipoMarcaje.cs` with only `Entrada` and `Salida`.
- [x] 1.2 Create `api/DocFlow.Domain/Entities/Marcaje.cs` with immutable fields and `Registrar` factory using server timestamp, `FechaLocal`, `DepartamentoId`, `RegistradoPor`, and optional `Ubicacion`.
- [x] 1.3 Create `api/DocFlow.Domain/Interfaces/IMarcajeRepository.cs` for add, last mark, today, paged history, and department summary contracts from the design.
- [x] 1.4 Add `api/DocFlow.Domain.Tests/Entities/MarcajeTests.cs` for enum shape, valid registration, invalid employee/field guards, and no extra attendance logic.
- [x] 2.1 Create `api/DocFlow.Application/Marcajes/**` commands, queries, DTOs, and validators for `POST /api/marcajes`, `GET /api/marcajes/hoy`, `GET /api/marcajes/historial`, and optional review summary/detail queries.
- [x] 2.2 Implement duplicate-consecutive rejection, active employee validation, pagination, and department filtering in handlers; keep review handlers gated if `RRHH`/`Jefatura` support is not ready.
- [x] 2.3 Add `api/DocFlow.Infrastructure/Data/Configurations/MarcajeConfiguration.cs`, `Repositories/MarcajeRepository.cs`, `Data/DocFlowDbContext.cs`, and `DependencyInjection.cs` for table, indexes, DbSet, and repository wiring.
- [x] 2.4 Create `api/DocFlow.Api/Controllers/MarcajesController.cs` with thin MediatR endpoints; expose review routes only behind `Admin` and ready role support, otherwise keep them blocked/dependency-gated.
- [x] 2.5 Add `api/DocFlow.Application.Tests/Marcajes/**` handler tests for success, duplicate rejection, invalid employee, empty history, pagination metadata, and forbidden review scope; add repository tests in `api/DocFlow.Infrastructure.Tests/Repositories/MarcajeRepositoryTests.cs` for today/history/department filters.
- [x] 3.1 Create `ui/src/types/marcajes.ts`, `ui/src/lib/api/marcajes.ts`, and `ui/src/hooks/useMarcajes.ts` for register, today, history, and optional team summary calls.
- [x] 3.2 Add `ui/src/pages/marcajes/MarcajesPage.tsx`, `MarcajesHoyPage.tsx`, and optional `MarcajesEquipoPage.tsx` plus route wiring in `ui/src/routes/index.tsx`.
- [x] 3.3 Update `ui/src/components/templates/ProtectedRoute.tsx` and layout-linked navigation so `/marcajes` works, loading/empty/forbidden states exist, and review entry points stay hidden/gated when `RRHH`/`Jefatura` support is missing.
- [x] 3.4 Add `api/DocFlow.Api.Tests/Controllers/MarcajesControllerTests.cs` and `ui/src/pages/marcajes/__tests__/*` for 201/200/403/422 mappings plus loading, empty, and forbidden UI scenarios from the specs.
- [x] 3.5 Create `openspec/changes/fase15-marcaje/migration-note.md` documenting pending build/migration work: add `marcajes` table migration after apply and verify commands once backend build execution is available.

### Files Changed
| File | Action | What Was Done |
|------|--------|---------------|
| `api/DocFlow.Domain/Enums/TipoMarcaje.cs` | Created | Added the two-value marcaje enum required by the spec. |
| `api/DocFlow.Domain/Entities/Marcaje.cs` | Created | Added immutable marcaje entity with guarded `Registrar` factory using server UTC timestamp and local date. |
| `api/DocFlow.Domain/Interfaces/IMarcajeRepository.cs` | Created | Added repository contract for add, last mark, today, paged history, and department summary. |
| `api/DocFlow.Domain.Tests/Entities/MarcajeTests.cs` | Created | Added domain tests for enum shape, valid registration, guards, optional location, and absence of hours/totals logic. |
| `api/DocFlow.Application/Marcajes/**` | Created | Added self-service marcaje commands, queries, validators, DTOs, and pagination response models. |
| `api/DocFlow.Application/Marcajes/Queries/GetResumenDepartamentoMarcajes/GetResumenDepartamentoMarcajesQuery.cs` | Created | Added admin-safe department summary CQRS with active department validation and paginated mapping. |
| `api/DocFlow.Infrastructure/Data/Configurations/MarcajeConfiguration.cs` | Created | Added EF Core mapping, FK rules, string enum conversion, and day/employee indexes for marcajes. |
| `api/DocFlow.Infrastructure/Repositories/MarcajeRepository.cs` | Created | Added EF repository for last mark, today list, paged history, and a translatable department summary query. |
| `api/DocFlow.Infrastructure/Repositories/MarcajeRepository.cs` | Modified | Reworked the department summary read into a two-step paged summary + latest-type lookup so SQLite no longer has to translate `MAX()` inside a correlated subquery. |
| `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` | Modified | Registered the `Marcajes` DbSet for the new repository/configuration. |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modified | Wired `IMarcajeRepository` into Infrastructure DI. |
| `api/DocFlow.Api/Controllers/MarcajesController.cs` | Created | Added thin authenticated marcaje endpoints plus `Administrador`-only department summary review route with MediatR dispatch and 422 validation mapping. |
| `api/DocFlow.Application.Tests/Marcajes/**` | Created | Added handler tests for registration success/failures, today/history query behavior, pagination metadata, and admin-safe department summary coverage. |
| `api/DocFlow.Infrastructure.Tests/Repositories/MarcajeRepositoryTests.cs` | Created | Added repository tests for today filtering, history paging, and translatable department summary scope/last-type behavior. |
| `api/DocFlow.Infrastructure.Tests/Repositories/MarcajeRepositoryTests.cs` | Modified | Seeded missing employee parents before inserting cross-employee/cross-department marcajes so SQLite foreign keys remain valid in relational tests. |
| `ui/src/types/marcajes.ts` | Created | Added typed frontend contracts plus numeric request enum mapping for self-service marcajes. |
| `ui/src/lib/api/marcajes.ts` | Created | Added typed REST client for register, today, paged history, and the admin-only team summary call. |
| `ui/src/hooks/useMarcajes.ts` | Created | Added TanStack Query hooks and invalidation for register/today/history flows plus the admin-only team-summary query and gate helper. |
| `ui/src/pages/marcajes/MarcajesPage.tsx` | Created | Added self-service landing page wiring register actions, today state, and recent history. |
| `ui/src/pages/marcajes/MarcajesView.tsx` | Created | Added loading, empty, success, and forbidden UI states for marcajes views. |
| `ui/src/pages/marcajes/MarcajesHoyPage.tsx` | Created | Added focused today-only view for current employee marks. |
| `ui/src/pages/marcajes/MarcajesEquipoPage.tsx` | Created | Replaced the placeholder with the minimal real `Administrador`-only department summary page, including loading, empty, loaded, and missing-department states. |
| `ui/src/pages/marcajes/__tests__/MarcajesPage.test.tsx` | Created | Added UI tests for self-service states plus admin-visible review entry and admin-only team-summary empty/loaded/forbidden states. |
| `ui/src/types/marcajes.ts` | Modified | Added typed frontend contracts for the paginated admin-only team summary response. |
| `api/DocFlow.Infrastructure.Tests/DocFlow.Infrastructure.Tests.csproj` | Modified | Added SQLite provider support so repository verification can prove relational translation without external services. |
| `ui/src/types/auth.ts` | Created | Added shared frontend auth user type so route-related tests can import a stable contract. |
| `ui/src/components/templates/ProtectedRoute.tsx` | Modified | Added optional role gating and custom unauthorized rendering for forbidden review routes. |
| `ui/src/routes/index.tsx` | Modified | Wired `/marcajes`, `/marcajes/hoy`, and gated `/marcajes/equipo` routes. |
| `api/DocFlow.Api.Tests/Controllers/MarcajesControllerTests.cs` | Created | Added controller coverage for 201/200/422 flows plus `Administrador`-only department summary review routing. |
| `openspec/changes/fase15-marcaje/migration-note.md` | Created | Documented deferred migration generation and verify follow-up. |
| `openspec/changes/fase15-marcaje/tasks.md` | Modified | Marked cumulative PR1, PR2, and PR3 tasks as complete. |
| `openspec/changes/fase15-marcaje/apply-progress.md` | Modified | Merged cumulative PR1, PR2, and PR3 implementation progress for the change. |

### Deviations from Design
- Review summary/detail is still narrowed versus the broad spec: only the summary query/endpoint shipped, and it is restricted to `Administrador` because the current auth model still does not safely normalize `RRHH` / `Jefatura`.
- The summary endpoint currently requires explicit `departamentoId` query input for the safe admin-only rollout instead of inferring wider role scope from claims that are not normalized yet.
- `FechaLocal` is currently derived from `DateTime.UtcNow` until the application timezone source is defined in a later slice.
- Controller test coverage for 403 is still asserted through `[Authorize]` framework gating/role attributes instead of a controller-level `Forbid()` branch.

### Issues Found
- The auth model still lacks a safe, normalized `RRHH` / `Jefatura` role contract, so privileged review remains `Administrador`-only instead of general availability.
- The API currently expects numeric enum payloads for `RegistrarMarcajeRequest.Tipo`; the frontend maps `Entrada/Salida` to `0/1` until JSON enum-string serialization is standardized.
- Repository translation proof now depends on the SQLite in-memory path in infrastructure tests; broader PostgreSQL/SQL Server parity is still verify work, not part of this slice.

### Verify-Fix Follow-up
- Rewrote `GetResumenDepartamentoAsync(...)` to avoid SQLite's `MAX()` aggregate misuse by paginating grouped summaries first and resolving each employee/day latest type from a second ordered query.
- Fixed relational repository tests to seed every `Marcaje.EmpleadoId` parent row before inserts; the failing cases were using new random employee ids without matching `Usuario` records.

### Remaining Tasks
- None.

### Workload / PR Boundary
- Mode: stacked PR slice
- Current work unit: Verify-fix follow-up across PR2/PR3 concerns
- Boundary: Fixes the repository translation bug with relational SQLite coverage, ships the minimal real `Administrador`-only summary review path, and updates UI evidence without expanding RBAC scope or generating migrations.
- Estimated review budget impact: Focused verify-fix slice; broader RRHH/Jefatura normalization stays intentionally out of scope.

### Status
14/14 tasks complete. Ready for verify.

### Archive Status
- 2026-05-14: ARCHIVED.
- Final shipped scope: self-service marcajes + `Administrador`-only department team summary.
- Deferred: `RRHH`/`Jefatura` expansion, migration generation, timezone configuration.
