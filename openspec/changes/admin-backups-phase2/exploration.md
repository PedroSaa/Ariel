# Exploración: admin-backups-phase2 — Scheduler + Config + Retention Tuning

## Resumen Ejecutivo

Phase 1 entregó un motor de respaldos funcional pero configurado 100% vía `appsettings.json`
(hardcoded). No hay scheduler — solo trigger manual.

Phase 2 debe agregar:
1. **Scheduler automático** — ejecución programada de respaldos sin intervención manual
2. **Configuración persistente** — toda la configuración de respaldos migrada de `appsettings.json`
   a base de datos, editable en runtime
3. **Retención configurable desde UI** — `MaxBackupCount` y `RetentionDays` ajustables sin tocar
   archivos de configuración
4. **UI de configuración** — sección dedicada dentro de `AdminRespaldosPage`

Scheduler + config + retención **pertenecen a la misma fase** porque:
- El scheduler necesita leer su configuración desde algún lado
- La retención necesita ser configurable
- La UI de configuración es el lugar natural para exponer ambas
- Separarlas duplicaría el esfuerzo de integración (conectar UI ↔ API ↔ scheduler)

---

## Estado Actual (fin Phase 1)

### Backend

| Componente | Archivo | Estado |
|------------|---------|--------|
| Worker async | `RespaldoBackgroundService.cs` | ✅ Channel single-reader, consume uno a la vez |
| Motor dump | `BackupEngine.cs` | ✅ Shell-out pg_dump/sqlcmd con timeout |
| Retención | `RetentionService.cs` | ✅ Aplica MaxBackupCount + RetentionDays post-backup |
| Config source | `BackupSettings.cs` / `appsettings.json` | ⚠️ Hardcoded: `OutputPath`, `TimeoutSeconds`, `MaxBackupCount`, `RetentionDays`, `Provider` |
| Scheduler | — | ❌ No existe |
| Config endpoints respaldos | — | ❌ No existen |

### Frontend

| Componente | Archivo | Estado |
|------------|---------|--------|
| Página respaldos | `AdminRespaldosPage.tsx` | ✅ Tabla con estados, badges, descarga, trigger manual |
| API client respaldos | `adminRespaldosApi.ts` | ✅ `getRespaldos()`, `triggerRespaldo()`, `downloadRespaldo()` |
| UI configuración respaldos | — | ❌ No existe |

### Sistema de Configuración Existente

| Componente | Archivo | Propósito |
|------------|---------|-----------|
| Entidad | `ConfiguracionSistema.cs` | Key-value genérico (`Clave`, `Valor`, `Descripcion`) |
| Controller | `AdminConfiguracionController.cs` | CRUD: `GET /api/admin/configuracion`, `PUT` upsert |
| Repository | `ConfiguracionRepository.cs` | Persistencia en BD |
| UI | `AdminConfiguracionPage.tsx` | Tabla editable de claves/valores |

### Patrón de Background Services Existente

```csharp
DocDigitalPollingService  → PeriodicTimer (cada N minutos desde IConfiguration)
EmailPollingService       → PeriodicTimer
RespaldoBackgroundService → Channel consumer (reactivo, no proactivo)
```

---

## Áreas Afectadas

| Archivo | Acción | Por qué |
|---------|--------|---------|
| `Domain/Entities/Respaldo.cs` | Modificar (leve) | Podría necesitar indicar si fue trigger manual o scheduler |
| `Domain/Entities/RespaldoConfig.cs` | **Crear** | Nueva entidad con campos tipados para config de respaldos |
| `Domain/Interfaces/IRespaldoRepository.cs` | Modificar | + queries para scheduler: `GetLastCompletedAsync()`, `GetConfigAsync()` |
| `Infrastructure/Data/Configurations/RespaldoConfigConfiguration.cs` | **Crear** | EF Core config para nueva entidad |
| `Infrastructure/Migrations/` | **Crear** | Migration para tabla `RespaldoConfig` |
| `Infrastructure/Configuration/BackupSettings.cs` | Eliminar/Deprecar | Ya no necesario — migrar defaults a seed |
| `Infrastructure/BackgroundJobs/RespaldoSchedulerService.cs` | **Crear** | Nuevo BackgroundService con PeriodicTimer |
| `Infrastructure/BackgroundJobs/RespaldoBackgroundService.cs` | Sin cambios (ideal) | El scheduler escribe en el mismo `Channel<Guid>` |
| `Infrastructure/Repositories/RespaldoRepository.cs` | Modificar | + métodos para config y scheduler |
| `Infrastructure/DependencyInjection.cs` | Modificar | + HostedService scheduler, + repository methods |
| `Api/Controllers/AdminRespaldosController.cs` | Modificar | + `GET/PUT /api/admin/respaldos/config` |
| `Api/appsettings.json` | Modificar (leve) | `BackupSettings` queda como defaults de seed solamente |
| `Application/Admin/Respaldos/Commands/UpsertRespaldoConfig/` | **Crear** | Command + Handler + Validator |
| `Application/Admin/Respaldos/Queries/GetRespaldoConfig/` | **Crear** | Query + Handler |
| `Application/Admin/Respaldos/DTOs/RespaldoConfigDto.cs` | **Crear** | DTO tipado con validación |
| `ui/src/lib/api/admin/adminRespaldosApi.ts` | Modificar | + `getConfig()`, `updateConfig()` |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Modificar | + tabs Respaldos/Configuración, formulario de config |
| `ui/src/pages/admin/AdminRespaldosPage.test.tsx` | Modificar | + tests de UI de configuración |
| `openspec/specs/admin-respaldos/spec.md` | Modificar | + requisitos de scheduler + config |

---

## Enfoques

### Enfoque 1: Scheduler + Config genérica (ConfiguracionSistema)

Usar la tabla key-value existente `ConfiguracionSistema` para almacenar:
- `backup.intervalo_horas` = "6"
- `backup.habilitado` = "true"
- `backup.max_backup_count` = "10"
- `backup.retention_days` = "30"

El scheduler lee estas claves, las parsea, y decide si ejecutar.

| Aspecto | Detalle |
|---------|---------|
| Pros | Sin nueva entidad, sin migration, reusa CRUD existente |
| Cons | Sin validación de tipos (strings), UI poco amigable (tabla genérica), parsing disperso |
| Esfuerzo | Bajo-Medio |

### Enfoque 2: Scheduler + Entidad dedicada `RespaldoConfig` (RECOMENDADO)

Nueva entidad con campos tipados:

```csharp
public class RespaldoConfig
{
    public Guid Id { get; private set; }
    public int IntervaloHoras { get; private set; }   // cada N horas
    public TimeOnly? HoraProgramada { get; private set; } // hora exacta opcional
    public bool Habilitado { get; private set; }       // scheduler on/off
    public int MaxBackupCount { get; private set; }    // retención
    public int RetentionDays { get; private set; }     // retención
    public string OutputPath { get; private set; }     // directorio
    public int TimeoutSeconds { get; private set; }    // timeout dump
}
```

Endpoints dedicados: `GET/PUT /api/admin/respaldos/config`.

| Aspecto | Detalle |
|---------|---------|
| Pros | Tipado fuerte, validación en backend, UI dedicada en la página de respaldos, +mantenible |
| Cons | Nueva entidad + migration + CRUD completo (pero es CRUD mínimo) |
| Esfuerzo | Medio |

### Enfoque 3: Quartz.NET

Agregar Quartz.NET como dependencia para scheduler con expresiones cron completas.

| Aspecto | Detalle |
|---------|---------|
| Pros | Soporte nativo de cron, misfire handling, job persistence |
| Cons | Nueva dependencia externa, Quartz en maintenance mode, overkill para un scheduler simple |
| Esfuerzo | Alto |

---

## Recomendación

### **Enfoque 2** — entidad dedicada `RespaldoConfig` + `PeriodicTimer`

**Razones:**

1. **Tipado fuerte** evita bugs en runtime (ej. `Valor = "treinta"` en un campo int)
2. **UI dedicada** en la página de respaldos es más cohesiva que mezclar config de respaldos en la tabla genérica
3. **`PeriodicTimer`** cada 60s es suficiente granularidad para un scheduler de respaldos (cada N horas)
4. **Sin modificar el worker existente** — el scheduler solo escribe en el `Channel<Guid>`. El single-reader garantiza que nunca haya dos backups simultáneos
5. **`BackupSettings.cs`** se depreca — los valores en `appsettings.json` sirven como defaults de seed la primera vez

### Decisión: Scheduler con intervalo simple, no cron

Un scheduler de respaldos necesita típicamente "cada 6 horas" o "todos los días a las 2 AM".
Usar **intervalo en horas + hora programada opcional**. Diferir días de semana / cron completo a Phase 3.

---

## Decisiones Arquitectónicas Clave

| Decisión | Opciones | Elegido | Razón |
|----------|----------|---------|-------|
| Scheduler engine | Quartz vs PeriodicTimer | `PeriodicTimer` + Channel | Sin dependencias externas, worker ya serializa |
| Config persistence | Tabla genérica vs entidad dedicada | `RespaldoConfig` entity | Tipado fuerte, validación, UI dedicada |
| Overlap prevention | Lock DB vs Channel | Channel single-reader (existe) | Sin cambios — el worker ya procesa uno a la vez |
| Config API | Endpoint genérico vs dedicado | `GET/PUT /api/admin/respaldos/config` | Dedicado con DTOs propios |
| UI config | Página separada vs sección en Respaldos | Tabs en `AdminRespaldosPage` | Cohesión de funcionalidad |
| Scheduler interval | Cron expression vs horas | Intervalo simple + hora opcional | Suficiente para respaldos, menor complejidad |
| Seed de config | Manual vs automático | Seed desde appsettings al primer arranque | Evita setup manual |

---

## Riesgos

### 1. Overlapping runs (scheduler + manual)

El scheduler podría disparar mientras un backup manual está corriendo.
**Mitigación**: el `Channel<Guid>` es single-reader — el worker procesa uno a la vez.
**Adicional**: el scheduler debe verificar que el último backup completado sea anterior al
próximo intervalo antes de encolar. Si ya hay uno en curso, skip.

### 2. Config persistence vs appsettings

Hoy `BackupSettings` se carga desde `appsettings.json` y se inyecta como `IOptions<BackupSettings>`.
**Migración**: Al arrancar, si no hay `RespaldoConfig` en BD, sembrar desde `appsettings.json`.
En runtime, leer siempre de BD. El POCO `BackupSettings` se elimina o se reduce a defaults de seed.

### 3. Scheduler deshabilitado

El admin debe poder pausar el scheduler sin perder la configuración.
**Solución**: campo `Habilitado` bool. El scheduler salta el ciclo si `false`.

### 4. Precisión del scheduler

`PeriodicTimer` con 60s de chequeo significa que el respaldo puede dispararse hasta 59s después
de la hora programada. Para respaldos cada horas/días esto es irrelevante.
**Aceptado**: no es un sistema de tiempo real.

### 5. Admin UX: página crece

Si la tabla de respaldos + configuración saturan la página verticalmente.
**Solución**: Tabs (Respaldos | Configuración) o DrawerPanel para configuración.
Recomiendo tabs por simplicidad.

---

## In-Scope vs Out-of-Scope

| Funcionalidad | Phase 2 | Phase 3+ / B |
|---------------|---------|--------------|
| Scheduler automático (intervalo simple + hora opcional) | ✅ | |
| Entidad `RespaldoConfig` con campos tipados | ✅ | |
| `GET/PUT /api/admin/respaldos/config` | ✅ | |
| Retention (`MaxBackupCount` + `RetentionDays`) configurable desde UI | ✅ | |
| OutputPath y TimeoutSeconds configurables desde UI | ✅ | |
| Scheduler on/off toggle desde UI | ✅ | |
| UI de configuración en `AdminRespaldosPage` (tabs) | ✅ | |
| Seed de config desde `appsettings.json` al primer arranque | ✅ | |
| Tests de scheduler, config endpoints y UI | ✅ | |
| --- | --- | --- |
| Scheduler con expresión cron / días de semana | | ✅ |
| Restauración de respaldos (import) | | ✅ |
| Cifrado (encryption at rest) | | ✅ |
| Cloud storage (S3, Azure Blob, SFTP) | | ✅ |
| Backups multi-artefacto (DB + files + config) | | ✅ |
| Notificaciones (email, alertas in-app) | | ✅ |
| Monitoreo / health check de respaldos | | ✅ |

---

## Flujo de Datos Propuesto

```
                    ┌─────────────────────────────┐
                    │  RespaldoSchedulerService    │
                    │  (PeriodicTimer cada 60s)    │
                    │                              │
                    │  Lee RespaldoConfig desde BD  │
                    │  Si Habilitado && hora OK     │
                    │  → Write Channel<Guid>        │
                    └──────────┬──────────────────┘
                               │
         POST trigger manual ──┤
                               ▼
                    ┌─────────────────────────────┐
                    │  RespaldoBackgroundService   │
                    │  (Channel single-reader)     │
                    │  Pendiente→EnProceso→Done    │
                    └─────────────────────────────┘
```

El scheduler y el trigger manual **comparten el mismo Channel** — no hay cambio en el worker.

---

## Estimación de Esfuerzo

| Módulo | Archivos | Cambios | Esfuerzo |
|--------|----------|---------|----------|
| Domain | 2 nuevos + 1 mod | Entidad `RespaldoConfig`, interface | Bajo |
| Infrastructure | 4 nuevos + 2 mod | Config entity config, scheduler service, repo, migration | Medio |
| Application | 4 nuevos | Command, Query, DTO, Validator | Medio |
| Api | 1 mod | + endpoints config | Bajo |
| Frontend | 2 mod | + API functions + UI tabs + form | Medio |
| Tests | 5+ | Scheduler, config, endpoints, UI | Medio |
| Specs | 1 mod | + scenarios scheduler + config | Bajo |

**Total estimado**: ~400-550 líneas (dentro del budget de review con slicing).

---

## Nombre Sugerido

**`admin-backups-phase2`**

Consistente con el naming de phase 1 (`admin-backups-engine-phase1`).

Alternativa: `admin-backups-scheduler-config` (más descriptivo pero rompe convención).

---

## Próximos Pasos Recomendados

1. **`sdd-propose`** — Propuesta formal con intención, alcance y enfoque
2. **`sdd-spec`** — Delta specs: scheduler scenarios, config CRUD, retention tuning
3. **`sdd-design`** — Diseño técnico detallado: entidad, scheduler service, endpoints, UI
4. **`sdd-tasks`** — Desglose en tareas implementables (con slicing review-budget)
5. **`sdd-apply`** — Implementación

---

## Ready for Proposal

✅ **Sí**. Scope claro, decisiones arquitectónicas tomadas, riesgos identificados, esfuerzo estimado.
