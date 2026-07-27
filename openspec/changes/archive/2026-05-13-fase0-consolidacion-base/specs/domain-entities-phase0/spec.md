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

The system MUST provide a Proveedor entity with RUT, nombre (razón social), giro, dirección, teléfono, email, contacto, estado (Activo/Inactivo). RUT MUST be unique. Static Crear() factory SHALL set Activo by default.

#### Scenario: Create proveedor via factory

- GIVEN valid rut, nombre, and giro
- WHEN Proveedor.Crear(rut, nombre, giro) is called
- THEN a new Proveedor is created with Estado=Activo, CreadoEn=UTC now

#### Scenario: Activar/desactivar proveedor

- GIVEN an active Proveedor
- WHEN Desactivar() is called
- THEN Estado changes to Inactivo
- WHEN Activar() is called
- THEN Estado changes to Activo

#### Scenario: Duplicate RUT rejected

- GIVEN a Proveedor with RUT "12345678-9" already exists
- WHEN another Proveedor with the same RUT is attempted
- THEN the database unique constraint prevents creation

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