# Tasks: Admin Backups Engine — Phase 1

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~550–650 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR 1 (Backend Engine) → PR 2 (Download + Frontend) |
| Delivery strategy | ask-on-risk |
| Chain strategy | stacked-to-main |

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: stacked-to-main
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Backend Engine: Domain, Infrastructure, Handler, DI, settings + tests | PR 1 | Base = main; engine, worker, retention, repo methods, handler rewrite |
| 2 | Download + Frontend: Controller endpoint, API client, page UI + tests | PR 2 | Base = main; depends on PR 1's new engine/retention services |

## Phase 1: Foundation — Domain + Interfaces + Config

- [x] 1.1 Add `EnProceso` to `api/DocFlow.Domain/Enums/EstadoRespaldo.cs`
- [x] 1.2 Add `MarcarEnProceso()` and `Completar(string ruta, long bytes)` to `api/DocFlow.Domain/Entities/Respaldo.cs`
- [x] 1.3 Add `GetByIdAsync`, `GetExpiredAsync(maxRetained, cutoff)`, `DeleteRangeAsync` to `api/DocFlow.Domain/Interfaces/IRespaldoRepository.cs`
- [x] 1.4 Implement new repo methods in `api/DocFlow.Infrastructure/Repositories/RespaldoRepository.cs`
- [x] 1.5 Create `api/DocFlow.Application/Admin/Respaldos/Interfaces/IBackupEngine.cs` with `BackupResult` record
- [x] 1.6 Create `api/DocFlow.Infrastructure/Configuration/BackupSettings.cs` (POCO: Provider, OutputPath, TimeoutSeconds, MaxBackupCount, RetentionDays)
- [x] 1.7 Add `BackupSettings` section to `api/DocFlow.Api/appsettings.json`

## Phase 2: Engine + Worker + Retention

- [x] 2.1 Create `api/DocFlow.Infrastructure/Services/BackupEngine.cs` — shell-out `pg_dump`/`sqlcmd`, pipe to `.sql.gz`, timeout via process kill
- [x] 2.2 Create `api/DocFlow.Infrastructure/Services/RetentionService.cs` — enforce `MaxBackupCount` + `RetentionDays` after completion
- [x] 2.3 Create `api/DocFlow.Infrastructure/BackgroundJobs/RespaldoBackgroundService.cs` — `Channel<Guid>` single-reader consumer, Pendiente→EnProceso→Completado/Fallido, calls BackupEngine then RetentionService
- [x] 2.4 Register `Channel<Guid>.Singleton`, `IBackupEngine→BackupEngine`, `IRetentionService→RetentionService`, `RespaldoBackgroundService` in `api/DocFlow.Infrastructure/DependencyInjection.cs`

## Phase 3: Integration — Handler + Controller + Frontend

- [x] 3.1 Rewrite `api/DocFlow.Application/.../TriggerRespaldoCommandHandler.cs` — inject `Channel<Guid>.Writer`, create Pendiente, enqueue, return 202-compatible DTO
- [x] 3.2 Add `GET /api/admin/respaldos/{id}/download` to `api/DocFlow.Api/Controllers/AdminRespaldosController.cs` — validate state, return `PhysicalFileResult`
- [x] 3.3 Change trigger response from 201→202 in `AdminRespaldosController.cs`
- [x] 3.4 Add `downloadRespaldo(id): Promise<void>` to `ui/src/lib/api/admin/adminRespaldosApi.ts`
- [x] 3.5 Update `ui/src/pages/admin/AdminRespaldosPage.tsx` — "En Proceso" badge, download button only on Completado, trigger returns 202

## Phase 4: Tests

- [x] 4.1 Update `api/DocFlow.Api.Tests/Controllers/AdminRespaldosControllerTests.cs` — trigger→202
- [x] 4.2 Update `api/DocFlow.Application.Tests/.../TriggerRespaldoCommandHandlerTests.cs` — expects Pendiente, not Completado; inject Channel mock
- [x] 4.3 Create `api/DocFlow.Infrastructure.Tests/Services/BackupEngineTests.cs` — mock Process, assert file creation and timeout kill
- [x] 4.4 Create `api/DocFlow.Infrastructure.Tests/Services/RetentionServiceTests.cs` — mock repo, assert DeleteRange called for excess/expired
- [x] 4.5 Create `api/DocFlow.Infrastructure.Tests/BackgroundJobs/RespaldoBackgroundServiceTests.cs` — mock scope, assert full lifecycle
- [x] 4.6 Update `ui/src/pages/admin/AdminRespaldosPage.test.tsx` — add "En Proceso" badge and download button scenarios
