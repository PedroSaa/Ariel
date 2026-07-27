# Delta Specs: fase16-admin-sistema

---

## 1. Delta for admin-usuarios (Modified Capability)

### MODIFIED Requirements

#### Requirement: Admin Endpoints (REQ-13)

The system MUST provide the following admin endpoints under `/api/admin/usuarios`:
(Previously: restricted to Administrador AND Operador; now Administrador-only; added filter params)

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/usuarios` | List users (paginated, filterable by rol/departamento/activo) |
| GET | `/api/admin/usuarios/{id}` | Get user by ID |
| POST | `/api/admin/usuarios` | Create new user |
| PUT | `/api/admin/usuarios/{id}` | Update user (nombre, rol, departamentoId) |
| PUT | `/api/admin/usuarios/{id}/activar` | Activate user |
| PUT | `/api/admin/usuarios/{id}/desactivar` | Deactivate user |
| POST | `/api/admin/usuarios/{id}/reset-password` | Admin sets new password |

##### Scenario: List with filters
- GIVEN an Administrador with a valid token
- WHEN `GET /api/admin/usuarios?pagina=1&limite=20&rol=Operador&activo=true`
- THEN 200 + paginated results filtered by rol and activo

##### Scenario: Create user
- GIVEN admin sends `{ nombre, email, rol, departamentoId, password }`
- WHEN `POST /api/admin/usuarios`
- THEN 201 + created user; password stored hashed

##### Scenario: Create duplicate email
- GIVEN an existing user with same email
- WHEN `POST /api/admin/usuarios`
- THEN 409 Conflict

##### Scenario: Update user
- GIVEN admin sends `{ nombre, rol, departamentoId }`
- WHEN `PUT /api/admin/usuarios/{id}`
- THEN 200 + updated user; email is NOT updatable via this endpoint

##### Scenario: Toggle active
- GIVEN an existing user
- WHEN `PUT /api/admin/usuarios/{id}/desactivar`
- THEN 200, user.Activo=false, user cannot authenticate

##### Scenario: Reset password
- GIVEN admin sends `{ nuevaPassword }`
- WHEN `POST /api/admin/usuarios/{id}/reset-password`
- THEN 200, password hash updated, all refresh tokens invalidated

#### Requirement: UsuariosPage UI (REQ-14)

The system MUST provide a `/admin/usuarios` page with DataGrid, search, filter controls (rol, departamento, activo), pagination, and ModalDialog for create/edit.

##### Scenario: List with filters
- GIVEN an admin on `/admin/usuarios`
- WHEN page loads
- THEN DataGrid shows columns: Nombre, Email, Rol, Departamento, Activo, Acciones
- WHEN admin selects a rol filter
- THEN list updates to show only users of that rol

##### Scenario: Create user modal
- GIVEN admin clicks "Nuevo Usuario"
- WHEN ModalDialog opens with fields: nombre, email, rol (Select), departamento (Select), password
- THEN on submit, `POST /api/admin/usuarios` is called; DataGrid refreshes

##### Scenario: Edit user modal
- GIVEN admin clicks edit icon on a row
- WHEN ModalDialog opens pre-filled (no email field, no password field)
- THEN on submit, `PUT /api/admin/usuarios/{id}` is called; DataGrid refreshes

##### Scenario: Toggle active
- GIVEN a row with Toggle switch
- WHEN admin toggles it off and confirms dialog
- THEN `PUT /api/admin/usuarios/{id}/desactivar` is called; toggle updates

#### Requirement: Authorization (REQ-15)

Admin endpoints MUST be restricted to `Administrador` role only using `[Authorize(Roles = "Administrador")]`.
(Previously: allowed Administrador AND Operador)

##### Scenario: Administrador access
- GIVEN user with rol=Administrador
- WHEN accesses any `/api/admin/*` endpoint
- THEN 200 OK

##### Scenario: Operador blocked
- GIVEN user with rol=Operador
- WHEN accesses `/api/admin/usuarios`
- THEN 403 Forbidden

##### Scenario: Unauthenticated blocked
- GIVEN no token
- WHEN accesses `/api/admin/usuarios`
- THEN 401 Unauthorized

---

## 2. New Spec: admin-departamentos

### Purpose

Administrative CRUD for departments. Restricted to Administrador role only.

### Requirements

#### Requirement: Department Endpoints

The system MUST provide admin department endpoints under `/api/admin/departamentos`:

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/departamentos` | List departments (filterable by activo) |
| POST | `/api/admin/departamentos` | Create department |
| PUT | `/api/admin/departamentos/{id}` | Update department |
| PUT | `/api/admin/departamentos/{id}/activar` | Activate department |
| PUT | `/api/admin/departamentos/{id}/desactivar` | Deactivate department |

All endpoints MUST use `[Authorize(Roles = "Administrador")]`.

##### Scenario: List departments filtered
- GIVEN an Administrador with valid token
- WHEN `GET /api/admin/departamentos?activo=true`
- THEN 200 + list of active departments with Id, Nombre, Codigo, Activo

##### Scenario: Create department
- GIVEN admin sends `{ nombre, codigo }`
- WHEN `POST /api/admin/departamentos`
- THEN 201 + created department

##### Scenario: Create duplicate codigo
- GIVEN a department with same codigo already exists
- WHEN `POST /api/admin/departamentos`
- THEN 409 Conflict

##### Scenario: Update department
- GIVEN admin sends `{ nombre, codigo }`
- WHEN `PUT /api/admin/departamentos/{id}`
- THEN 200 + updated department

##### Scenario: Deactivate department
- GIVEN an active department
- WHEN `PUT /api/admin/departamentos/{id}/desactivar`
- THEN 200, departamento.Activo=false

##### Scenario: Unauthorized access
- GIVEN user with rol=Operador
- WHEN accesses any `/api/admin/departamentos` endpoint
- THEN 403 Forbidden

---

## 3. New Spec: admin-configuracion

### Purpose

System-wide key-value configuration management. Restricted to Administrador role only.

### Requirements

#### Requirement: ConfiguracionSistema Entity

The system MUST have a `ConfiguracionSistema` entity with fields: Id, Clave (unique), Valor, Descripcion, CreadoEn, ActualizadoEn. EF migration is deferred.

#### Requirement: Configuration Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/configuracion` | List all config entries |
| GET | `/api/admin/configuracion/{clave}` | Get config by clave |
| PUT | `/api/admin/configuracion/{clave}` | Upsert config entry |

All endpoints MUST use `[Authorize(Roles = "Administrador")]`.

##### Scenario: List all config
- GIVEN valid Administrador token
- WHEN `GET /api/admin/configuracion`
- THEN 200 + list of all entries with Clave, Valor, Descripcion

##### Scenario: Get config by clave
- GIVEN clave "NombreInstitucion" exists
- WHEN `GET /api/admin/configuracion/NombreInstitucion`
- THEN 200 + `{ clave, valor, descripcion }`

##### Scenario: Get non-existent clave
- GIVEN clave "XYZ" does not exist
- WHEN `GET /api/admin/configuracion/XYZ`
- THEN 404 Not Found

##### Scenario: Upsert creates new
- GIVEN clave "MaxAdjuntosMB" does not exist
- WHEN `PUT /api/admin/configuracion/MaxAdjuntosMB { valor: "10" }`
- THEN 200 + entry created with CreadoEn set

##### Scenario: Upsert updates existing
- GIVEN clave "NombreInstitucion" already exists
- WHEN `PUT /api/admin/configuracion/NombreInstitucion { valor: "DocFlow Corp" }`
- THEN 200 + entry updated with ActualizadoEn refreshed

#### Requirement: Seed Data

The system MUST seed these default config entries on startup: `NombreInstitucion`, `LogoUrl`, `MaxAdjuntosMB`, `EmailSoporte`.

##### Scenario: Seed on fresh database
- GIVEN an empty ConfiguracionSistema table
- WHEN application starts
- THEN 4 default entries exist with empty or placeholder values

---

## 4. New Spec: admin-integraciones

### Purpose

Viewer/editor for external integration configurations (stubs only — no real HTTP calls).

### Requirements

#### Requirement: ConfiguracionIntegracion Entity

The system MUST have a `ConfiguracionIntegracion` entity with fields: Id, Nombre, Tipo (enum: DocDigital, FirmaGob, SII), BaseUrl, ApiKey, Activo, CreadoEn, ActualizadoEn. EF migration is deferred.

#### Requirement: Integration Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/integraciones` | List all integrations |
| GET | `/api/admin/integraciones/{id}` | Get integration by id |
| PUT | `/api/admin/integraciones/{id}` | Update integration config |

All endpoints MUST use `[Authorize(Roles = "Administrador")]`.

##### Scenario: List integrations
- GIVEN stub data seeded for DocDigital, FirmaGob, SII
- WHEN `GET /api/admin/integraciones`
- THEN 200 + list with Id, Nombre, Tipo, Activo

##### Scenario: Get integration detail
- GIVEN integration with id=1 exists
- WHEN `GET /api/admin/integraciones/1`
- THEN 200 + full config including BaseUrl (ApiKey MUST be masked: `****`)

##### Scenario: Update integration
- GIVEN admin sends `{ baseUrl, apiKey, activo }`
- WHEN `PUT /api/admin/integraciones/{id}`
- THEN 200 + integration updated; real HTTP call is NOT made

##### Scenario: Unauthorized access
- GIVEN non-Administrador token
- WHEN `GET /api/admin/integraciones`
- THEN 403 Forbidden

---

## 5. New Spec: admin-auditoria

### Purpose

Immutable audit log of admin actions. Restricted to Administrador role only.

### Requirements

#### Requirement: RegistroAuditoria Entity

The system MUST have a `RegistroAuditoria` entity with fields: Id, UsuarioId, Accion, Entidad, EntidadId, Detalle, CreadoEn. Records MUST be write-only (no update, no delete). EF migration is deferred.

#### Requirement: Audit Write via IAuditoriaRepository

Application handlers for write operations (users, departments, config) MUST inject `IAuditoriaRepository` and call it to record the action after successful persistence.

##### Scenario: Audit on user create
- GIVEN admin creates a user successfully
- WHEN the Application handler completes
- THEN a `RegistroAuditoria` entry is written with Accion="CrearUsuario", Entidad="Usuario", EntidadId={new id}

##### Scenario: Audit on department deactivate
- GIVEN admin deactivates a department
- WHEN the Application handler completes
- THEN a `RegistroAuditoria` entry is written with Accion="DesactivarDepartamento"

#### Requirement: Audit Log Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/auditoria` | List audit logs (paginated, filterable) |
| GET | `/api/admin/auditoria/{id}` | Get audit log detail |

All endpoints MUST use `[Authorize(Roles = "Administrador")]`.

##### Scenario: List paginated
- GIVEN audit entries exist
- WHEN `GET /api/admin/auditoria?pagina=1&limite=20&usuarioId=5&entidad=Usuario`
- THEN 200 + paginated list filtered by usuarioId and entidad

##### Scenario: Filter by date range
- GIVEN audit entries across multiple dates
- WHEN `GET /api/admin/auditoria?desde=2026-01-01&hasta=2026-01-31`
- THEN 200 + only entries within the date range

##### Scenario: Get detail
- GIVEN audit entry with id=10 exists
- WHEN `GET /api/admin/auditoria/10`
- THEN 200 + full entry including Detalle JSON

---

## 6. New Spec: admin-respaldos

### Purpose

Manual backup trigger and list. Stub implementation — no real backup engine.

### Requirements

#### Requirement: Respaldo Entity

The system MUST have a `Respaldo` entity with fields: Id, Nombre, FechaCreacion, TamanioBytes, Estado (enum: Pendiente, Completado, Fallido), Ruta. EF migration is deferred.

#### Requirement: Backup Endpoints

| Method | Path | Description |
|--------|------|-------------|
| POST | `/api/admin/respaldos` | Trigger a new backup |
| GET | `/api/admin/respaldos` | List available backups |

All endpoints MUST use `[Authorize(Roles = "Administrador")]`.

##### Scenario: Trigger backup (stub)
- GIVEN admin calls trigger endpoint
- WHEN `POST /api/admin/respaldos`
- THEN 201 + a new `Respaldo` record is created with Estado=Completado immediately (stub behavior)
- AND Nombre is auto-generated (e.g. `backup-{timestamp}`)

##### Scenario: List backups
- GIVEN at least one Respaldo record exists
- WHEN `GET /api/admin/respaldos`
- THEN 200 + list with Id, Nombre, FechaCreacion, TamanioBytes, Estado

##### Scenario: Unauthorized access
- GIVEN non-Administrador token
- WHEN `POST /api/admin/respaldos`
- THEN 403 Forbidden
