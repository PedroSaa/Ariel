# Design: Admin Backups Engine — Phase 1

## Technical Approach

Motor async real vía `Channel<Guid>` + `BackgroundService` (mismo patrón `DocDigitalPollingService` pero sin circuit breaker). `TriggerRespaldoCommandHandler` crea `Pendiente`, escribe en Channel, retorna 202. Worker consume uno a la vez: `EnProceso` → dump shell-out → `Completado`/`Fallido` → retención. Download con `PhysicalFileResult`. Frontend reflete estados via badges + botón descarga.

## Architecture Decisions

### Async cola: Channel&lt;Guid&gt; unbounded, single-reader

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Channel&lt;Guid&gt; | Sin dependencias, 1:1 con patrón existente | ✅ |
| MediatR + Outbox | Overkill para cola simple | ❌ |
| RabbitMQ/Hangfire | Dependencia externa, no justificada en Fase 1 | ❌ |

**Por qué**: `DocDigitalPollingService` usa `IServiceScopeFactory` + polling, pero acá necesitamos reacción inmediata. Channel es el equivalente moderno de `BufferBlock<T>` — cero sobrecarga, thread-safe, `SingleReader=true` garantiza un backup a la vez.

### Motor dump: IBackupEngine con proceso externo configurable

`BackupEngine` recibe `BackupSettings`, construye comando según `BackupSettings:Provider` (`PostgreSQL` → `pg_dump`, `SqlServer` → `sqlcmd`), ejecuta con `Process`, redirige a `.sql.gz` via piping interno. Timeout vía `CancellationTokenSource` vinculado al Process.Kill().

### Descarga: PhysicalFileResult con validación

`GET /api/admin/respaldos/{id}/download` valida: `!Completado → 400`, `404 → 404`. Retorna `PhysicalFileResult(filePath, "application/gzip", fileName)`. Sin buffer en RAM.

### Retención: post-backup síncrona en BackgroundService

Después de completar, mismo worker ejecuta: `GetExpiredAsync(maxCount, cutoff)` que retorna los IDs a eliminar (exceso + vencidos), luego `DeleteFiles` + `DeleteRangeAsync` en transacción. Log-warning si archivo no existe en disco (borrado manual).

## Data Flow

```
POST trigger → Handler → Channel.Writer ─┐
                                          ▼
            RespaldoBackgroundService (ExecuteAsync)
                                          │
               ┌──────────────────────────┼──────────────────────┐
               ▼                          ▼                      ▼
        MarcarEnProceso()          BackupEngine.Run()      Fallar()
        (DB update)                (process + timeout)    (cleanup + DB)
               │                          │
               └──────────────────────────┘
                            │
                    Completar(bytes, ruta)
                    RetentionService.Enforce()
                    (delete excess/expired)
```

## File Changes

| File | Acción | Descripción |
|------|--------|-------------|
| `Domain/Enums/EstadoRespaldo.cs` | Modificar | + `EnProceso` |
| `Domain/Entities/Respaldo.cs` | Modificar | + `MarcarEnProceso()`, `Completar()` acepta `ruta` |
| `Domain/Interfaces/IRespaldoRepository.cs` | Modificar | + `GetByIdAsync`, `GetExpiredAsync`, `DeleteRangeAsync` |
| `Infrastructure/Repositories/RespaldoRepository.cs` | Modificar | Implementar nuevos métodos |
| `Infrastructure/BackgroundJobs/RespaldoBackgroundService.cs` | **Crear** | Worker Channel consumer |
| `Infrastructure/Services/BackupEngine.cs` | **Crear** | Shell-out dump + gzip con timeout |
| `Infrastructure/Services/RetentionService.cs` | **Crear** | Enforce MaxBackupCount + RetentionDays |
| `Infrastructure/Options/BackupSettings.cs` | **Crear** | POCO: OutputPath, TimeoutSeconds, MaxBackupCount, RetentionDays, Provider |
| `Infrastructure/DependencyInjection.cs` | Modificar | + Channel singleton, + servicios, + HostedService |
| `Application/Admin/Respaldos/Commands/TriggerRespaldo/TriggerRespaldoCommandHandler.cs` | Modificar | Inject Channel writer, crear Pendiente, encolar |
| `Api/Controllers/AdminRespaldosController.cs` | Modificar | Trigger → 202; + GET download endpoint |
| `Api/appsettings.json` | Modificar | + `BackupSettings` section |
| `ui/src/lib/api/admin/adminRespaldosApi.ts` | Modificar | + `downloadRespaldo(id): Promise<void>` |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Modificar | Badge "En Proceso", botón descarga en fila |

## Interfaces / Contracts

```csharp
// Application (nueva interface para la capa Application)
public interface IBackupEngine
{
    Task<BackupResult> ExecuteAsync(string outputFilePath, CancellationToken ct);
}

public record BackupResult(bool Success, long BytesEscritos, string? ErrorMessage);

public record BackupSettings
{
    public string OutputPath { get; init; } = "./Respaldos";
    public int TimeoutSeconds { get; init; } = 300;
    public int MaxBackupCount { get; init; } = 10;
    public int RetentionDays { get; init; } = 30;
    public string Provider { get; init; } = "PostgreSQL";
}
```

```csharp
// Repository additions
Task<Respaldo?> GetByIdAsync(Guid id);
Task<IReadOnlyList<Respaldo>> GetExpiredAsync(int maxRetained, DateTime retentionCutoff);
Task DeleteRangeAsync(IEnumerable<Respaldo> items);
```

```csharp
// RespaldoBackgroundService — skeleton
public sealed class RespaldoBackgroundService : BackgroundService
{
    private readonly Channel<Guid> _channel;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RespaldoBackgroundService> _logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var id in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            using var scope = _scopeFactory.CreateScope();
            await ProcessBackupAsync(id, scope, stoppingToken);
        }
    }

    private async Task ProcessBackupAsync(Guid id, IServiceScope scope, CancellationToken ct) { … }
}
```

## Testing Strategy

| Capa | Qué probar | Cómo |
|------|-----------|------|
| Unit (Application) | Handler crea Pendiente + escribe en Channel | Mock Channel writer + repo; assert estado |
| Unit (Infrastructure) | BackupEngine — mock Process, assert archivo y timeout | Moq Process wrapper + File system |
| Unit (Infrastructure) | RetentionService — repos mock, assert DeleteRange llamado | Mock repo con N registros |
| Unit (Api) | Controller: trigger → 202, download → 200/400/404 | WebApplicationFactory con mock Mediator |
| Unit (Infrastructure) | BackgroundService — ciclo completo mock | Reflection `InvokeProcessBackupAsync`, mock scope |
| Frontend | Badge "En Proceso", botón descarga en Completado | Vitest + Testing Library |

Tests existentes se actualizan: handler espera `Pendiente` no `Completado`; controller espera `202` no `201`.

## Slicing Decision

**Una sola fase.** Las piezas son interdependientes: download requiere archivo real, archivo real requiere engine, engine requiere BackgroundService, retención requiere completion. Slicing agregaría overhead sin valor real.

## Open Questions

- [ ] Connection string para pg_dump: ¿usar misma de EF Core o una dedicada en BackupSettings? Propongo una dedicada (`BackupSettings:ConnectionString`) para separar concerns.
- [ ] Gzip: ¿integrar en BackupEngine (pipe post-dump) o dejar como parte del comando configurable? Propongo pipe interno para portabilidad Windows/Linux con `System.IO.Compression`.
