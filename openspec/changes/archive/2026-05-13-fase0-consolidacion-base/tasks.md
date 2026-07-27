# Tasks: Fase 0 — Consolidación de Base

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~1600–2100 (across 3 PRs) |
| 400-line budget risk | High (PR2 likely >400 lines) |
| Chained PRs recommended | Yes |
| Suggested split | PR0 (test-infra) → PR1 (backend-entities) → PR2 (frontend-atoms-layouts) |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Test infrastructure (backend + frontend harnesses + smoke tests) | PR0 (test-infra) | base: feature/fase0-consolidacion-base; merge first |
| 2 | Domain enums + entities + EF configs + migration + tests | PR1 (backend-entities) | base: PR0 branch; depends on PR0 |
| 3 | Atoms + molecules + organisms extraction + layouts + tests | PR2 (frontend-atoms-layouts) | base: PR1 branch; depends on PR0 |

## Phase 1: Test Infrastructure (PR0)

- [x] 1.1 Create `DocFlow.Domain.Tests` xUnit project with Moq + FluentAssertions, reference DocFlow.Domain, add smoke test asserting `Documento.Crear()` works — commit: `test: add Domain.Tests project with smoke test`
- [x] 1.2 Create `DocFlow.Application.Tests` xUnit project with Moq + FluentAssertions, reference DocFlow.Application, add smoke test asserting test runner executes — commit: `test: add Application.Tests project with smoke test`
- [x] 1.3 Create `DocFlow.Infrastructure.Tests` xUnit project with Moq + FluentAssertions, reference DocFlow.Infrastructure, add smoke test asserting InMemory DbContext can be created — commit: `test: add Infrastructure.Tests project with smoke test`
- [x] 1.4 Create `DocFlow.Api.Tests` xUnit project with WebApplicationFactory setup, add smoke test asserting app builds — commit: `test: add Api.Tests project with smoke test`
- [x] 1.5 Add all 4 test projects to `DocFlow.sln`, run `dotnet test` and verify all pass — commit: `test: register test projects in solution`
- [x] 1.6 Add Vitest + @testing-library/react + @testing-library/user-event + MSW to `ui/package.json`, create `ui/vitest.config.ts` with react plugin, jsdom environment, setup file, path alias — commit: `test: add vitest config and dependencies`
- [x] 1.7 Create `ui/src/test/setup.ts` with MSW server lifecycle, create `ui/src/test/test-utils.tsx` with custom render + ThemeProvider + QueryClientProvider wrapper — commit: `test: add test setup and custom render utility`
- [x] 1.8 Create `ui/src/test/setup-smoke.test.tsx` smoke test: render Button with text "Smoke", assert visible, verify MSW intercept — commit: `test: add frontend smoke test`

## Phase 2: Backend Entities (PR1)

- [x] 2.1 Create 5 enum files in `DocFlow.Domain/Enums/`: EstadoExpediente, EstadoFactura, EstadoOIRS, TipoDTE, EstadoArchivador — plus unit tests for each enum's values — commit: `feat: add Phase 0 domain enums with value coverage tests`
- [x] 2.2 Create `Expediente.cs` and `Hito.cs` in `DocFlow.Domain/Entities/` with private setters, Crear() factories, state methods — plus unit tests for factory, state transitions, invalid transitions — commit: `feat: add Expediente and Hito entities with tests`
- [x] 2.3 Create `Proveedor.cs` and `Factura.cs` in `DocFlow.Domain/Entities/` with Crear(), Activar/Desactivar, state machine — plus unit tests — commit: `feat: add Proveedor and Factura entities with tests`
- [x] 2.4 Create `Archivador.cs`, `Prestamo.cs`, and `SolicitudOIRS.cs` in `DocFlow.Domain/Entities/` — plus unit tests for each including state transitions and validation rules — commit: `feat: add Archivador, Prestamo, SolicitudOIRS entities with tests`
- [x] 2.5 Create 7 EF Core configurations in `Infrastructure/Data/Configurations/` following DocumentoConfiguration pattern (snake_case, schema docflow, FKs, indexes, unique constraints) — commit: `feat: add EF Core configurations for Phase 0 entities`
- [x] 2.6 Add 7 DbSets to `DocFlowDbContext.cs`, run `dotnet ef migrations add AddPhase0Entities`, verify migration is additive — commit: `feat: register DbSets and generate Phase 0 migration`
- [x] 2.7 Add infrastructure integration test: apply migration to InMemory/SQLite, seed all 7 entity types, query with FK navigation, verify unique constraints — commit: `test: add migration seed-and-query integration test`

## Phase 3: Frontend Foundation (PR2)

- [ ] 3.1 Create `Label.tsx`, `Icon.tsx`, `Checkbox.tsx`, `Divider.tsx` atoms (forwardRef, Tailwind join, displayName) + unit tests — commit: `feat: add Label, Icon, Checkbox, Divider atoms with tests`
- [ ] 3.2 Create `Radio.tsx`, `Toggle.tsx`, `Avatar.tsx`, `Tooltip.tsx` atoms + unit tests — commit: `feat: add Radio, Toggle, Avatar, Tooltip atoms with tests`
- [ ] 3.3 Create `Datepicker.tsx` atom (native `<input type="date">`, Tailwind, forwardRef) + unit test — commit: `feat: add Datepicker atom with tests`
- [ ] 3.4 Update `atoms/index.ts` barrel with all 9 new exports + update `molecules/index.ts` — commit: `feat: add barrel exports for new atoms and molecules`
- [ ] 3.5 Create `FormField.tsx` molecule (Label + Input + error, RHF register integration) + integration test with React Hook Form — commit: `feat: add FormField molecule with RHF integration test`
- [ ] 3.6 Create `SearchBar.tsx` molecule (Icon + Input + debounce + clear) + unit test — commit: `feat: add SearchBar molecule with debounce test`
- [ ] 3.7 Create `FileUploader.tsx` molecule (drag&drop, max size, accept, RHF) + unit test — commit: `feat: add FileUploader molecule with validation test`
- [ ] 3.8 Create `TabPanel.tsx` organism (ARIA tablist/tab/tabpanel, keyboard nav) + unit test — commit: `feat: add TabPanel organism with keyboard navigation test`
- [ ] 3.9 Extract `Header.tsx` and `Sidebar.tsx` organisms from AppLayout with typed props, preserving identical rendered output — + snapshot tests comparing before/after — commit: `refactor: extract Header and Sidebar into standalone organisms`
- [ ] 3.10 Refactor `AppLayout.tsx` to compose `<Header>` + `<Sidebar>` + `<Outlet>`, create `AuthLayout.tsx` (centered card, no sidebar, brand) + AppLayout integration test + AuthLayout test — commit: `refactor: AppLayout composes organisms; add AuthLayout template`