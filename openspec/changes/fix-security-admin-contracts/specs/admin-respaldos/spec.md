# Delta for admin-respaldos

## ADDED Requirements

### Requirement: Trigger Alias Route

`POST /api/admin/respaldos` MUST be an alias for `POST /api/admin/respaldos/trigger`. Both routes MUST trigger a new backup with identical behavior. Requires `[Authorize(Roles = "Administrador")]`.

#### Scenario: New route triggers backup
- GIVEN authenticated Administrador
- WHEN `POST /api/admin/respaldos`
- THEN 201 + same response as `POST /api/admin/respaldos/trigger`

#### Scenario: Old route still works
- GIVEN authenticated Administrador
- WHEN `POST /api/admin/respaldos/trigger`
- THEN 201 + backup record created (unchanged)

## MODIFIED Requirements

### Requirement: Configuration Route Alignment

`PUT /api/admin/respaldos/configuracion` MUST replace `PUT /api/admin/respaldos/config` for setting backup schedule. The old route `/config` SHALL remain as an alias. Request/response schema is unchanged.
(Previously: route was `/config`.)

#### Scenario: New config route
- GIVEN authenticated Administrador
- WHEN `PUT /api/admin/respaldos/configuracion` with `{ intervalo, habilitado, maxBackupCount, retentionDays, outputPath, timeout }`
- THEN 200 + config updated

#### Scenario: Old config route alias
- GIVEN authenticated Administrador
- WHEN `PUT /api/admin/respaldos/config` with same payload
- THEN 200 + config updated (unchanged behavior)
