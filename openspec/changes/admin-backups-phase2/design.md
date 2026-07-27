# Design: RespaldoConfig Persistente + Scheduler Automático

## Technical Approach

Una entidad `RespaldoConfig` en Domain reemplaza a `BackupSettings` como fuente de verdad en runtime. `BackupSettings` (appsettings.json) sirve solo como seed inicial. `RespaldoSchedulerService` (BackgroundService nuevo) usa `PeriodicTimer` (60s) para evaluar si debe encolar un respaldo, escribiendo en el mismo `Channel<Guid>` del trigger manual — el worker existente (`RespaldoBackgroundService`) NO se modifica. `RetentionService` migra de `BackupSettings` a `RespaldoConfig`. Endpoints GET/PUT en el controller existente. UI con tabs (Respaldos + Configuración).

**Slice único**: los cambios están acoplados (entidad → endpoints → scheduler → retention → UI). Una sola entrega.

## Architecture Decisions

### Decision: RespaldoConfig como entidad separada (no extender tabla respaldos)

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Columna JSON en tabla `respaldos` | Acopla schema a una fila única | ❌ |
| Tabla `RespaldoConfig` single-row | Schema tipado, migración simple, sin reports | ✅ |
| `RespaldoRepository` extendido con métodos config | Menos clases, pero mezcla concerns | ✅ se extiende `IRespaldoRepository` con 3 métodos nuevos |

### Decision: Seed en primer arranque del scheduler

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Seed en Program.cs | Scope manual, acopla startup | ❌ |
| HostedService dedicado | Más boilerplate | ❌ |
| `RespaldoSchedulerService` seed en `ExecuteAsync` | Un solo servicio, idempotente, no requiere registro extra | ✅ |

### Decision: `RetentionService` lee desde `RespaldoConfig`

`RetentionService` inyecta `IRespaldoRepository` y obtiene config vía `GetRespaldoConfigAsync()`. Se elimina dependencia a `BackupSettings`. Esto unifica la política de retención en runtime.

### Decision: Scheduler escribe al mismo Channel

No se crea un reader separado. `Channel<Guid>` single-reader serializa automáticamente scheduler + manual trigger. El scheduler previene duplicados verificando que no exista un `Respaldo` en estado `Pendiente` o `EnProceso`.

## Data Flow

```
GET/PUT /api/admin/respaldos/config
  └─→ AdminRespaldosController
       └─→ GetRespaldoConfigQuery / UpsertRespaldoConfigCommand
            └─→ IRespaldoRepository (extendido)
                 └─→ RespaldoConfig (tabla)

RespaldoSchedulerService (PeriodicTimer 60s)
  ├─ Lee RespaldoConfig de BD
  ├─ Verifica Habilitado && tiempo transcurrido && sin backup pendiente
  └─ Escribe Guid en ChannelWriter<Guid>
       └─→ RespaldoBackgroundService (existente, no se toca)
            └─→ BackupEngine → RetentionService (lee de RespaldoConfig ahora)

Seed:
  Primer ciclo del scheduler → no hay config → crea desde BackupSettings → guarda
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `Domain/Entities/RespaldoConfig.cs` | Create | Entidad con IntervaloMinutos, Habilitado, MaxBackupCount, RetentionDays, OutputPath, TimeoutMinutos |
| `Domain/Interfaces/IRespaldoRepository.cs` | Modify | + GetRespaldoConfigAsync, UpsertRespaldoConfigAsync, GetLastBackupAsync |
| `Infrastructure/Data/Configurations/RespaldoConfigConfiguration.cs` | Create | EF Fluent API, snake_case |
| `Infrastructure/Repositories/RespaldoRepository.cs` | Modify | Implementar 3 nuevos métodos del interface |
| `Infrastructure/BackgroundJobs/RespaldoSchedulerService.cs` | Create | BackgroundService con PeriodicTimer, seed, y lógica de encolamiento |
| `Infrastructure/Services/RetentionService.cs` | Modify | Leer MaxBackupCount/RetentionDays desde RespaldoConfig en vez de BackupSettings |
| `Infrastructure/DependencyInjection.cs` | Modify | Registrar RespaldoSchedulerService como HostedService |
| `Infrastructure/Configuration/BackupSettings.cs` | Keep (deprecated) | Solo como fuente de seed, no se elimina |
| `Application/Admin/Respaldos/DTOs/RespaldoConfigDto.cs` | Create | DTO con todos los campos |
| `Application/Admin/Respaldos/Commands/UpsertRespaldoConfig/UpsertRespaldoConfigCommand.cs` | Create | Command + Handler + FluentValidation |
| `Application/Admin/Respaldos/Queries/GetRespaldoConfig/GetRespaldoConfigQuery.cs` | Create | Query + Handler |
| `Api/Controllers/AdminRespaldosController.cs` | Modify | + GET/PUT /api/admin/respaldos/config |
| `Infrastructure/Data/Migrations/` | Create | Migration EF para tabla `respaldos_config` |
| `ui/src/lib/api/admin/adminRespaldosApi.ts` | Modify | + getRespaldoConfig, updateRespaldoConfig + tipos |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Modify | Agregar tabs (Respaldos \| Configuración) con TabPanel |
| `ui/src/pages/admin/RespaldoConfigForm.tsx` | Create | Formulario de configuración (scope del tab) |

## Interfaces / Contracts

### RespaldoConfig (Domain Entity)

```csharp
public class RespaldoConfig
{
    public Guid Id { get; private set; }
    public int IntervaloMinutos { get; private set; }
    public bool Habilitado { get; private set; }
    public int MaxBackupCount { get; private set; }
    public int RetentionDays { get; private set; }
    public string OutputPath { get; private set; } = "./Respaldos";
    public int TimeoutMinutos { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    private RespaldoConfig() { }

    public static RespaldoConfig Crear(Guid id, int intervalo, bool habilitado,
        int maxBackupCount, int retentionDays, string outputPath, int timeoutMinutos);

    public void Actualizar(int intervalo, bool habilitado, int maxBackupCount,
        int retentionDays, string outputPath, int timeoutMinutos);
}
```

### IRespaldoRepository — métodos nuevos

```csharp
Task<RespaldoConfig?> GetRespaldoConfigAsync();
Task UpsertRespaldoConfigAsync(RespaldoConfig config);
Task<Respaldo?> GetLastBackupAsync();
```

### Endpoints

| Método | Path | Request | Response | Auth |
|--------|------|---------|----------|------|
| GET | `/api/admin/respaldos/config` | — | `200 + RespaldoConfigDto` | Administrador |
| PUT | `/api/admin/respaldos/config` | `RespaldoConfigDto` | `200 + RespaldoConfigDto` | Administrador |

### Validation (FluentValidation)

- `IntervaloMinutos` > 0 (≥ 15 recomendado)
- `MaxBackupCount` ≥ 0
- `RetentionDays` ≥ 0
- `TimeoutMinutos` > 0
- `OutputPath` no vacío

## Testing Strategy

| Layer | What | Approach |
|-------|------|----------|
| Unit | `UpsertRespaldoConfigCommandHandler` | Mock `IRespaldoRepository`, verificar upsert + DTO |
| Unit | `UpsertRespaldoConfigCommandValidator` | Intervalo=0 → error; valores válidos → ok |
| Unit | `GetRespaldoConfigQueryHandler` | Mock repo, verificar DTO |
| Unit | `RespaldoSchedulerService` | Mock repo + ChannelWriter; verificar enqueue si habilitado+y debido; skip si no |
| Unit | `RespaldoSchedulerService` seed | Mock repo null → verificar upsert desde BackupSettings |
| Unit | `RetentionService` (modificado) | Mock repo devuelve RespaldoConfig; verificar que usa valores correctos |
| Integration | `GET /api/admin/respaldos/config` | WebApplicationFactory con admin auth → 200 + dto |
| Integration | `PUT /api/admin/respaldos/config` | WebApplicationFactory con body válido → 200; inválido → 400; sin auth → 401 |
| UI | `RespaldoConfigForm` | Vitest: renderizar con datos mock, verificar inputs, botón guardar deshabilitado en inválido |
| UI | `AdminRespaldosPage` tabs | Vitest: verificar que ambos tabs renderizan contenido |

## Migration / Rollout

- Migration EF crea tabla `respaldos_config` con seed desde `BackupSettings` en DataSeeder (desarrollo) y scheduler seed (producción).
- Rollback: revertir commits + migration down (`Remove-Migration`). Restaurar `RetentionService` a leer de `BackupSettings`. UI vuelve a estado Phase 1.

## Open Questions

- [ ] ¿Intervalo mínimo práctico para validación UI/API? Propongo 15 min como mínimo realista, 1 min como mínimo técnico.
- [ ] ¿OutputPath debe aplicarse ya en TriggerRespaldoCommandHandler y BackupEngine, o se deja para Phase 3? Se deja para más adelante — el seed mantiene el valor actual.

