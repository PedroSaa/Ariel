# Proposal: Fase 0 — Consolidación de Base

## Intent

Establish the domain, UI, and test foundation required before any module can be built. Without the 7 core entities (Expediente, Hito, Proveedor, Factura, Archivador, Prestamo, SolicitudOIRS), the backend has no data model for modules 4, 8, 10, 13, 15. Without atoms/molecules/layouts, the frontend has no reusable component library. Without test infrastructure, no TDD or quality gate exists for any subsequent phase.

## Scope

### In Scope

- **Test infrastructure backend (0.6):** xUnit, Moq, FluentAssertions in .NET solution. Test projects per layer: DocFlow.Domain.Tests, DocFlow.Application.Tests, DocFlow.Infrastructure.Tests, DocFlow.Api.Tests. Following Clean Architecture conventions (test project per layer, references its corresponding production project).
- **Test infrastructure frontend (0.7):** Vitest, @testing-library/react, @testing-library/user-event, MSW for API mocking. Config files: vitest.config.ts, src/test/setup.ts, src/test/test-utils.tsx.
- 7 new Domain entities: Expediente, Hito, Proveedor, Factura, Archivador, Prestamo, SolicitudOIRS
- New enums: EstadoExpediente, EstadoFactura, EstadoOIRS, TipoDTE, EstadoArchivador
- 7 EF Core configurations for new entities + DbSets registration
- 1 EF Core migration adding all new tables
- 9 new atoms: Label, Icon, Checkbox, Radio, Toggle, Tooltip, Avatar, Divider, Datepicker
- 3 critical molecules: FormField, SearchBar, FileUploader
- 1 new organism: TabPanel
- Extract Header + Sidebar from AppLayout into standalone organisms
- Create AuthLayout template for login
- Refactor AppLayout to compose Header + Sidebar + Outlet
- Barrel index.ts files for atoms, molecules
- **Unit/integration tests for each deliverable in tasks 0.1–0.5** (after 0.6/0.7 establish the test harness)

### Out of Scope

- RRHH entities (Marcaje, Permiso, HoraExtra, Licencia, Liquidacion) — deferred to Phase 1
- Firma/Portal/Admin entities (FirmaTicket, Configuracion, AuditoriaLog, Noticia, Evento, Encuesta, Correspondencia, Tramite) — deferred to respective phases
- ValueObjects (RUT, Cite, Prioridad, Email) — deferred
- DomainEvents — deferred
- Repository interfaces for new entities — deferred to Application layer phase
- Updating existing entities (Tarea, Observacion, Referencia) to match full specs — deferred
- Complex organisms (Stepper, Timeline, TreeView, DrawerPanel, DocumentCard) — deferred
- Complex molecules (RichTextEditor, SignaturePad) — deferred
- PortalLayout, DocDetailTemplate, FormTemplate — deferred
- E2E test infrastructure (Playwright/Cypress) — deferred to Phase 1+

## Capabilities

### New Capabilities

- `domain-entities-phase0`: Core domain entities for Expedientes, Archivadores, Proveedores, Facturas DTE, and OIRS modules
- `ui-atom-library`: Complete atomic design atom-level component library (9 atoms)
- `ui-layout-system`: Layout templates with extracted Header/Sidebar organisms and AuthLayout
- `test-infrastructure`: xUnit + Moq + FluentAssertions (backend) and Vitest + testing-library + MSW (frontend) — the total technical foundation for quality gates

### Modified Capabilities

- None (no existing capabilities at spec level are changing — this is greenfield)

## Tasks

| Task | Description | Tests Required | Depends On |
|------|-------------|---------------|------------|
| **0.6** | Backend test infrastructure: xUnit + Moq + FluentAssertions projects per layer | Smoke test per project confirming harness works | — |
| **0.7** | Frontend test infrastructure: Vitest + testing-library + MSW config + test-utils | Smoke test confirming harness works (render + mock) | — |
| **0.1** | Domain enums (5 new enums in DocFlow.Domain/Enums/) | Enum value coverage tests | 0.6 |
| **0.2** | Domain entities (7 entity classes with Crear() factories) | Entity creation + validation tests | 0.6, 0.1 |
| **0.3** | EF Core configs + DbSets + migration | Integration test: migration applies cleanly, can seed + query | 0.6, 0.2 |
| **0.4** | UI atoms (9 atoms + barrel) | Component render + variant + accessibility tests | 0.7 |
| **0.5** | UI molecules + organisms + layouts (FormField, SearchBar, FileUploader, TabPanel, Header/Sidebar extract, AuthLayout, AppLayout refactor) | Component + integration tests (RHF integration, layout render) | 0.7, 0.4 |

**Execution order:** 0.6 → 0.7 → 0.1 → 0.2 → 0.3 → 0.4 → 0.5

**TDD approach:** Tasks 0.6 and 0.7 enable TDD. After test infrastructure is in place, tasks 0.1–0.5 should follow RED-GREEN-REFACTOR: write failing test first, implement minimum to pass, refactor. Strict TDD mode can be activated for subsequent changes once 0.6/0.7 are complete.

## Approach

Split into 3 PRs by dependency and reviewability:

**PR0 — Test Infrastructure (tasks 0.6 + 0.7) — FIRST:**
1. Create 4 .NET test projects (Domain.Tests, Application.Tests, Infrastructure.Tests, Api.Tests) with xUnit + Moq + FluentAssertions, add to DocFlow.sln
2. Create vitest.config.ts, src/test/setup.ts, src/test/test-utils.tsx with Vitest + @testing-library/react + MSW
3. Add one smoke test per project confirming the harness compiles and runs
4. Run `dotnet test` and `pnpm test` — both pass

**PR1 — Backend Foundation (tasks 0.1 + 0.2 + 0.3):**
1. Create 5 new enums following existing pattern
2. Create 7 entity classes: private setters, static Crear() factory, audit fields, FK relationships
3. Add 7 EF Core configurations — snake_case columns, schema "docflow", proper FK/index/cascade rules
4. Register 7 new DbSets in DocFlowDbContext
5. Generate migration via `dotnet ef migrations add AddPhase0Entities`
6. **Add unit tests** for each enum, entity factory, and validation rule
7. **Add integration test** confirming migration applies and entities can be seeded/queried

**PR2 — Frontend Foundation (tasks 0.4 + 0.5):**
1. Create 9 atoms following existing pattern (Tailwind, forwardRef, TypeScript props)
2. Create FormField, SearchBar, FileUploader molecules
3. Create TabPanel organism
4. Extract Header → organisms/Header.tsx, Sidebar → organisms/Sidebar.tsx
5. Refactor AppLayout to compose Header + Sidebar + Outlet
6. Create AuthLayout template
7. Create barrel index.ts files
8. **Add component tests** for each atom (render, variants, accessibility)
9. **Add integration tests** for molecules (FormField + RHF, SearchBar, FileUploader) and layouts

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `api/DocFlow.Domain.Tests/` | New | xUnit test project for Domain layer |
| `api/DocFlow.Application.Tests/` | New | xUnit test project for Application layer |
| `api/DocFlow.Infrastructure.Tests/` | New | xUnit test project for Infrastructure layer (integration tests) |
| `api/DocFlow.Api.Tests/` | New | xUnit test project for Api layer (WebApplicationFactory) |
| `api/DocFlow.sln` | Modified | Add 4 test projects to solution |
| `api/DocFlow.Domain/Entities/` | New | 7 new entity files |
| `api/DocFlow.Domain/Enums/` | New | 5 new enum files |
| `api/DocFlow.Infrastructure/Data/Configurations/` | New | 7 new configuration files |
| `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` | Modified | Add 7 DbSets |
| `api/DocFlow.Infrastructure/Data/Migrations/` | New | 1 new migration |
| `ui/vitest.config.ts` | New | Vitest configuration |
| `ui/src/test/setup.ts` | New | Test setup with MSW handlers |
| `ui/src/test/test-utils.tsx` | New | Custom render with providers |
| `ui/src/components/atoms/` | New | 9 new atom files + index.ts |
| `ui/src/components/molecules/` | New | 3 new molecule files |
| `ui/src/components/organisms/` | New+Modified | Header.tsx, Sidebar.tsx, TabPanel.tsx |
| `ui/src/components/templates/AppLayout.tsx` | Modified | Refactor to use Header/Sidebar organisms |
| `ui/src/components/templates/AuthLayout.tsx` | New | Login layout template |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Migration size (7+ tables) | Low | Additive-only migration; clean rollback via `dotnet ef database update` to previous |
| AppLayout refactor breaks InboxPage | Med | Structural only (extract → compose); verify InboxPage renders identically post-refactor |
| Existing Tarea/Observacion simpler than spec | High | Defer updates to later phase; new entities reference Documento via FK only |
| Test infrastructure misconfiguration | Low | PR0 includes smoke tests for both harnesses; `dotnet test` and `pnpm test` must pass before proceeding |
| Test harness slows CI | Low | Vitest is fast by design; xUnit parallelizes by default. Monitor and optimize if needed |

**Mitigated risk:** "No test coverage" is now RESOLVED — tasks 0.6 and 0.7 establish test infrastructure BEFORE feature work begins. Every task 0.1–0.5 includes tests as deliverables.

## Rollback Plan

- **PR0 (test infra):** Remove test projects from .sln, delete test directories, remove vitest.config.ts and test-utils. Revert package.json changes.
- **PR1 (backend):** `dotnet ef database update InitialCreate` reverts DB. Delete entity/config/enum/test files. Remove DbSets from DbContext.
- **PR2 (frontend):** Revert AppLayout.tsx to inline. Delete atom/molecule/organism/template/test files.

## Dependencies

- .NET 9 SDK + EF Core tools (`dotnet-ef`) installed
- Node.js + pnpm for frontend
- PostgreSQL (dev) or SQL Server (prod) accessible

## Success Criteria

- [ ] `dotnet test` passes across all 4 test projects with smoke tests
- [ ] `pnpm test` passes with Vitest smoke test (render component + mock API)
- [ ] `dotnet ef database update` succeeds, creating 7+ new tables in docflow schema
- [ ] All 7 new entities have static `Crear()` factory methods matching specs field requirements
- [ ] Enum unit tests pass for all 5 new enums
- [ ] Entity factory tests pass for all 7 new entities (creation + validation)
- [ ] Integration test confirms migration applies and entities can be seeded/queried
- [ ] All 9 atoms render correctly with variants/sizes + pass component tests
- [ ] FormField integrates with React Hook Form (registers field, displays validation errors) + tests pass
- [ ] AppLayout renders identically after Header/Sidebar extraction (InboxPage works unchanged) + snapshot test passes
- [ ] AuthLayout renders LoginPage centered without sidebar + test passes
- [ ] No barrel file import errors across atoms/molecules

## TDD Mode

After tasks 0.6 and 0.7 are complete, TDD is enabled for all subsequent tasks:
- **0.1–0.3 (backend):** RED (failing entity/enum test) → GREEN (implement minimum) → REFACTOR (clean up)
- **0.4–0.5 (frontend):** RED (failing component test) → GREEN (implement minimum) → REFACTOR (clean up)
- Strict TDD mode can be activated in `openspec/config.yaml` (`apply.tdd: true`) after PR0 is merged.