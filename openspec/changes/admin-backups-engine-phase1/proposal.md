# Propuesta: admin-backups-engine-phase1

## Intención

Módulo `admin-respaldos` es puro stub: `TriggerRespaldo` crea `Completado` instantáneo, `TamanioBytes=0`, `Ruta=/respaldos/stub`. Sin motor real, descarga ni retención — inutilizable en producción.

Fase 1 lo lleva a producción mínima: ejecución async real, archivos a disco, descarga, retención.

## Alcance

### In-Scope
- Lifecycle async: `Pendiente → EnProceso → Completado/Fallido`
- Motor real: shell-out a `pg_dump`/`sqlcmd` con timeout configurable
- Archivos `.sql.gz` en directorio configurable
- Endpoint `GET /api/admin/respaldos/{id}/download` (`PhysicalFileResult`)
- Retención: `MaxBackupCount` + `RetentionDays` al completar
- Frontend: badge "En Proceso", botón descarga en Completado
- Tests actualizados + test de descarga

### Out of Scope
- Scheduler automático | UI configuración | Cifrado | Cloud | Restauración | Backup multi-artefacto

## Capacidades

### Modificadas
- `admin-respaldos`: stub síncrono → motor async con lifecycle real, descarga física, retención

### Nuevas
- Ninguna (*el cambio modifica la capability existente*)

## Enfoque

`Channel<Guid>` + `BackgroundService` (mismo patrón que `DocDigitalPollingService`). Handler crea `Pendiente`, encola, retorna. Worker desencola, ejecuta dump, escribe `.sql.gz`, actualiza BD, aplica retención.

| Decisión | Elección | Razón |
|----------|----------|-------|
| Cola | `Channel<Guid>` | Simple, sin dependencias, patrón existente |
| Motor | Shell-out pg_dump/sqlcmd | Estándar, maduro, multi-esquema |
| Almacenamiento | Disco local configurable | Control directo |
| Descarga | `PhysicalFileResult` | Sin RAM + archivos grandes |

## Áreas Afectadas

| Área | Impacto |
|------|---------|
| `Domain/Entities/Respaldo.cs` | + estado `EnProceso` |
| `Application/Commands/TriggerRespaldo/` | Handler async que encola |
| `Infrastructure/BackgroundJobs/RespaldoBackgroundService.cs` | **Nuevo** — worker de cola |
| `Infrastructure/Services/RespaldoFileService.cs` | **Nuevo** — dump + disco |
| `Api/Controllers/AdminRespaldosController.cs` | + endpoint descarga |
| `ui/.../AdminRespaldosPage.tsx` | + badge + botón descargar |
| `openspec/specs/admin-respaldos/spec.md` | Escenarios async + descarga + retención |

## Riesgos

| Riesgo | Prob. | Mitigación |
|--------|-------|------------|
| pg_dump no instalado | Media | Validación startup |
| Backup grande bloquea cola | Baja | 1 respaldo a la vez |
| Path traversal | Baja | Validar ruta en OutputPath |
| Tests existentes fallan | Alta | Actualizar handler + controller |

## Plan de Rollback

Revertir commits. El cambio es aditivo — no rompe funcionalidad existente. Tests viejos quedan en git history.

## Dependencias

- `pg_dump` (dev) / `sqlcmd` (prod)
- Permisos escritura en `BackupSettings:OutputPath`

## Criterios de Éxito

- [ ] Trigger → `Pendiente` → worker → `Completado`/`Fallido`
- [ ] Archivo `.sql.gz` válido en disco
- [ ] Endpoint descarga retorna archivo físico con Content-Type correcto
- [ ] Retención elimina respaldos viejos post-backup
- [ ] Frontend: badge "En Proceso" + botón descargar solo en Completado
- [ ] Tests actualizados pasan | Sin regresiones admin
