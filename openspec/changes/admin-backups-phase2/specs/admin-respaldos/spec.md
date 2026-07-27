# Delta for admin-respaldos

## ADDED Requirements

### Requirement: RespaldoConfig Entity

The system MUST persist backup config in a `RespaldoConfig` entity (fields: IntervaloMinutos, Habilitado, MaxBackupCount, RetentionDays, OutputPath, TimeoutMinutos). EF migration MUST create the table. If no record exists at startup, the system MUST seed one from `appsettings.json` BackupSettings.

#### Scenario: Auto-seed on first startup
- GIVEN no RespaldoConfig record exists
- WHEN the application starts
- THEN a RespaldoConfig is seeded from appsettings BackupSettings

### Requirement: Config Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/respaldos/config` | Get current config |
| PUT | `/api/admin/respaldos/config` | Update config |

Both MUST require `[Authorize(Roles = "Administrador")]`.

#### Scenario: GET returns current config
- GIVEN RespaldoConfig exists
- WHEN `GET /api/admin/respaldos/config` with admin token
- THEN 200 + RespaldoConfigDto

#### Scenario: PUT updates and returns
- GIVEN RespaldoConfig exists
- WHEN `PUT /api/admin/respaldos/config` with valid body
- THEN 200 + updated RespaldoConfigDto
- AND scheduler picks new values on next cycle

#### Scenario: PUT with invalid values
- GIVEN existing config
- WHEN PUT with IntervaloMinutos <= 0 or negative retention
- THEN 400 + validation errors

#### Scenario: Unauthorized access
- GIVEN non-Administrador token
- WHEN `GET /api/admin/respaldos/config`
- THEN 403

### Requirement: RespaldoSchedulerService

The system MUST include a BackgroundService that reads RespaldoConfig periodically and enqueues backup jobs via Channel when enabled and the minimum interval has elapsed.

#### Scenario: Enqueues when enabled and due
- GIVEN Habilitado=true, IntervaloMinutos=60, last backup > 60 min ago
- WHEN scheduler cycle runs
- THEN a backup job is written to Channel

#### Scenario: Skips when disabled or within interval
- GIVEN Habilitado=false, OR last backup was 30 min ago with IntervaloMinutos=60
- WHEN scheduler cycle runs
- THEN no job enqueued

### Requirement: Retention Reads from RespaldoConfig

Retention cleanup MUST read MaxBackupCount and RetentionDays from RespaldoConfig.

#### Scenario: Cleanup applies both limits
- GIVEN RespaldoConfig MaxBackupCount=3 and 5 backups exist, some older than 7 days
- WHEN a new backup completes
- THEN backups exceeding either limit are deleted

### Requirement: Frontend Config Tab

AdminRespaldosPage MUST display tabs "Respaldos" and "Configuración". The Configuración tab shows a form for all RespaldoConfig fields with a save button.

#### Scenario: Form loads current config
- GIVEN RespaldoConfig exists
- WHEN user opens Configuración tab
- THEN all fields show current values

#### Scenario: Save calls PUT endpoint
- GIVEN form has modified values
- WHEN user clicks "Guardar"
- THEN PUT /api/admin/respaldos/config is called
- AND success message displayed

#### Scenario: Client-side validation on submit
- GIVEN Configuración tab is open
- WHEN user enters IntervaloMinutos=0 and clicks Guardar
- THEN validation error shown, no API call made

### Requirement: Config Handler Tests

Application layer MUST include xUnit tests for UpsertRespaldoConfigCommandHandler and GetRespaldoConfigQueryHandler.

#### Scenario: GetRespaldoConfig returns seeded config
- GIVEN mock repository returns config
- WHEN handler invokes
- THEN RespaldoConfigDto returned with all fields

#### Scenario: UpsertRespaldoConfig validates zero interval
- GIVEN command with IntervaloMinutos=0
- WHEN validator runs
- THEN validation error returned

### Requirement: Config Endpoint Integration Tests

API layer MUST include WebApplicationFactory tests for config endpoints.

#### Scenario: GET config returns 200
- GIVEN authenticated admin client
- WHEN GET /api/admin/respaldos/config
- THEN 200 + valid RespaldoConfigDto

#### Scenario: PUT config returns 200
- GIVEN authenticated admin client and valid body
- WHEN PUT /api/admin/respaldos/config
- THEN 200 + updated dto

#### Scenario: Unauthenticated config returns 401
- GIVEN no auth header
- WHEN GET /api/admin/respaldos/config
- THEN 401

### Requirement: UI Config Tab Tests

UI MUST include Vitest tests for the Configuración form component.

#### Scenario: Form renders all fields
- GIVEN mock config data
- WHEN ConfigForm renders
- THEN all field inputs are visible with correct values

#### Scenario: Save button disabled on invalid
- GIVEN form with IntervaloMinutos=0
- WHEN component mounts
- THEN Guardar button is disabled
