# Design: admin-backups-restore

## Technical Approach

Extender el módulo `admin-respaldos` con un canal `Channel<RestoreRequest>` independiente + `RestoreBackgroundService` que ejecuta `pg_restore`/`sqlcmd -i`. Se agrega entidad `RestoreLog` para tracking, confirmación destructiva vía header `X-Confirm-Restore`, y notificaciones por email. Se corrige path traversal en download validando que `Ruta` esté dentro de `OutputPath`. Un solo PR (~400 líneas).

## Architecture Decisions

### Decisión: Canal separado para restore

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Reusar `Channel<Guid>` existente | Restore bloquea backups si ambos comparten cola | ❌ |
| `Channel<RestoreRequest>` nuevo | Más DI, pero aislamiento total | ✅ — Mismo patrón que backup, sin acoplar |

`RestoreRequest` = `{ RespaldoId: Guid, RestoreLogId: Guid }`.

### Decisión: Confirmación vía header vs body

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Header `X-Confirm-Restore` | Validación en una línea en el controller | ✅ — Sin cambios en MediatR pipeline |
| Body en Command | Requiere FluentValidation + Behavior | ❌ — Overkill para una comparación simple |

### Decisión: `RestoreLog` como entidad nueva vs extender `Respaldo`

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Extender `Respaldo` con `RestoreAttempts` | Lifecycle distinto; contaminaría la entidad de backup | ❌ |
| `RestoreLog` nueva | Tabla separada, tracking granular | ✅ |

### Decisión: Notificaciones

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Email real (SMTP) | No existe infraestructura SMTP hoy | ❌ |
| Log + evento BD | Simple, registra intentos | ✅ — `BackupNotificationService` stub que escribe log; interfaz preparada para SMTP futuro |

### Decisión: Path traversal fix

Validar con `Path.GetFullPath(Ruta).StartsWith(Path.GetFullPath(OutputPath))` en el controller antes de `PhysicalFile()`.

## Data Flow

```
POST /api/admin/respaldos/{id}/restore
  │ X-Confirm-Restore: {nombre}
  │
  ▼
Controller: valida header == Respaldo.Nombre
  │
  ▼
Command → RestoreLog (Pendiente) → Channel<RestoreRequest>
  │
  ▼
RestoreBackgroundService
  ├→ RestoreLog → EnProceso
  ├→ RestoreEngine.ExecuteAsync() → pg_restore / sqlcmd -i
  ├→ Éxito  → RestoreLog → Completado
  └→ Falla  → RestoreLog → Fallido + BackupNotificationService.Notify()
```

## File Changes

| File | Acción | Descripción |
|------|--------|-------------|
| `Domain/Enums/EstadoRestore.cs` | Crear | `Pendiente, EnProceso, Completado, Fallido` |
| `Domain/Entities/RestoreLog.cs` | Crear | Entidad con Id, RespaldoId, FechaInicio, FechaFin, Estado, MensajeError |
| `Domain/Interfaces/IRestoreLogRepository.cs` | Crear | `GetAllAsync, GetByIdAsync, AddAsync, UpdateAsync` |
| `Domain/Interfaces/IRestoreEngine.cs` | Crear | `ExecuteAsync(Respaldo, CancellationToken)` → `RestoreResult` |
| `Application/Admin/Respaldos/Interfaces/IBackupNotificationService.cs` | Crear | `NotifyBackupFailed, NotifyRestoreCompleted, NotifyRestoreFailed` |
| `Application/Admin/Respaldos/Commands/RestoreRespaldo/RestoreRespaldoCommand.cs` | Crear | Command + Handler (crea RestoreLog, enqueue) |
| `Application/Admin/Respaldos/Queries/GetRestoreLogs/GetRestoreLogsQuery.cs` | Crear | Query + Handler (lista RestoreLogs del respaldo) |
| `Application/Admin/Respaldos/DTOs/RestoreLogDto.cs` | Crear | DTO plano |
| `Infrastructure/Repositories/RestoreLogRepository.cs` | Crear | EF Core |
| `Infrastructure/Services/RestoreEngine.cs` | Crear | Shell-out, mismo patrón que BackupEngine |
| `Infrastructure/Services/BackupNotificationService.cs` | Crear | Stub que logea (preparado para email real) |
| `Infrastructure/BackgroundJobs/RestoreBackgroundService.cs` | Crear | Channel consumer, mismo patrón que RespaldoBackgroundService |
| `Infrastructure/Data/Configurations/RestoreLogConfiguration.cs` | Crear | EF Fluent API |
| `Api/Controllers/AdminRespaldosController.cs` | Modificar | `+Restore`, `+GetRestoreLogs`, fix path traversal en Download |
| `Infrastructure/DependencyInjection.cs` | Modificar | Registrar nuevos servicios, channel, hosted service |
| `ui/src/lib/api/admin/adminRespaldosApi.ts` | Modificar | `+restoreRespaldo`, `+getRestoreLogs`, `+RestoreLogDto` |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Modificar | Botón Restaurar + diálogo confirmación + historial |
| `ui/src/pages/admin/AdminRespaldosPage.test.tsx` | Modificar | Tests nuevos |

## Interfaces / Contracts

```csharp
// Domain
public enum EstadoRestore { Pendiente, EnProceso, Completado, Fallido }

public class RestoreLog
{
    public Guid Id { get; private set; }
    public Guid RespaldoId { get; private set; }
    public DateTime FechaInicio { get; private set; }
    public DateTime? FechaFin { get; private set; }
    public EstadoRestore Estado { get; private set; }
    public string? MensajeError { get; private set; }
    // factory + state methods
}

public interface IRestoreLogRepository
{
    Task<IReadOnlyList<RestoreLog>> GetAllAsync();
    Task<RestoreLog?> GetByIdAsync(Guid id);
    Task AddAsync(RestoreLog log);
    Task UpdateAsync(RestoreLog log);
}

// Application
public interface IRestoreEngine
{
    Task<RestoreResult> ExecuteAsync(string inputFilePath, CancellationToken ct);
}

public interface IBackupNotificationService
{
    Task NotifyBackupFailedAsync(string backupName, string error);
    Task NotifyRestoreCompletedAsync(string backupName);
    Task NotifyRestoreFailedAsync(string backupName, string error);
}
```

## Testing Strategy

| Capa | Qué probar | Cómo |
|------|-----------|------|
| Unit (Application) | `RestoreRespaldoCommandHandler` — validación, enqueue | Moq + Channel |
| Unit (Application) | `GetRestoreLogsQueryHandler` — retorna DTOs | Moq |
| Integration (Api) | Restore endpoint — header correcto → 202, sin header → 400 | WebApplicationFactory |
| Integration (Api) | Path traversal — `../` en Ruta → 400 | WebApplicationFactory |
| Unit (UI) | Diálogo confirmación — botón disabled hasta escribir nombre exacto | Vitest + Testing Library |
| Unit (UI) | Historial restauraciones renderiza | Vitest |

## Migration / Rollout

No migration requerida. `RestoreLog` se crea con nueva migration EF. Rollback: revertir commit + `dotnet ef migrations remove`.

## Open Questions

- [ ] `BackupNotificationService` — ¿stub que solo logea, o se implementa un envío real? Dependencia: no existe infraestructura SMTP. Se diseña como stub.
- [ ] `pg_restore` timeout — ¿mismo valor que backup o configuración separada? Se reusa `BackupSettings.TimeoutSeconds` por ahora.

## Slicing

**Un solo PR.** Budget ~400 líneas:
- Domain: ~60 líneas
- Application: ~80 líneas
- Infrastructure: ~150 líneas
- Tests (backend): ~60 líneas
- Frontend: ~50 líneas
- Total: ~400. Entra en un slice.
