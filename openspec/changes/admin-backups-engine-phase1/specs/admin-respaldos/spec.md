# Delta for admin-respaldos

## ADDED Requirements

### Requirement: Backup Engine

Backup MUST transition `Pendiente → EnProceso → Completado/Fallido` via a background worker (one at a time). Worker MUST shell-out to `pg_dump`/`sqlcmd`, write `.sql.gz` to configurable path, and enforce a configurable timeout.

- **GIVEN** admin triggers a backup
- **WHEN** the worker runs
- **THEN** backup transitions Pendiente→EnProceso→Completado with real file size and path
- **GIVEN** the shell command fails
- **WHEN** the worker runs
- **THEN** Estado=Fallido and no partial file remains
- **GIVEN** a dump exceeds the timeout
- **WHEN** the deadline passes
- **THEN** process is killed and Estado=Fallido

### Requirement: Download Endpoint

`GET /api/admin/respaldos/{id}/download` MUST return `PhysicalFileResult` with `Content-Type: application/gzip`, authorized to Administrador.

- **GIVEN** a completed backup
- **WHEN** downloading
- **THEN** 200 + `.sql.gz` with correct Content-Type
- **GIVEN** a non-existent id
- **WHEN** downloading
- **THEN** 404
- **GIVEN** backup in Pendiente or EnProceso
- **WHEN** downloading
- **THEN** 400

### Requirement: Retention Policy

After each completed backup, system MUST delete backups exceeding `MaxBackupCount` or older than `RetentionDays`.

- **GIVEN** 5 completed backups and MaxBackupCount=3
- **WHEN** a 6th backup completes
- **THEN** the 3 oldest are deleted from disk and DB
- **GIVEN** a backup older than RetentionDays
- **WHEN** a new backup completes
- **THEN** the expired backup is deleted

### Requirement: Frontend Real States

Admin-respaldos page MUST show `EnProceso` badge and display download button only for `Completado` backups.

- **GIVEN** Estado=EnProceso
- **WHEN** table renders
- **THEN** "En Proceso" badge is shown
- **GIVEN** Estado=Completado
- **WHEN** table renders
- **THEN** a download button is visible
- **GIVEN** Estado=Pendiente or Fallido
- **WHEN** table renders
- **THEN** no download button is shown

## MODIFIED Requirements

### Requirement: Respaldo Entity

Estado enum MUST include `EnProceso`: `Pendiente, EnProceso, Completado, Fallido`.
(Previously: Pendiente, Completado, Fallido)

### Requirement: Backup Endpoints

| Method | Path | Description |
|--------|------|-------------|
| POST | `/api/admin/respaldos/trigger` | Trigger async backup |
| GET | `/api/admin/respaldos` | List backups |
| GET | `/api/admin/respaldos/{id}/download` | Download completed backup |

All endpoints `[Authorize(Roles = "Administrador")]`.
(Previously: 2 rows, trigger returned 201+Completado)

- **GIVEN** admin calls trigger
- **WHEN** POST /api/admin/respaldos/trigger
- **THEN** 202 + Respaldo created with Estado=Pendiente
- **GIVEN** records exist
- **WHEN** GET /api/admin/respaldos
- **THEN** 200 + list of all fields
- **GIVEN** non-Administrador token
- **WHEN** POST trigger
- **THEN** 403

### Requirement: Test Coverage

Tests MUST reflect async lifecycle: handler creates Pendiente, controller returns 202, download returns 200+gzip.
(Previously: tests expected 201+Completado+stub)

- **GIVEN** mock repository and Channel writer
- **WHEN** Handler.Handle is called
- **THEN** returns RespaldoDto with Estado=Pendiente
- **GIVEN** auth client and completed backup
- **WHEN** GET download
- **THEN** 200 + Content-Type: application/gzip
