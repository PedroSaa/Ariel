# Tasks: admin-backups-phase2 — Scheduler + Config Persistente + Retención

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~770 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR 1: Backend → PR 2: Frontend |
| Delivery strategy | ask-on-risk |
| Chain strategy | pending |

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: pending
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Backend: entity, infra, CQRS, API, scheduler, retention, backend tests | PR 1 | base=main; ~550 lines |
| 2 | Frontend: API client, tabs, config form, UI tests | PR 2 | base=main; ~220 lines |

## Phase 1: Foundation

- [x] 1.1 Create `Domain/Entities/RespaldoConfig.cs` with Crear/Actualizar factory methods
- [x] 1.2 Create `Infrastructure/Data/Configurations/RespaldoConfigConfiguration.cs` — EF Fluent API, snake_case
- [x] 1.3 Add `GetRespaldoConfigAsync`, `UpsertRespaldoConfigAsync`, `GetLastBackupAsync` to `IRespaldoRepository`
- [x] 1.4 Implement 3 new methods in `Infrastructure/Repositories/RespaldoRepository.cs`
- [x] 1.5 Run `Add-Migration` to create `respaldos_config` table

## Phase 2: Application Layer

- [x] 2.1 Create `RespaldoConfigDto.cs` with all config fields mapped
- [x] 2.2 Create `UpsertRespaldoConfigCommand` + Handler (writes via repo) + FluentValidation (intervalo>0, retencion>=0)
- [x] 2.3 Create `GetRespaldoConfigQuery` + Handler (reads from repo, maps to DTO)

## Phase 3: API + Scheduler + Retention

- [x] 3.1 Add GET/PUT `/api/admin/respaldos/config` to `AdminRespaldosController` with `[Authorize(Roles="Administrador")]`
- [x] 3.2 Create `RespaldoSchedulerService.cs` — PeriodicTimer 60s, reads config, seeds if null, enqueues via Channel when due
- [x] 3.3 Update `RetentionService.cs` — inject `IRespaldoRepository`, read MaxBackupCount/RetentionDays from RespaldoConfig
- [x] 3.4 Register `RespaldoSchedulerService` as HostedService in `DependencyInjection.cs`

## Phase 4: Frontend

- [x] 4.1 Add `getRespaldoConfig()` / `updateRespaldoConfig()` types + functions to `adminRespaldosApi.ts`
- [x] 4.2 Create `RespaldoConfigForm.tsx` — form fields, client validation, save button disabled on invalid
- [x] 4.3 Update `AdminRespaldosPage.tsx` — add TabPanel with "Respaldos" | "Configuración" tabs

## Phase 5: Testing

- [x] 5.1 Unit: `UpsertRespaldoConfigCommandHandler` verifies upsert + DTO; Validator rejects intervalo=0
- [x] 5.2 Unit: `GetRespaldoConfigQueryHandler` returns DTO from mock repo
- [x] 5.3 Unit: `RespaldoSchedulerService` enqueues when enabled+due; skips when disabled or within interval; seeds when null
- [x] 5.4 Unit: `RetentionService` reads MaxBackupCount/RetentionDays from RespaldoConfig
- [x] 5.5 Integration: GET/PUT config endpoints via WebApplicationFactory — 200, 400, 401, 403 scenarios
- [x] 5.6 UI: `RespaldoConfigForm` renders all fields, save disabled on invalid input
- [x] 5.7 UI: `AdminRespaldosPage` renders both tabs
