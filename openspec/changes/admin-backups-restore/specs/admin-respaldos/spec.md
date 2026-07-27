# Delta for admin-respaldos

## ADDED Requirements

### Requirement: RestoreLog Entity

System MUST have `RestoreLog` (Id, RespaldoId, FechaInicio, FechaFin, Estado: Pendiente/EnProceso/Completado/Fallido, MensajeError).

- GIVEN existing Respaldo WHEN restore accepted THEN RestoreLog created Estado=Pendiente
- GIVEN RestoreLog Pendiente WHEN engine succeeds THEN Estado=Completado, FechaFin set
- GIVEN RestoreLog Pendiente WHEN engine fails THEN Estado=Fallido, MensajeError populated

### Requirement: Notification on Backup/Restore Events

System MUST send email via `EmailClientService` on scheduled backup failure, restore completion, and restore failure.

- GIVEN scheduled backup fails WHEN detected THEN email "Respaldo Fallido" sent
- GIVEN RestoreLog reaches Completado THEN email "Restauración Completada" sent
- GIVEN RestoreLog reaches Fallido THEN email "Restauración Fallida" + error sent

## MODIFIED Requirements

### Requirement: Backup Endpoints

| Method | Path | Auth |
|--------|------|------|
| POST | `/api/admin/respaldos/trigger` | Admin |
| GET | `/api/admin/respaldos` | Admin |
| POST | `/api/admin/respaldos/{id}/restore` | Admin |
| GET | `/api/admin/respaldos/{id}/download` | Admin |

(Previously: trigger + list only)

- GIVEN admin WHEN POST trigger THEN 201 + Respaldo Completado (stub)
- GIVEN at least one Respaldo WHEN GET list THEN 200 + entries
- GIVEN non-Admin token WHEN POST trigger THEN 403
- GIVEN Respaldo Completado WHEN restore with `X-Confirm-Restore: {name}` THEN 202 + RestoreLog Pendiente
- GIVEN existing Respaldo WHEN restore without header/wrong name THEN 400
- GIVEN `../` in Ruta or resolves outside OutputPath WHEN download THEN 400
- GIVEN Ruta within OutputPath WHEN download THEN 200 + file stream

### Requirement: Frontend Restore UI

Page MUST show "Restaurar" button per completed backup, confirmation dialog requiring exact name, and history table.
(Previously: only tamanioBytes/ruta columns)

- GIVEN trigger returns RespaldoDto WHEN table renders THEN shows all columns
- GIVEN Estado=Completado WHEN row renders THEN "Restaurar" button visible
- GIVEN Restaurar clicked WHEN dialog appears THEN confirm disabled until exact name typed
- GIVEN RestoreLog exists WHEN page renders THEN "Historial de Restauraciones" section

### Requirement: Handler Unit Tests

xUnit tests for trigger, list, restore, and restore-logs handlers (Moq + FluentAssertions).
(Previously: trigger + list only)

- GIVEN mock IRespaldoRepository WHEN trigger handler invoked THEN returns RespaldoDto stub
- GIVEN mock repo with 2 records WHEN list handler invoked THEN returns 2 items
- GIVEN mock repos WHEN restore handler with wrong confirmation THEN validation error
- GIVEN mock IRestoreLogRepository with 2 records WHEN get-logs invoked THEN returns 2

### Requirement: Controller Integration Tests

WebApplicationFactory tests covering restore endpoint and path-traversal download.
(Previously: trigger + list only)

- GIVEN auth client WHEN POST trigger THEN 201 + RespaldoDto
- GIVEN auth client + seeded data WHEN GET list THEN 200 + items
- GIVEN no auth WHEN POST trigger THEN 401
- GIVEN auth client + backup WHEN restore with correct header THEN 202 + RestoreLogDto
- GIVEN auth client WHEN restore without header THEN 400
- GIVEN auth client WHEN download with `../` in Ruta THEN 400

### Requirement: UI Page Test

Vitest + Testing Library test for restore confirmation dialog.
(Previously: empty state + trigger only)

- GIVEN no backups WHEN page renders THEN "No hay respaldos registrados." visible
- GIVEN page rendered WHEN "Generar Respaldo" clicked THEN API called once
- GIVEN page with completed backup WHEN "Restaurar" clicked THEN confirm button disabled
- GIVEN dialog open WHEN user types exact name THEN confirm button enabled
