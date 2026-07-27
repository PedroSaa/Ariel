# Document Registration Specification

## Purpose

Register documents across 3 flows — LLEGAN (REC,PAR), CIRCULAN (MEM,DES,CIR,INF), SALEN (OFI,RES,ORD,CAR) — with per-flow field validators, CRUD API endpoints, and a step-by-step UI wizard.

---

## Requirements

### REQ-01: Documento Entity Flow-Type Expansion

Documento SHALL expand with 10+ nullable fields organized by flow type. All MUST be backward-compatible (nullable). LLEGAN: `CargoRemitente`, `InstitucionOrigen`, `NroDocumentoOrigen`, `CheckDigit`. CIRCULAN: `ParaDestinatarios` (JSON array of Guids), `DeArea`. SALEN: `DestinatarioExterno`, `CargoDestinatario`, `InstitucionDestino`, `ViaEnvio`. Global: `Folios`, `TipoDocumentoEnum`, `Urgente`, `Reservado`.

#### Scenario: LLEGAN fields persisted, others null

- GIVEN a Documento created with flow=LLEGAN
- WHEN it is persisted
- THEN CargoRemitente, InstitucionOrigen, NroDocumentoOrigen, CheckDigit are stored
- AND fields from CIRCULAN and SALEN remain null

#### Scenario: CIRCULAN Para stored as JSON

- GIVEN a Documento created with flow=CIRCULAN and multiple ParaDestinatarios
- WHEN persisted
- THEN ParaDestinatarios column stores a valid JSON array of Guid strings
- AND DeArea stores the originating area

### REQ-02: Flow-Type Factory Methods

Documento SHALL provide 3 static factory methods: `CrearLlegan()` (Estado=Pendiente, EsExterno=true), `CrearCirculan()` (Estado=Borrador, EsExterno=false), `CrearSalida()` (Estado=Borrador, EsExterno=true). The existing `Crear()` factory SHALL NOT be modified.

#### Scenario: CrearLlegan creates Pendiente

- GIVEN valid LLEGAN parameters
- WHEN Documento.CrearLlegan(...) is called
- THEN Estado=EstadoDocumento.Pendiente, EsExterno=true, CreadoEn=UTC now

#### Scenario: CrearCirculan creates Borrador

- GIVEN valid CIRCULAN parameters
- WHEN Documento.CrearCirculan(...) is called
- THEN Estado=Borrador, EsExterno=false, CreadoEn=UTC now

#### Scenario: CrearSalida creates Borrador

- GIVEN valid SALEN parameters
- WHEN Documento.CrearSalida(...) is called
- THEN Estado=Borrador, EsExterno=true, CreadoEn=UTC now

### REQ-03: CreateDocumentCommand with Per-Flow Validators

CreateDocumentCommand SHALL carry a `FlowType` discriminator (LLEGAN/CIRCULAN/SALEN). FluentValidation SHALL validate per flow: LLEGAN requires Remitente + NroDocumentoOrigen; CIRCULAN requires ParaDestinatarios (at least 1) + DeArea; SALEN requires DestinatarioExterno + ViaEnvio.

#### Scenario: LLEGAN requires Remitente

- GIVEN a CreateDocumentCommand with FlowType=LLEGAN and empty Remitente
- WHEN validated
- THEN validation fails with "Remitente es requerido para documentos LLEGAN"

#### Scenario: CIRCULAN requires at least one Para

- GIVEN a CreateDocumentCommand with FlowType=CIRCULAN and empty ParaDestinatarios
- WHEN validated
- THEN validation fails with "Debe especificar al menos un destinatario"

#### Scenario: SALEN requires DestinatarioExterno

- GIVEN a CreateDocumentCommand with FlowType=SALEN and empty DestinatarioExterno
- WHEN validated
- THEN validation fails with "Destinatario externo es requerido"

### REQ-04: UpdateDocumentCommand

UpdateDocumentCommand SHALL allow partial updates of flow-type nullable fields. Non-nullable fields (Formato, Estado) SHALL NOT be updated via this command.

#### Scenario: Update LLEGAN fields

- GIVEN an existing LLEGAN document
- WHEN UpdateDocumentCommand is sent with new CargoRemitente and NroDocumentoOrigen
- THEN only those fields are updated, other fields unchanged

### REQ-05: GetDocumentQuery + ListDocumentsQuery

GetDocumentQuery SHALL return a full Documento DTO with all expanded fields. ListDocumentsQuery SHALL support filters: Formato, Estado, Fecha range (Desde/Hasta), Materia full-text, FlowType. Results SHALL be paginated (50 per page).

#### Scenario: Full document DTO returned

- GIVEN a document exists with flow-specific fields populated
- WHEN GetDocumentQuery is executed
- THEN the DTO includes all expanded fields for that flow type

#### Scenario: Filter by flow type

- GIVEN documents of all 3 flow types exist
- WHEN ListDocumentsQuery is executed with FlowType=LLEGAN
- THEN only LLEGAN documents are returned

### REQ-06: DeleteDocumentCommand (Soft Delete)

DeleteDocumentCommand SHALL set `EstaEliminado=true` on the Documento entity. Soft-deleted documents SHALL be excluded from ListDocumentsQuery by default. The entity record SHALL NOT be removed from the database.

#### Scenario: Soft delete excludes from list

- GIVEN a document exists and is deleted
- WHEN ListDocumentsQuery is executed
- THEN the soft-deleted document is NOT in the results

### REQ-07: DocumentosController CRUD

DocumentosController SHALL expose 5 endpoints at `/api/documentos`: POST (create), GET (list), GET `{id}` (detail), PUT `{id}` (update), DELETE `{id}` (soft-delete). POST SHALL return 201 with Location header. GET list SHALL support query params for all filters. 404 SHALL be returned for nonexistent documents.

#### Scenario: Create returns 201

- GIVEN valid CreateDocumentCommand body
- WHEN POST /api/documentos
- THEN response is 201 Created with Location header pointing to /api/documentos/{id}

#### Scenario: Get nonexistent returns 404

- GIVEN no document with the given id
- WHEN GET /api/documentos/{nonexistentId}
- THEN response is 404 NotFound

#### Scenario: List with fecha range filter

- GIVEN documents created in January and February
- WHEN GET /api/documentos?fechaDesde=2026-02-01&fechaHasta=2026-02-28
- THEN only February documents are returned

### REQ-08: Flow-Type Stepper UI

RegisterDocPage SHALL render a Stepper with dynamic step count by flow: LLEGAN=3 steps (Tipo → Datos → Adjuntos/Referencias), CIRCULAN=2 steps (Tipo → Datos), SALEN=2 steps (Tipo → Datos). Selecting a flow SHALL reconfigure the Stepper immediately without page reload.

#### Scenario: Stepper shows 3 steps for LLEGAN

- GIVEN user navigates to /documentos/nuevo
- WHEN the user selects "LLEGAN" flow
- THEN the Stepper displays 3 steps with labels "Tipo", "Datos", "Adjuntos/Referencias"

#### Scenario: Stepper shows 2 steps for CIRCULAN

- GIVEN user navigates to /documentos/nuevo
- WHEN the user selects "CIRCULAN" flow
- THEN the Stepper displays 2 steps with labels "Tipo", "Datos"

### REQ-09: DocumentForm with RHF + Zod by Flow

DocumentForm SHALL use React Hook Form with a discriminated Zod schema union keyed by flow type. Each flow schema SHALL include only its relevant fields. Invalid submissions SHALL show inline field errors. Successful submission SHALL POST to /api/documentos and redirect to /inbox.

#### Scenario: Submit creates document and redirects

- GIVEN a DocumentForm with valid LLEGAN data
- WHEN the user clicks "Registrar"
- THEN POST /api/documentos is called with flow-type fields
- AND on success, the app navigates to /inbox

#### Scenario: Invalid fields show inline errors

- GIVEN a DocumentForm with missing required Remitente for LLEGAN
- WHEN the user submits
- THEN Zod validation rejects the form
- AND the Remitente field shows an inline error message

### REQ-10: Attachment Upload Support

DocumentForm SHALL support file uploads via a FileUploader (drag & drop). Files SHALL be submitted as multipart/form-data alongside the document metadata. Each file SHALL be stored as an Adjunto record linked to the Documento.

#### Scenario: Upload files with document creation

- GIVEN the user has selected 2 files in FileUploader
- WHEN the document is created via POST /api/documentos
- THEN the request body is multipart/form-data containing both the JSON metadata and the file binaries
- AND 2 Adjunto records are created linked to the Documento

### REQ-11: Post-Registration DocumentoOnline Creation

After a `Documento` is created via `POST /api/documentos`, the system SHALL check whether the document's `Formato` has a configured template. If a template exists, the system MUST create a `DocumentoOnline` record (linked 1:1 to the new `Documento`) with `contenidoEstado=Borrador` and `plantillaRuta` resolved via `IPlantillaResolver`. The POST response and behavior SHALL remain unchanged (201 + Location header) — this creation is a synchronous side effect.

#### Scenario: DocumentoOnline created for RESUMIBLE format

- GIVEN a valid CreateDocumentCommand with `Formato=RES` (which has a configured template)
- WHEN `POST /api/documentos` creates the Documento
- THEN a `DocumentoOnline` record is created with `contenidoEstado=Borrador`
- AND `plantillaRuta` points to the RES template on the filesystem
- AND the response remains `201 Created` with the Location header unchanged

#### Scenario: No DocumentoOnline for non-template format

- GIVEN a valid CreateDocumentCommand with `Formato=CAR` (no configured template)
- WHEN `POST /api/documentos` creates the Documento
- THEN no `DocumentoOnline` record is created
- AND the response remains `201 Created` normally

#### Scenario: Template resolution failure

- GIVEN a Documento is created with a format that claims to have a template
- WHEN `IPlantillaResolver` cannot find the template file on disk
- THEN the Documento is still created successfully (201)
- AND `DocumentoOnline` is NOT created
- AND a warning is logged
