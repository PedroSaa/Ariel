# Delta for Domain Entities Phase 0

## ADDED Requirements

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
