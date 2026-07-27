# Tasks: Stabilize Admin Configuración

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~500 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR 1 → PR 2 → PR 3 |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

```
Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High
```

### Suggested Work Units

| Unit | Goal | Likely PR | Base Boundary |
|------|------|-----------|---------------|
| 1 | Spec delta + Seed data | PR 1 | feature/tracker branch |
| 2 | Frontend DTO + Page + UI test | PR 2 | PR 1 branch |
| 3 | Backend tests (handlers + validator + controller) | PR 3 | PR 2 branch |

## Phase 1: Foundation (Spec + Seed Data)

- [x] 1.1 **Apply delta spec** — Replace `openspec/specs/admin-configuracion/spec.md` with delta (PUT route, DTO shape, seed entries). No code deps.
- [x] 1.2 **Add seed data** — Insert 4 idempotent `ConfiguracionSistema` entries in `api/DocFlow.Infrastructure/Data/DataSeeder.cs`. Guarded by `AnyAsync()`.

## Phase 2: Backend Tests

- [x] 2.1 **List handler tests** — `api/DocFlow.Application.Tests/Admin/Configuracion/Queries/ListConfiguracion/ListConfiguracionQueryHandlerTests.cs` — verify returns entries (~35 lines).
- [x] 2.2 **GetByClave handler tests** — `api/DocFlow.Application.Tests/Admin/Configuracion/Queries/GetConfiguracion/GetConfiguracionQueryHandlerTests.cs` — verify found + throws on missing (~55 lines).
- [x] 2.3 **Upsert handler tests** — `api/DocFlow.Application.Tests/Admin/Configuracion/Commands/UpsertConfiguracion/UpsertConfiguracionCommandHandlerTests.cs` — verify creates new + updates existing (~70 lines).
- [x] 2.4 **Validator tests** — `api/DocFlow.Application.Tests/Admin/Configuracion/Commands/UpsertConfiguracion/UpsertConfiguracionCommandValidatorTests.cs` — reject empty clave/valor (~35 lines).
- [x] 2.5 **Controller tests** — `api/DocFlow.Api.Tests/Controllers/AdminConfiguracionControllerTests.cs` — List (200), GetByClave (200/404), Upsert (200), `[Authorize]` attribute (~130 lines).

## Phase 3: Frontend (DTO + Page + Tests)

- [x] 3.1 **Fix DTO types** — `ui/src/lib/api/admin/adminConfiguracionApi.ts`: add `id` and `actualizadoEn` to `ConfiguracionDto`, make `descripcion` required in `ConfiguracionDto` (left optional in `UpsertConfiguracionData` per user instruction — deviates from design which had it required in both).
- [x] 3.2 **Update page** — `ui/src/pages/admin/AdminConfiguracionPage.tsx`: table `key` → `id`, add `actualizadoEn` column, remove `?? '—'` fallback for `descripcion` (now always present).
- [x] 3.3 **UI page tests** — `ui/src/pages/admin/AdminConfiguracionPage.test.tsx` — 2 tests: renders 4 entries, submits upsert payload on edit+save (80 lines, no snapshots).

## Summary

| Phase | Tasks | Focus |
|-------|-------|-------|
| Phase 1 | 2 | Spec + Seed |
| Phase 2 | 5 | Backend tests |
| Phase 3 | 3 | Frontend |
| **Total** | **10** | |

### Implementation Order

Phase 1 → Phase 3 → Phase 2 for delivery (frontend changes are zero-risk additive; backend tests verify existing behavior and can land last). Within each phase, tasks are ordered by dependency.
