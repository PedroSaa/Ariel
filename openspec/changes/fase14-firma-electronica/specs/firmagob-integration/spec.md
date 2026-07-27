# firmagob-integration Specification

## Purpose

Contract and stub for the FirmaGob external signing service. Defines the seam that decouples the Application layer from any specific implementation, enabling the stub to be replaced by a real HTTP client without modifying Application code.

## Requirements

### Requirement: IFirmaGobService Contract (REQ-FG-01)

The system MUST define `IFirmaGobService` in `DocFlow.Domain.Interfaces` (or `DocFlow.Application.Interfaces`) with the following methods:

| Method | Signature | Returns |
|--------|-----------|---------|
| SolicitarTicket | `(Guid documentoId, Guid solicitadoPor)` | `Task<FirmaGobTicketResult>` |
| ConsultarEstado | `(string externalTicketId)` | `Task<FirmaGobEstadoResult>` |
| ValidarFirma | `(string externalTicketId)` | `Task<FirmaGobValidacionResult>` |

`FirmaGobTicketResult` MUST include: `ExternalTicketId` (string), `Success` (bool), `Error` (string?).  
`FirmaGobEstadoResult` MUST include: `Estado` (string), `Success` (bool).  
`FirmaGobValidacionResult` MUST include: `Firmado` (bool), `Success` (bool), `Error` (string?).

The interface MUST NOT expose HTTP, configuration, or infrastructure concerns.

#### Scenario: Contract is injectable

- GIVEN IFirmaGobService registered in DI
- WHEN Application handlers resolve IFirmaGobService
- THEN they receive the registered implementation without knowledge of the concrete type

---

### Requirement: StubFirmaGobService (REQ-FG-02)

The system MUST provide `StubFirmaGobService` in `DocFlow.Infrastructure.Services` implementing `IFirmaGobService`. It MUST follow the same stub pattern as `StubSiiDteInboxService` and `StubMercadoPublicoMatcher`.

**Behavior:**
- `SolicitarTicket`: returns `ExternalTicketId = "FGOB-{Guid.NewGuid()}"`, `Success=true`
- `ConsultarEstado`: returns `Estado="Pendiente"`, `Success=true`
- `ValidarFirma`: returns `Firmado=true`, `Success=true` by default; configurable via `appsettings.json` flag `FirmaGob:StubRejectFirma=true` to simulate rejection

The stub MUST NOT make any HTTP calls or require external configuration to function.

#### Scenario: SolicitarTicket returns FGOB prefixed id

- GIVEN StubFirmaGobService is injected
- WHEN `SolicitarTicket(documentoId, solicitadoPor)` is called
- THEN result.Success=true and result.ExternalTicketId starts with "FGOB-"
- AND each call produces a unique ExternalTicketId

#### Scenario: ValidarFirma returns success by default

- GIVEN StubFirmaGobService with no overrides configured
- WHEN `ValidarFirma(externalTicketId)` is called
- THEN result.Firmado=true and result.Success=true

#### Scenario: ValidarFirma simulates rejection via config flag

- GIVEN `FirmaGob:StubRejectFirma=true` in appsettings
- WHEN `ValidarFirma(externalTicketId)` is called
- THEN result.Firmado=false, result.Success=true, result.Error="Rechazado por stub"

#### Scenario: ConsultarEstado always succeeds

- GIVEN any externalTicketId
- WHEN `ConsultarEstado(externalTicketId)` is called
- THEN result.Estado="Pendiente" and result.Success=true

---

### Requirement: DI Registration (REQ-FG-03)

The system MUST register `StubFirmaGobService` as the concrete implementation of `IFirmaGobService` in `Infrastructure` DI setup. The binding MUST be swappable to a real implementation by changing only the DI registration — no Application layer changes required.

#### Scenario: Swap to real implementation

- GIVEN a `RealFirmaGobService : IFirmaGobService` is created
- WHEN the DI registration is updated to bind `IFirmaGobService → RealFirmaGobService`
- THEN all Application handlers continue to work without modification
- AND no Application layer files need to change

---

### Requirement: Delta — domain-entities-phase0 (REQ-FG-04)

The system MUST add `FirmaTicket` entity and `EstadoFirma` enum to the domain model. This is a DELTA to `domain-entities-phase0`.

`EstadoFirma` MUST define values: `Pendiente`, `EnProceso`, `Firmado`, `Rechazado`, `Expirado`.

EF Core configuration for `FirmaTicket` MUST follow existing conventions (snake_case, schema `docflow`). A migration MUST add the `firma_tickets` table.

#### Scenario: EstadoFirma values

- GIVEN EstadoFirma enum is defined
- WHEN inspecting its values
- THEN it contains: Pendiente, EnProceso, Firmado, Rechazado, Expirado

#### Scenario: Migration creates firma_tickets table

- GIVEN migration applied
- WHEN database is updated
- THEN `firma_tickets` table exists with FK to `documentos` and to `usuarios`

---

### Requirement: Delta — document-detail TieneFirma (REQ-FG-05)

The `TieneFirma` field on `DocumentoDetalleDto` MUST be resolved via a LEFT JOIN on `FirmaTickets` where `Estado IN (Pendiente, EnProceso, Firmado)` instead of a persisted column. This is a DELTA to `document-detail`.

#### Scenario: TieneFirma true when Firmado ticket exists

- GIVEN Documento "D1" has a FirmaTicket with Estado=Firmado
- WHEN `GET /api/documentos/D1/detalle` is called
- THEN `TieneFirma=true` in the response

#### Scenario: TieneFirma false when no ticket

- GIVEN Documento "D2" has no FirmaTickets
- WHEN `GET /api/documentos/D2/detalle` is called
- THEN `TieneFirma=false` in the response

#### Scenario: Existing document-detail queries unaffected

- GIVEN no FirmaTickets in the database
- WHEN all existing `document-detail` endpoints are called
- THEN responses return `TieneFirma=false` with no errors or schema changes
