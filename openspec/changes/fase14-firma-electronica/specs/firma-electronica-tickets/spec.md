# firma-electronica-tickets Specification

## Purpose

Lifecycle management of `FirmaTicket` aggregate: creation, state transitions, validation, querying. Enforces RBAC and integrates with `Documento.Firmar()` via a coordinated transaction.

## Requirements

### Requirement: FirmaTicket Aggregate (REQ-FT-01)

The system MUST provide a `FirmaTicket` aggregate root with fields: `Id` (Guid), `DocumentoId` (Guid), `Estado` (EstadoFirma), `ExternalTicketId` (string?), `SolicitadoPor` (Guid), `FechaSolicitud` (DateTime), `FechaValidacion` (DateTime?), `Observacion` (string?). `EstadoFirma` MUST define: `Pendiente → EnProceso → Firmado | Rechazado | Expirado`.

#### Scenario: Create via factory

- GIVEN a valid documentoId and solicitadoPor
- WHEN `FirmaTicket.Crear(documentoId, solicitadoPor)` is called
- THEN Estado=Pendiente, FechaSolicitud=UTC now, ExternalTicketId=null

#### Scenario: Invalid state transition rejected

- GIVEN a FirmaTicket in Firmado state
- WHEN any transition method is called
- THEN an `InvalidOperationException` is thrown

---

### Requirement: SolicitarFirma Command (REQ-FT-02)

The system MUST validate preconditions before creating a FirmaTicket. The handler MUST call `IFirmaGobService.SolicitarTicket` and store the returned `ExternalTicketId`.

**Preconditions:**
- Documento MUST exist and be in `Recibido` or `EnProceso` state
- No `FirmaTicket` with `Estado=Pendiente` or `EnProceso` for the same `DocumentoId` MAY exist

**Postconditions:**
- A new `FirmaTicket` with `Estado=Pendiente` and the external ticket id is persisted

**RBAC:** Administrador, Ministro de Fe, Firmante MAY execute.

#### Scenario: Happy path

- GIVEN Documento "D1" in Recibido state and no existing pending ticket
- WHEN `SolicitarFirmaCommand(documentoId: "D1")` is dispatched
- THEN a FirmaTicket is created with Estado=Pendiente and ExternalTicketId set

#### Scenario: Documento not found

- GIVEN documentoId references a non-existent document
- WHEN the command is dispatched
- THEN a `NotFoundException` is thrown and no ticket is created

#### Scenario: Documento in invalid state

- GIVEN Documento "D1" in Archivado state
- WHEN `SolicitarFirmaCommand` is dispatched
- THEN a `DomainException` is thrown: "Documento no elegible para firma"

#### Scenario: Duplicate pending ticket

- GIVEN a FirmaTicket with Estado=Pendiente already exists for "D1"
- WHEN `SolicitarFirmaCommand(documentoId: "D1")` is dispatched
- THEN a `ConflictException` is thrown: "Ya existe un ticket de firma activo"

#### Scenario: Unauthorized role

- GIVEN the requesting user has role Usuario
- WHEN `SolicitarFirmaCommand` is dispatched
- THEN a 403 Forbidden is returned

---

### Requirement: ValidarFirma Command (REQ-FT-03)

The handler MUST call `IFirmaGobService.ValidarFirma`, update the `FirmaTicket` estado to `Firmado` or `Rechazado`, and call `Documento.Firmar()` — all within a single transaction. If `IFirmaGobService.ValidarFirma` returns failure, the ticket transitions to `Rechazado` and `Documento.Firmar()` is NOT called.

**RBAC:** Administrador, Ministro de Fe, Firmante MAY execute.

#### Scenario: Successful validation

- GIVEN FirmaTicket "T1" in Pendiente or EnProceso state
- WHEN `ValidarFirmaCommand(ticketId: "T1")` is dispatched and service returns success
- THEN ticket Estado=Firmado, FechaValidacion=UTC now, and Documento.Firmar() is called in same transaction

#### Scenario: Service returns rejection

- GIVEN FirmaTicket "T1" in Pendiente state
- WHEN the command is dispatched and `IFirmaGobService.ValidarFirma` returns failure
- THEN ticket Estado=Rechazado and Documento.Firmar() is NOT called

#### Scenario: Ticket not in signable state

- GIVEN FirmaTicket "T1" in Firmado state
- WHEN `ValidarFirmaCommand` is dispatched
- THEN a `DomainException` is thrown: "Ticket no puede ser validado en su estado actual"

---

### Requirement: GetFirmaTicket Query (REQ-FT-04)

The system MUST return a `FirmaTicketDto` containing: ticket fields + `DocumentoNumero` (string), `DocumentoEstado` (string), `SolicitadoPorNombre` (string).

**RBAC:** All authenticated roles MAY read.

#### Scenario: Ticket found

- GIVEN FirmaTicket "T1" exists
- WHEN `GetFirmaTicketQuery(ticketId: "T1")` is dispatched
- THEN the DTO is returned with document info resolved

#### Scenario: Ticket not found

- GIVEN ticketId "nonexistent"
- WHEN the query is dispatched
- THEN a `NotFoundException` is thrown

---

### Requirement: GetHistorialFirmas Query (REQ-FT-05)

The system MUST return a paginated list of `FirmaTicketDto` filterable by `documentoId?`, `estado?`, `solicitadoPor?`. Default page size is 20. Results MUST be ordered by `FechaSolicitud` descending.

**RBAC:** All authenticated roles MAY read. Non-admin roles SHOULD only see tickets they can access per document visibility rules.

#### Scenario: Filtered by estado

- GIVEN multiple FirmaTickets with varying estados
- WHEN `GetHistorialFirmasQuery(estado: Firmado, page: 1, pageSize: 20)` is dispatched
- THEN only tickets with Estado=Firmado are returned, ordered newest first

#### Scenario: Paginated response

- GIVEN 25 tickets matching the filter
- WHEN page=1, pageSize=20 is requested
- THEN 20 results are returned with `totalCount=25` and `hasNextPage=true`

---

### Requirement: FirmasController REST API (REQ-FT-06)

The system MUST expose:

| Method | Route | Handler |
|--------|-------|---------|
| POST | `/api/firmas/tickets` | SolicitarFirmaCommand |
| GET | `/api/firmas/tickets/{id}` | GetFirmaTicketQuery |
| POST | `/api/firmas/tickets/{id}/validate` | ValidarFirmaCommand |
| GET | `/api/firmas/historial` | GetHistorialFirmasQuery |

All routes MUST require authentication. Role authorization MUST be enforced per REQ-FT-02 and REQ-FT-03.

#### Scenario: 403 on unauthorized role

- GIVEN a request with role Operador
- WHEN POST `/api/firmas/tickets` is called
- THEN 403 Forbidden is returned

#### Scenario: 409 on duplicate ticket

- GIVEN an active pending ticket for documentoId "D1"
- WHEN POST `/api/firmas/tickets` is called with documentoId "D1"
- THEN 409 Conflict is returned

---

### Requirement: FirmasPage UI (REQ-FT-07)

The system MUST provide a `FirmasPage` at `/firmas` listing all `FirmaTickets` visible to the current user (paginated, 20/page). Filters: `estado` (dropdown), free text search on document number. Role-gated action buttons: "Solicitar Firma" (Administrador/Ministro de Fe/Firmante only).

#### Scenario: List loads for authorized user

- GIVEN a Firmante user with existing tickets
- WHEN `/firmas` is loaded
- THEN a paginated list of tickets is shown with estado badge and document number

#### Scenario: Action button hidden for viewer role

- GIVEN a Usuario (viewer) user
- WHEN `/firmas` is loaded
- THEN the "Solicitar Firma" button is absent

---

### Requirement: FirmaDetailPage UI (REQ-FT-08)

The system MUST provide a `FirmaDetailPage` at `/firmas/:id` showing: ticket estado badge, document info (numero, estado), solicitadoPor, fechaSolicitud, fechaValidacion, observacion. Action buttons: "Solicitar Firma" (creates new ticket for same document; shown if no active ticket), "Validar Firma" (shown if ticket in Pendiente/EnProceso; role-gated to Administrador/Ministro de Fe/Firmante).

#### Scenario: Validar button shown for eligible ticket

- GIVEN FirmaTicket "T1" in Pendiente state and current user is Firmante
- WHEN `FirmaDetailPage` for "T1" renders
- THEN "Validar Firma" button is visible and enabled

#### Scenario: Validar button hidden for viewer

- GIVEN FirmaTicket "T1" in Pendiente state and current user is Usuario
- WHEN `FirmaDetailPage` renders
- THEN no action buttons are shown
