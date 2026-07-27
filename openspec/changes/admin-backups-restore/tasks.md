# Tasks: admin-backups-restore

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~400 |
| 400-line budget risk | Medium |
| Chained PRs recommended | No |
| Suggested split | Single PR |
| Delivery strategy | single-pr |
| Chain strategy | size-exception |

Decision needed before apply: Yes
Chained PRs recommended: No
Chain strategy: size-exception
400-line budget risk: Medium

## Phase 1: Foundation — Domain Layer

- [x] 1.1 Create `Domain/Enums/EstadoRestore.cs` — `Pendiente, EnProceso, Completado, Fallido`
- [x] 1.2 Create `Domain/Entities/RestoreLog.cs` — entity (Id, RespaldoId, FechaInicio, FechaFin, Estado, MensajeError) + factory + state methods
- [x] 1.3 Create `Domain/Interfaces/IRestoreLogRepository.cs` — `GetAllAsync, GetByIdAsync, AddAsync, UpdateAsync`
- [x] 1.4 Create `Domain/Interfaces/IRestoreEngine.cs` — `ExecuteAsync(inputFilePath, ct)` → `RestoreResult`
- [x] 2.1 Create `Application/Admin/Respaldos/Interfaces/IBackupNotificationService.cs` — `NotifyBackupFailedAsync, NotifyRestoreCompletedAsync, NotifyRestoreFailedAsync`
- [x] 2.2 Create `Application/Admin/Respaldos/DTOs/RestoreLogDto.cs` — flat DTO with Id, RespaldoId, FechaInicio, FechaFin, Estado, MensajeError
- [x] 2.3 Create `Application/Admin/Respaldos/Commands/RestoreRespaldo/RestoreRespaldoCommand.cs` — Command + Handler (creates RestoreLog Pendiente, enqueues via `Channel<RestoreRequest>`)
- [x] 2.4 Create `Application/Admin/Respaldos/Queries/GetRestoreLogs/GetRestoreLogsQuery.cs` — Query + Handler (lists RestoreLogs by RespaldoId, projects to DTO)
- [x] 3.1 Create `Infrastructure/Data/Configurations/RestoreLogConfiguration.cs` — EF Fluent API (snake_case, table `restore_logs`)
- [x] 3.2 Add `DbSet<RestoreLog> RestoreLogs` to `DocFlowDbContext.cs`
- [x] 3.3 Create `Infrastructure/Repositories/RestoreLogRepository.cs` — EF Core (same pattern as RespaldoRepository)
- [x] 3.4 Create `Infrastructure/Services/RestoreEngine.cs` — shell-out `pg_restore`/`sqlcmd -i` via `IProcessRunner` (same pattern as BackupEngine)
- [x] 3.5 Create `Infrastructure/Services/BackupNotificationService.cs` — stub that logs (implements `IBackupNotificationService`, prepared for SMTP)
- [x] 3.6 Create `Infrastructure/BackgroundJobs/RestoreBackgroundService.cs` — Channel consumer `Channel<RestoreRequest>` (same pattern as RespaldoBackgroundService)
- [x] 3.7 Modify `Infrastructure/DependencyInjection.cs` — register `Channel<RestoreRequest>`, `RestoreBackgroundService`, `RestoreEngine`, `RestoreLogRepository`, `BackupNotificationService`
- [x] 4.1 Modify `Api/Controllers/AdminRespaldosController.cs` — add `POST /{id}/restore` (validates `X-Confirm-Restore` header), `GET /{id}/restore-logs`, fix path traversal in Download (`Path.GetFullPath` guard)
- [x] 4.2 Generate EF migration for `RestoreLog` table
- [x] 5.1 Modify `ui/src/lib/api/admin/adminRespaldosApi.ts` — add `restoreRespaldo(id, confirmName)`, `getRestoreLogs(id)`, `RestoreLogDto` interface
- [x] 5.2 Modify `ui/src/pages/admin/AdminRespaldosPage.tsx` — add "Restaurar" button (visible only for Completado), confirmation dialog (button disabled until exact name typed), "Historial de Restauraciones" table section
- [x] 6.1 Write unit tests: `RestoreRespaldoCommandHandler` — validates header match, creates RestoreLog Pendiente, enqueues
- [x] 6.2 Write unit tests: `GetRestoreLogsQueryHandler` — returns DTOs from mock repo
- [x] 6.3 Write integration tests: `AdminRespaldosControllerTests` — restore with correct header → 202, without header → 400, path traversal `../` in Ruta → 400
- [x] 6.4 Write UI tests: `AdminRespaldosPage.test.tsx` — "Restaurar" button visible for Completado, confirm button disabled until exact name, restore history renders
