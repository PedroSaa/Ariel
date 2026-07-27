# Domain Entities Phase 0 Specification

## Purpose

Core domain entities for Expedientes, Archivadores, Proveedores, Facturas DTE, and OIRS modules, including enums, entity classes with factory methods, EF Core configurations, and database migration.

## Requirements

### Requirement: Domain Enums (REQ-01-01)

The system MUST define 5 new enums in DocFlow.Domain/Enums/: EstadoExpediente, EstadoFactura, EstadoOIRS, TipoDTE, EstadoArchivador.

#### Scenario: EstadoExpediente values

- GIVEN EstadoExpediente enum is defined
- WHEN inspecting its values
- THEN it contains: Pendiente, EnProceso, Cerrado

#### Scenario: EstadoFactura values

- GIVEN EstadoFactura enum is defined
- WHEN inspecting its values
- THEN it contains: PendienteRevision, Aprobada, Pagada, Rechazada

#### Scenario: EstadoOIRS values

- GIVEN EstadoOIRS enum is defined
- WHEN inspecting its values
- THEN it contains: Recibido, EnProceso, Respondido, Cerrado

#### Scenario: TipoDTE values

- GIVEN TipoDTE enum is defined
- WHEN inspecting its values
- THEN it contains: FacturaElectronica(33), FacturaExenta(34), NotaCredito(56), NotaDebito(61), GuiaDespacho(52)

#### Scenario: EstadoArchivador values

- GIVEN EstadoArchivador enum is defined
- WHEN inspecting its values
- THEN it contains: Archivado, Activo, EnPrestamo

### Requirement: Expediente Entity (REQ-02-01)

The system MUST provide an Expediente entity with private setters, static Crear() factory, audit fields, and FK to Usuario (creador). State transitions SHALL enforce business rules.

#### Scenario: Create expediente via factory

- GIVEN valid nombre, descripcion, and creadoPor
- WHEN Expediente.Crear(nombre, descripcion, creadoPor) is called
- THEN a new Expediente is created with Id=Guid, Estado=EstadoExpediente.Pendiente, CreadoEn=UTC now
- AND Nombre, Descripcion, CreadoPor are set

#### Scenario: Expediente state transitions

- GIVEN an Expediente in Pendiente state
- WHEN IniciarProceso() is called
- THEN Estado changes to EnProceso
- WHEN Cerrar() is called
- THEN Estado changes to Cerrado

#### Scenario: Invalid state transition rejected

- GIVEN an Expediente in Pendiente state
- WHEN Cerrar() is called directly
- THEN an InvalidOperationException is thrown

### Requirement: Hito Entity (REQ-02-02)

The system MUST provide a Hito entity representing milestones within an Expediente, with FK to Expediente, optional collection of Documento IDs, and completado flag.

#### Scenario: Create hito via factory

- GIVEN valid expedienteId, nombre, and descripcion
- WHEN Hito.Crear(expedienteId, nombre, descripcion) is called
- THEN a new Hito is created with Completado=false, CreadoEn=UTC now

#### Scenario: Mark hito as completed

- GIVEN a Hito with Completado=false
- WHEN MarcarCompletado() is called
- THEN Completado=true and FechaCompletado is set

### Requirement: Proveedor Entity (REQ-02-03)

The system MUST provide a Proveedor entity using a Rut value object (modulo-11 validated) instead of a raw string. Entity SHALL expose: Rut (Rut VO), RazónSocial, Giro, Dirección, Teléfono, Email, Contacto, Estado (Activo/Inactivo). Static `Crear()` factory SHALL set Estado=Activo. RUT MUST be unique at database level via unique constraint.
(Previously: Proveedor entity stored RUT as raw string without domain-level modulo-11 validation. Rut value object was not part of the domain model.)

#### Scenario: Create via factory with Rut VO

- GIVEN a valid Rut value object "12345678-5", razónSocial "Acme SA", and giro "Construcción"
- WHEN `Proveedor.Crear(rut, "Acme SA", "Construcción")` is called
- THEN a new Proveedor is created with Estado=Activo, CreadoEn=UTC now

#### Scenario: Activate proveedor

- GIVEN an inactive Proveedor
- WHEN `Activar()` is called
- THEN Estado changes to Activo

#### Scenario: Deactivate proveedor

- GIVEN an active Proveedor
- WHEN `Desactivar()` is called
- THEN Estado changes to Inactivo

#### Scenario: Duplicate RUT rejected

- GIVEN a Proveedor with RUT "11111111-1" already persisted
- WHEN another Proveedor with the same RUT is saved
- THEN the database unique constraint prevents creation

#### Scenario: Invalid RUT rejected at domain level

- GIVEN a RUT with incorrect modulo-11 checksum
- WHEN `Rut.Create("12345678-9")` is called
- THEN a domain validation error is raised before persistence

### Requirement: Factura Entity (REQ-02-04)

The system MUST provide a Factura entity for DTE management with tipo (TipoDTE), folio, proveedorId FK, monto, estado (EstadoFactura), fechaEmision, fechaRecepcion, and optional expedienteId. Crear() factory SHALL set Estado=PendienteRevision.

#### Scenario: Create factura via factory

- GIVEN valid tipo, folio, proveedorId, and monto
- WHEN Factura.Crear(tipo, folio, proveedorId, monto, fechaEmision) is called
- THEN a new Factura is created with Estado=EstadoFactura.PendienteRevision

#### Scenario: Factura state transitions

- GIVEN a Factura in PendienteRevision state
- WHEN Aprobar() is called
- THEN Estado changes to Aprobada
- WHEN Rechazar(motivo) is called on a PendienteRevision factura
- THEN Estado changes to Rechazada and MotivoRechazo is set
- WHEN Pagar(fechaPago) is called on an Aprobada factura
- THEN Estado changes to Pagada and FechaPago is set

#### Scenario: Invalid state transition rejected

- GIVEN a Factura in Rechazada state
- WHEN Aprobar() is called
- THEN an InvalidOperationException is thrown

### Requirement: Archivador Entity (REQ-02-05)

The system MUST provide an Archivador entity with anio, mes, caja (number), descripcion, estado (EstadoArchivador). Crear() SHALL set Estado=Activo. FK relationships to Documento (collection) SHALL be supported.

#### Scenario: Create archivador via factory

- GIVEN valid anio, mes, and caja
- WHEN Archivador.Crear(anio, mes, caja, descripcion) is called
- THEN a new Archivador is created with Estado=EstadoArchivador.Activo

#### Scenario: Archivador state changes on prestamo

- GIVEN an Archivador in Activo state
- WHEN RegistrarPrestamo(usuarioId) is called
- THEN Estado changes to EnPrestamo and a Prestamo is created

#### Scenario: Archivador return

- GIVEN an Archivador in EnPrestamo state
- WHEN RegistrarDevolucion() is called
- THEN Estado changes to Activo and the Prestamo's FechaDevolucion is set

### Requirement: Prestamo Entity (REQ-02-06)

The system MUST provide a Prestamo entity linking Archivador to Usuario with fechaPrestamo and optional fechaDevolucion.

#### Scenario: Create prestamo via factory

- GIVEN valid archivadorId and usuarioId
- WHEN Prestamo.Crear(archivadorId, usuarioId) is called
- THEN a new Prestamo is created with FechaPrestamo=UTC now, FechaDevolucion=null

#### Scenario: Record devolucion

- GIVEN a Prestamo with no FechaDevolucion
- WHEN RegistrarDevolucion() is called
- THEN FechaDevolucion is set to UTC now

### Requirement: SolicitudOIRS Entity (REQ-02-07)

The system MUST provide a SolicitudOIRS entity for citizen complaints with tipo (Reclamo/Sugerencia/Consulta/Solicitud), categoria, materia, descripcion, estado (EstadoOIRS), ciudadano data (nombre, email, telefono, direccion), codigoSeguimiento (auto-generated), plazoLegal (20 business days), and estado transitions with audit.

#### Scenario: Create solicitud OIRS via factory

- GIVEN valid tipo, categoria, nombre, email, materia, and descripcion
- WHEN SolicitudOIRS.Crear(tipo, categoria, nombre, email, materia, descripcion) is called
- THEN a new SolicitudOIRS is created with Estado=EstadoOIRS.Recibido, CodigoSeguimiento auto-generated, FechaCreacion=UTC now, PlazoLegal=20 business days from now

#### Scenario: Derivar to departamento

- GIVEN a SolicitudOIRS in Recibido state
- WHEN Derivar(departamentoId) is called
- THEN Estado changes to EnProceso and a derivacion record is created

#### Scenario: Cerrar requires response

- GIVEN a SolicitudOIRS in EnProceso state
- WHEN Cerrar(respuesta) is called with a non-empty respuesta
- THEN Estado changes to Cerrado, FechaCierre is set, and Respuesta is stored

#### Scenario: Cerrar without response rejected

- GIVEN a SolicitudOIRS in EnProceso state
- WHEN Cerrar("") is called with empty respuesta
- THEN an InvalidOperationException is thrown requiring a response

### Requirement: EF Core Configurations and Migration (REQ-03-01)

The system MUST provide EF Core configurations for all 7 new entities following existing patterns: snake_case column names, schema "docflow", proper PKs, FKs, indexes, cascade rules, and unique constraints. A migration SHALL create all new tables.

#### Scenario: Migration applies cleanly

- GIVEN the DocFlowDbContext with 7 new DbSets registered
- WHEN `dotnet ef database update` is executed after `dotnet ef migrations add AddPhase0Entities`
- THEN all 7 new tables are created in the docflow schema
- AND the migration is idempotent (re-running succeeds)

#### Scenario: Seed and query new entities

- GIVEN the database with the Phase 0 migration applied
- WHEN a test seeds Expediente, Proveedor, Factura, Archivador, Prestamo, Hito, SolicitudOIRS records
- THEN each entity can be queried by Id and returns correct field values
- AND FK navigation properties resolve correctly (Expediente.Hitos, Archivador.Prestamos, etc.)

#### Scenario: Unique constraints enforced

- GIVEN Proveedor with RUT "12345678-9" already persisted
- WHEN a second Proveedor with the same RUT is saved
- THEN the database raises a unique constraint violation
- AND SolicitudOIRS.CodigoSeguimiento is also unique-constrained

### MODIFIED Requirement: Usuario Entity Extensions (REQ-01-05)

The Usuario entity MUST be extended with authentication security fields: `Rut` (string), `RefreshTokenHash` (string?), `RefreshTokenExpiry` (DateTime?), `FailedLoginAttempts` (int, default 0), `LockedUntil` (DateTime?), `LastLogin` (DateTime?), `MfaEnabled` (bool, default false), `MfaSecretKey` (string?). The `Crear()` factory signature SHALL accept a `rut` parameter. A new `SetRefreshToken(string hash, DateTime expiry)` method SHALL update the token fields.
(Previously: Usuario had only basic fields: Id, NombreCompleto, Email, Rol, DepartamentoId, Activo, PasswordHash, CreadoEn, ActualizadoEn)

#### Scenario: Create user with RUT
- GIVEN the `Usuario.Crear` factory method
- WHEN invoked with valid nombre, email, rol, and rut
- THEN Rut is set, FailedLoginAttempts=0, MfaEnabled=false, RefreshTokenHash/MfaSecretKey/LockedUntil/LastLogin are null

#### Scenario: Store and rotate refresh token
- GIVEN an existing Usuario with a stored RefreshTokenHash
- WHEN `SetRefreshToken(newHash, newExpiry)` is called
- THEN RefreshTokenHash = newHash, RefreshTokenExpiry = newExpiry

#### Scenario: Track failed login attempts
- GIVEN a Usuario with FailedLoginAttempts=3
- WHEN `IncrementFailedAttempts()` is called
- THEN FailedLoginAttempts=4
- WHEN FailedLoginAttempts reaches 5 and `IncrementFailedAttempts()` is called
- THEN LockedUntil is set to UTC now + 30 minutes, FailedLoginAttempts reset to 0

#### Scenario: Record last login
- GIVEN an authenticated session
- WHEN login succeeds
- THEN `SetLastLogin(DateTime.UtcNow)` updates LastLogin, and `FailedLoginAttempts` is reset to 0

### ADDED Requirement: IUsuarioRepository (REQ-01-06)

The system MUST provide `IUsuarioRepository` in `DocFlow.Domain.Interfaces`. It SHALL include: `GetByIdAsync(Guid)`, `GetByEmailAsync(string)`, `GetByRutAsync(string)`, `ListAsync()`, `AddAsync(Usuario)`, `UpdateAsync(Usuario)`.
(Previously: No IUsuarioRepository existed — auth operations used DbContext directly)

#### Scenario: Find by email
- GIVEN a Usuario with Email "test@docflow.cl"
- WHEN `GetByEmailAsync("test@docflow.cl")` is called
- THEN the matching Usuario is returned, or null if not found

### ADDED Requirement: Documento Entity Flow-Type Fields (REQ-XX)

Documento entity SHALL be expanded with 10+ nullable flow-specific fields. All new fields MUST be backward-compatible (nullable) and MUST NOT break existing Bandeja queries. The existing `Crear()` factory SHALL remain unmodified.

**LLEGAN fields:** `CargoRemitente` (string?), `InstitucionOrigen` (string?), `NroDocumentoOrigen` (string?), `CheckDigit` (string?)
**CIRCULAN fields:** `ParaDestinatarios` (string? — JSON array of Guids), `DeArea` (string?)
**SALEN fields:** `DestinatarioExterno` (string?), `CargoDestinatario` (string?), `InstitucionDestino` (string?), `ViaEnvio` (string?)
**Global:** `Folios` (int?), `TipoDocumentoEnum` (TipoDocumento?), `Urgente` (bool?), `Reservado` (bool?)

#### Scenario: LLEGAN fields persisted with others null

- GIVEN a Documento created with flow=LLEGAN
- WHEN the entity is persisted
- THEN CargoRemitente, InstitucionOrigen, NroDocumentoOrigen, CheckDigit are stored with their values
- AND ParaDestinatarios, DeArea, DestinatarioExterno, CargoDestinatario, InstitucionDestino, ViaEnvio remain null

#### Scenario: CIRCULAN Para stored as JSON array

- GIVEN a Documento created with flow=CIRCULAN and 3 ParaDestinatarios
- WHEN the entity is persisted
- THEN the ParaDestinatarios column contains a JSON string like `["guid1","guid2","guid3"]`
- AND DeArea stores the originating area name

#### Scenario: SALEN fields stored correctly

- GIVEN a Documento created with flow=SALEN
- WHEN the entity is persisted
- THEN DestinatarioExterno, CargoDestinatario, InstitucionDestino, ViaEnvio are stored
- AND LLEGAN/CIRCULAN fields remain null

#### Scenario: Existing Bandeja queries unaffected

- GIVEN existing BandejaRepository queries
- WHEN BandejaController endpoints are called after migration
- THEN all existing inbox endpoints return documents with the same schema as before
- AND the expanded Documento fields do not cause SELECT or JOIN failures

### Requirement: TareaExpediente Entity (REQ-02-08)

The system MUST provide a TareaExpediente entity with FK to Expediente and FK to Usuario (asignadoA). Factory Crear() SHALL set Estado=Pendiente.

#### Scenario: Create task via factory

- GIVEN valid expedienteId, titulo, and asignadoA
- WHEN TareaExpediente.Crear(expedienteId, titulo, asignadoA) is called
- THEN a new task is created with Estado=Pendiente, CreadoEn=UTC now

#### Scenario: Task state transitions

- GIVEN a task in Pendiente state
- WHEN Iniciar() → THEN Estado=EnProgreso
- WHEN Completar(nota) → THEN Estado=Completada and NotaCompletacion is set

### Requirement: BitacoraExpediente Entity (REQ-02-09)

The system MUST provide a BitacoraExpediente entity logging every action on an Expediente with FK to Expediente and FK to Usuario. Entries are append-only.

#### Scenario: Create bitacora entry

- GIVEN an Expediente and a user performing an action
- WHEN BitacoraExpediente.Registrar(expedienteId, usuarioId, accion, detalle) is called
- THEN an entry is created with Fecha=UTC now, immutable after creation

### Requirement: ExpedienteDocumento Join Entity (REQ-02-10)

The system MUST provide an ExpedienteDocumento join entity for M:N between Expediente and Documento. FK to Expediente and FK to Documento SHALL form a composite unique constraint.

#### Scenario: Link document to expediente

- GIVEN an Expediente and a Documento not yet linked
- WHEN ExpedienteDocumento.Vincular(expedienteId, documentoId) is called
- THEN a join row is created with VinculadoEn=UTC now

#### Scenario: Duplicate link rejected

- GIVEN Documento already linked to Expediente
- WHEN linking the same pair again
- THEN the unique constraint prevents insertion

### Requirement: EF Core Configs for New Entities (REQ-03-02)

The system MUST add EF Core configurations for TareaExpediente, BitacoraExpediente, and ExpedienteDocumento following existing conventions (snake_case, docflow schema, composite indexes). Migration SHALL create all new tables.

#### Scenario: Migration applies cleanly

- GIVEN the DocFlowDbContext with 3 new DbSets registered
- WHEN migration runs
- THEN TareaExpediente, BitacoraExpediente, and ExpedienteDocumento tables are created