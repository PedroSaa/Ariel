# Exploración: admin-backups-completion

## Resumen Ejecutivo

El módulo `admin-respaldos` tiene el esqueleto completo (entidad, repositorio, controlador, DTO, UI, tests) pero su implementación es un stub: el comando `TriggerRespaldo` crea un registro con `Estado=Completado` inmediato, `TamanioBytes=0`, `Ruta=/respaldos/stub`. No hay motor de respaldo real, no hay endpoint de descarga, no hay programación automática ni política de retención.

Se recomienda una estrategia en **2 fases**. La **Fase 1** lleva el módulo a **producción mínima viable**: ejecución asíncrona real del respaldo (pg_dump/sqlcmd), lifecycle real (Pendiente → EnProceso → Completado/Fallido), endpoint de descarga y retención básica. La **Fase 2** agrega scheduler automático y UI de configuración.

## Estado Actual

- **Backend**: `TriggerRespaldoCommandHandler` crea `Respaldo.Crear(...)` y llama `respaldo.Completar(0)` en la misma línea — stub puro
- **Estados**: `Pendiente`, `Completado`, `Fallido` definidos en enum pero solo se usa Completado instantáneo
- **Persistencia**: EF Core + PostgreSQL, tabla `respaldos` con campos completos
- **Ruta**: siempre `"/respaldos/stub"` — no hay escritura real a disco
- **Tamaño**: siempre `0`
- **Descarga**: no existe endpoint de descarga
- **Programación**: no existe scheduler
- **Retención**: no existe
- **Frontend**: tabla con columnas (Nombre, Fecha, Tamaño, Estado, Ruta), botón "Generar Respaldo", estados visuales (verde/rojo/amarillo)
- **Tests**: handler tests, controller tests, UI page tests — todos verifican comportamiento stub (`TamanioBytes=0`, `Ruta=/respaldos/stub`)

## Archivos Afectados

| Archivo | Rol | Impacto |
|---------|-----|---------|
| `api/DocFlow.Domain/Entities/Respaldo.cs` | Entidad | Agregar estado `EnProceso` al lifecycle |
| `api/DocFlow.Domain/Enums/EstadoRespaldo.cs` | Enum | Agregar `EnProceso` |
| `api/DocFlow.Application/Admin/Respaldos/Commands/TriggerRespaldo/TriggerRespaldoCommand.cs` | Handler | Reemplazar stub por lógica que encola tarea y retorna Pendiente |
| `api/DocFlow.Infrastructure/BackgroundJobs/RespaldoBackgroundService.cs` (NUEVO) | Background job | Worker que ejecuta respaldos reales desde la cola |
| `api/DocFlow.Infrastructure/Services/RespaldoFileService.cs` (NUEVO) | Servicio | Lógica de shell-out a pg_dump/sqlcmd + escritura a disco |
| `api/DocFlow.Api/Controllers/AdminRespaldosController.cs` | Controller | Agregar endpoint `GET /{id}/download` |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | DI | Registrar nuevo background job + servicio + settings |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | UI | Agregar columna de acciones (descargar), mejorar feedback de progreso |
| `ui/src/lib/api/admin/adminRespaldosApi.ts` | API client | Agregar función `downloadRespaldo(id)` |
| `ui/src/pages/admin/AdminRespaldosPage.test.tsx` | UI test | Actualizar para nuevo comportamiento async |
| `api/DocFlow.Application.Tests/Admin/Respaldos/Commands/TriggerRespaldo/TriggerRespaldoCommandHandlerTests.cs` | Tests | Reflejar nuevo lifecycle (Pendiente → EnProceso → Completado) |
| `api/DocFlow.Application.Tests/Admin/Respaldos/Queries/ListRespaldos/ListRespaldosQueryHandlerTests.cs` | Tests | Actualizar datos de prueba |
| `api/DocFlow.Api.Tests/Controllers/AdminRespaldosControllerTests.cs` | Tests | Agregar test para endpoint de descarga |
| `openspec/specs/admin-respaldos/spec.md` | Spec | Actualizar requerimientos y escenarios |

## Enfoques

### Enfoque 1: BackgroundService con Channel simple (RECOMENDADO)

Usar `System.Threading.Channels.Channel<Guid>` como cola en memoria y un `BackgroundService` que procesa los respaldos uno a uno.

| Aspecto | Detalle |
|---------|---------|
| **Pros** | Simple, sin dependencias externas, patrón ya usado en `DocDigitalPollingService`, bajo overhead operacional |
| **Contras** | Cola no persistente (si el servicio se cae, se pierde el trabajo encolado; el respaldo queda como Pendiente en BD) |
| **Esfuerzo** | Medio (~200 líneas backend + 30 frontend + 100 tests) |
| **Lifecycle** | Pendiente → EnProceso (worker lo toma) → Completado/Fallido |

### Enfoque 2: Base de datos como cola (Polling)

El handler crea el respaldo como `Pendiente`. Un `BackgroundService` hace polling a la BD cada N segundos, toma respaldos Pendientes, los ejecuta y actualiza.

| Aspecto | Detalle |
|---------|---------|
| **Pros** | Persistente (si el servicio se cae, al reiniciar retoma los Pendientes), testeable |
| **Contras** | Polling = latencia, más queries a la BD, más complejo |
| **Esfuerzo** | Medio-Alto |

### Enfoque 3: HangFire / Quartz.NET

Librería de job scheduling con persistencia en BD.

| Aspecto | Detalle |
|---------|---------|
| **Pros** | Scheduling nativo (cron), dashboard, reintentos automáticos, persistencia |
| **Contras** | Dependencia externa pesada, curva de aprendizaje, sobreingeniería para Fase 1 |
| **Esfuerzo** | Medio (setup de librería + jobs) |

## Recomendación

**Usar Enfoque 1 (Channel + BackgroundService) para Fase 1.**

Razones:
1. No necesitamos persistencia de cola en fase 1 — el respaldo se crea como `Pendiente` en BD, si el servicio falla el usuario ve "Pendiente" y puede reintentar manualmente
2. El patrón ya existe en el proyecto (`DocDigitalPollingService`, `EmailPollingService`)
3. Sin dependencias nuevas
4. Para scheduler automático (Fase 2) podemos migrar a polling BD o HangFire

## Scope Recomendado

### Fase 1 — Respaldo Real + Descarga + Retención (HACER AHORA)

#### In-Scope

- **Nuevo estado**: Agregar `EnProceso` al enum `EstadoRespaldo` y a la entidad `Respaldo`
- **Trigger modificado**: `TriggerRespaldoCommandHandler` crea respaldo como `Pendiente`, lo persiste, lo encola en Channel, retorna inmediatamente con estado Pendiente y el ID creado
- **Nuevo `RespaldoBackgroundService`**: BackgroundService que lee del Channel, ejecuta backup real, actualiza estado a Completado/Fallido con TamanioBytes real y Ruta real
- **Ejecución de backup**: Shell-out a `pg_dump` (PostgreSQL dev) / `sqlcmd` (SQL Server prod) — configurable por settings, con timeout
- **Almacenamiento**: Directorio configurable en `appsettings.json` (`BackupSettings:OutputPath`)
- **Formato de archivo**: `{Nombre}_{yyyyMMdd_HHmmss}.sql.gz`
- **Endpoint de descarga**: `GET /api/admin/respaldos/{id}/download` → sirve archivo físico como `PhysicalFileResult` con soporte de range headers
- **Retención automática**: Al completar un respaldo, el BackgroundService elimina respaldos anteriores que excedan `BackupSettings:MaxBackupCount` o `BackupSettings:RetentionDays`
- **Frontend**: Columna "Acciones" con botón de descarga cuando estado = Completado
- **Frontend**: Badge de estado "En Proceso" (azul/amarillo) además de Completado (verde) y Fallido (rojo)
- **Tests**: Actualizar handler tests, controller tests (agregar test de download), UI page tests
- **Spec**: Actualizar `admin-respaldos/spec.md` con nuevos requerimientos y escenarios

#### Out-of-Scope

- Programación automática (scheduler) → va en Fase 2
- UI de configuración de respaldos (ruta, retención, intervalo) → va en Fase 2
- Cifrado de respaldos
- Subida a cloud (S3, Azure Blob)
- Notificaciones de estado (email/slack)
- Backup de archivos (solo backup de BD en Fase 1)
- Restauración de respaldos
- Dashboard de estado de respaldos

### Fase 2 — Programación + Configuración (DESPUÉS)

#### In-Scope

- Scheduler automático: `BackgroundService` con timer configurable que ejecuta respaldos en intervalo
- Endpoints CRUD para configuración de respaldos: `GET|PUT /api/admin/respaldos/config`
- UI de configuración (ruta de salida, retención, intervalo, hora programada)
- Opcional: notificación al admin ante falla

## Decisiones Arquitectónicas Clave

| Decisión | Opción Elegida | Alternativa | Justificación |
|----------|---------------|-------------|---------------|
| Motor de backup | Shell-out a pg_dump/sqlcmd | SDK nativo (Npgsql backup) | pg_dump es la herramienta madura, soporta multi-esquema, compresión, y es el estándar PostgreSQL |
| Cola de trabajos | Channel\<Guid\> en memoria | BD polling, HangFire | Simplicidad para Fase 1; la BD es el source of truth del estado |
| Path de almacenamiento | Configurable en `appsettings.json` | Fijo en código | Necesario para producción (diferente ruta en dev vs prod) |
| Formato de backup | `{Nombre}_{yyyyMMdd_HHmmss}.sql.gz` | .bak (SQL Server), .sql plano | Compresión nativa, portátil |
| Descarga | `PhysicalFileResult` con range support | `FileContentResult` (carga en memoria) | Files grandes no deben cargarse en RAM |
| Retención | MaxBackupCount + RetentionDays | Solo por fecha | Ambos parámetros dan control flexible |
| Timeout de dump | Configurable (`BackupSettings:CommandTimeoutSeconds`) | Fijo (5 min) | BD grandes pueden necesitar más tiempo |

## Riesgos

| Riesgo | Probabilidad | Mitigación |
|--------|-------------|------------|
| `pg_dump` no instalado en servidor | Media | Validación en startup, error claro en log, feature flag para deshabilitar |
| Backup de BD grande (>1GB) bloquea Channel | Baja | Procesar un respaldo a la vez es aceptable para admin; si se necesita concurrencia, se escala después |
| Ruta de salida sin permisos de escritura | Baja | Validar al iniciar el BackgroundService, log claro |
| Channel perdido al reiniciar el servicio | Baja | El respaldo queda como Pendiente en BD; el usuario ve el estado y puede reintentar |
| Timeout en dump para BD muy grandes | Media | Timeout configurable + kill del proceso si excede |
| Ruptura de tests existentes que esperan stub | Alta (esperada) | Actualizar tests de handler y controller para nuevo lifecycle |
| Path traversal en endpoint de descarga | Baja | Validar que el `respaldo.Ruta` esté dentro de `BackupSettings:OutputPath` |

## Nombre del Cambio Sugerido

`admin-backups-engine-phase1`

## Siguiente Fase Recomendada

**sdd-propose** con el nombre `admin-backups-engine-phase1`

El change proposal debe enfocarse en el scope de Fase 1 descrito arriba. El cambio cabe en un solo PR (~300-400 líneas backend + ~50 frontend + ~200 tests). Se recomienda mantener el scope acotado a: (1) motor real + lifecycle asíncrono, (2) descarga, (3) retención — sin scheduler, sin UI de configuración.
