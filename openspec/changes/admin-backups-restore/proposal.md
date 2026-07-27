# Propuesta: admin-backups-restore

## Intención

El módulo `admin-respaldos` genera respaldos con motor async real, scheduler y retención (Phase 1 + 2). Pero **no existe flujo de restauración**: los respaldos no son recuperables. Además, el endpoint de descarga tiene una vulnerabilidad de path traversal. Sin restore, no hay plan de recuperación. Este cambio cierra esa brecha.

## Alcance

### In-Scope
- Endpoint `POST /api/admin/respaldos/{id}/restore` con confirmación destructiva
- `RestoreEngine`: shell-out a `pg_restore` / `sqlcmd -i` con timeout
- `RestoreBackgroundService`: Channel separado, no bloquea backups
- Entidad `RestoreLog` para tracking de operaciones
- UI: botón "Restaurar" + diálogo de confirmación (escribir nombre del respaldo)
- UI: historial de restauraciones con estado y resultado
- Notificación email en falla de backup programado + restore completado/fallido
- Fix de path traversal en `GET /api/admin/respaldos/{id}/download`

### Out of Scope
- Cifrado en reposo | Cloud storage | Health check | Restore dry-run | Restore automático

## Capacidades

### Modificadas
- `admin-respaldos`: + restore flow, tracking, notificaciones, fix path traversal

### Nuevas
- Ninguna

## Enfoque

`Channel<RestoreRequest>` separado + `RestoreBackgroundService` (mismo patrón que `RespaldoBackgroundService`). `RestoreEngine` ejecuta `pg_restore` / `sqlcmd -i`. `RestoreLog` persiste estados: `Pendiente → EnProceso → Completado/Fallido`. Confirmación obligatoria en UI mitiga riesgo destructivo.

| Decisión | Elección | Razón |
|----------|----------|-------|
| Cola | `Channel<RestoreRequest>` separado | No bloquea backups |
| Entidad | `RestoreLog` nueva | Lifecycle distinto a Respaldo |
| Motor | `RestoreEngine.cs` separado | Parámetros y timeout diferentes |
| Notificaciones | Email vía `EmailClientService` | Interfaz existente |
| Path traversal | Validar `Ruta` ⊆ `OutputPath` | Fix directo, bajo esfuerzo |

## Áreas Afectadas

| Área | Impacto |
|------|---------|
| `Domain/Entities/RestoreLog.cs` | **Nuevo** |
| `Domain/Interfaces/IRestoreEngine.cs` | **Nuevo** |
| `Infrastructure/Services/RestoreEngine.cs` | **Nuevo** — shell-out pg_restore |
| `Infrastructure/BackgroundJobs/RestoreBackgroundService.cs` | **Nuevo** |
| `Infrastructure/Services/BackupNotificationService.cs` | **Nuevo** — email en falla |
| `Application/Commands/RestoreRespaldo/` | **Nuevo** |
| `Application/Queries/GetRestoreLogs/` | **Nuevo** |
| `Api/Controllers/AdminRespaldosController.cs` | Modificar — + endpoints restore + fix path traversal |
| `ui/.../AdminRespaldosPage.tsx` | Modificar — + restore + historial |
| `openspec/specs/admin-respaldos/spec.md` | Modificar — + escenarios restore + notificaciones |

## Riesgos

| Riesgo | Prob. | Mitigación |
|--------|-------|------------|
| Sobrescritura accidental BD producción | Alta | Confirmación "escribir nombre" + validar sesiones activas |
| Versión incompatible pg_restore | Media | Validar versión antes de ejecutar |
| Timeout en BD grande | Media | Timeout configurable en settings |
| Restore durante backup activo | Media | Validar estado antes de encolar |

## Plan de Rollback

Revertir commits. Cambio aditivo sobre respaldos existentes. BD no se modifica hasta ejecutar restore. `RestoreLog` se limpia con rollback de migración.

## Dependencias

- `pg_restore` (dev) / `sqlcmd` (prod) instalados en el servidor
- `EmailClientService` debe estar funcional (hoy es stub — validar antes de aplicar)

## Criterios de Éxito

- [ ] Endpoint restore → `RestoreLog Pendiente` → worker ejecuta → `Completado`/`Fallido`
- [ ] Confirmación en UI bloquea restore hasta escribir nombre exacto del respaldo
- [ ] Historial de restores visible en UI con estado, fecha y resultado
- [ ] Notificación enviada en backup programado fallido y restore completado/fallido
- [ ] Path traversal validado: rutas fuera de `OutputPath` son rechazadas (400)
- [ ] Tests existentes de `admin-respaldos` pasan sin regresiones
