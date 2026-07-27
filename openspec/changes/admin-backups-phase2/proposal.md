# Proposal: admin-backups-phase2 — Scheduler + Config Persistente + Retención

## Intent

Phase 1 entregó un motor de respaldos funcional pero configurado 100% vía `appsettings.json` (hardcoded). Sin scheduler — solo trigger manual. Phase 2 migra la configuración a BD, agrega scheduler automático, y expone retención configurable desde UI, eliminando la necesidad de editar archivos para operar respaldos.

## Scope

### In Scope
- Entidad `RespaldoConfig` con campos tipados (intervalo, habilitado, retención, output path, timeout)
- `GET/PUT /api/admin/respaldos/config` — endpoints dedicados de configuración
- `RespaldoSchedulerService` — BackgroundService con `PeriodicTimer` que encola vía Channel existente
- Seed automático desde `appsettings.json` al primer arranque si no hay config en BD
- Tabs (Respaldos | Configuración) en `AdminRespaldosPage` con formulario de configuración
- Pruebas: scheduler service, config endpoints, UI de configuración

### Out of Scope
- Restauración de respaldos
- Cifrado (encryption at rest)
- Cloud storage (S3, Azure Blob, SFTP)
- Scheduler con cron completo / días de semana
- Notificaciones (email, alertas in-app)
- Monitoreo / health check de respaldos

## Capabilities

### New Capabilities
None — todo son deltas sobre el spec existente.

### Modified Capabilities
- `admin-respaldos`: scheduler automático (intervalo simple + hora opcional), configuración persistente con entidad dedicada `RespaldoConfig`, retención configurable (MaxBackupCount, RetentionDays) desde UI, toggle de habilitación del scheduler

## Approach

Entidad `RespaldoConfig` con campos tipados. `RespaldoSchedulerService` (PeriodicTimer cada 60s) lee config desde BD, verifica si debe ejecutar según intervalo/hora, y escribe en el mismo `Channel<Guid>` del trigger manual. El worker `RespaldoBackgroundService` NO se modifica — el Channel single-reader serializa ejecución. Endpoints `GET/PUT /api/admin/respaldos/config` en el controller existente. UI con tabs en `AdminRespaldosPage` (Respaldos | Configuración). `BackupSettings.cs` se depreca — valores en `appsettings.json` sirven como seed inicial si BD está vacía.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `Domain/Entities/RespaldoConfig.cs` | New | Entidad tipada para config de respaldos |
| `Domain/Interfaces/IRespaldoRepository.cs` | Modified | + queries para config y scheduler |
| `Infrastructure/BackgroundJobs/RespaldoSchedulerService.cs` | New | Scheduler con PeriodicTimer |
| `Infrastructure/Repositories/RespaldoRepository.cs` | Modified | + métodos config |
| `Infrastructure/Data/Configurations/` | New | EF config para RespaldoConfig |
| `Infrastructure/Configuration/BackupSettings.cs` | Removed | Migrar a seed |
| `Api/Controllers/AdminRespaldosController.cs` | Modified | + GET/PUT config |
| `Application/Admin/Respaldos/Commands/UpsertRespaldoConfig/` | New | Command + Handler + Validator |
| `Application/Admin/Respaldos/Queries/GetRespaldoConfig/` | New | Query + Handler |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Modified | + tabs + form config |
| `openspec/specs/admin-respaldos/spec.md` | Modified | + reqs scheduler + config |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Overlap scheduler + manual backup | Low | Channel single-reader serializa; scheduler verifica último backup antes de encolar |
| Config migration: appsettings → BD | Medium | Seed automático desde appsettings si BD vacía; sin cambios breaking en runtime |

## Rollback Plan

Revert commits del scheduler y endpoints config. Eliminar tabla `RespaldoConfig` (migration down). Restaurar `BackupSettings.cs`. La UI de respaldos vuelve a estado Phase 1.

## Dependencies

- Migration EF Core para tabla `RespaldoConfig`
- Phase 1 completa (Channel, worker, engine, retention service)

## Success Criteria

- [ ] Scheduler ejecuta respaldo automáticamente según intervalo configurado desde UI
- [ ] Admin puede cambiar retención (MaxBackupCount, RetentionDays) desde UI sin reiniciar
- [ ] Admin puede pausar/reanudar scheduler sin perder configuración
- [ ] Seed automático funciona en BD vacía desde appsettings.json
- [ ] Todos los tests existentes de Phase 1 siguen pasando sin modificación
- [ ] Cobertura >= 80% en código nuevo (scheduler, config endpoints, UI form)
