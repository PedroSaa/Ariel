# Proposal: Módulo 11 — DocDigital (Gobierno Digital)

## Intent

Integrate DocFlow with Chile's DocDigital platform for official state communications — read government inbox, register incoming documents, send signed documents, and track delivery status.

## Scope

### In Scope
- OAuth2 Client Credentials auth with DocDigital API
- Inbox reading: `GET https://api.doc.digital.gob.cl/api/v1/bandeja/entrada`
- Register DocDigital documents into DocFlow (Formato=REC, Cite=DocDigital:{Folio})
- Send signed documents back to DocDigital
- Polling sync every 15min via IHostedService BackgroundService
- EstadoSeguimiento lifecycle: Pendiente → Entregado → Lectura → Archivado
- PDF download from DocDigital
- Stub implementations for local dev

### Out of Scope
- Hangfire scheduling (deferred)
- ClaveÚnica auth for DocDigital (uses OAuth2 Client Credentials only)
- Bulk operations; real-time push from DocDigital

## Capabilities

### New Capabilities
- `docdigital-integration`: OAuth2-authenticated REST integration — authenticate, read inbox, register, send, download PDF
- `docdigital-polling`: IHostedService-based 15min sync pulling new documents from DocDigital inbox into DocFlow
- `docdigital-tracking`: Lifecycle tracking of sent documents with estado transitions

### Modified Capabilities
- None

## Approach

New `DocDigitalDocumento` entity (Folio, EstadoSeguimiento, FechaRecepcion). `IDocDigitalAuthService` (OAuth2 token cache) and `IDocDigitalService` (API operations) interfaces in Domain/Interfaces following IChileProveedorService pattern. Stub + HttpClient implementations in Infrastructure/Services. `DocDigitalPollingService : BackgroundService` in Infrastructure/BackgroundJobs. `DocDigitalController` with 4 endpoints. No changes to existing Documento entity or document-registration flow.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `Domain/Entities/DocDigitalDocumento.cs` | New | Tracking entity with EstadoSeguimiento |
| `Domain/Interfaces/IDocDigitalAuthService.cs` | New | OAuth2 token caching contract |
| `Domain/Interfaces/IDocDigitalService.cs` | New | API operations contract |
| `Domain/Enums/EstadoSeguimiento.cs` | New | Pendiente/Entregado/Lectura/Archivado |
| `Infrastructure/Services/DocDigital*` | New | HttpClient + stub implementations |
| `Infrastructure/BackgroundJobs/` | New | 15-min polling BackgroundService |
| `Infrastructure/Data/Configurations/` | New | EF Core config for DocDigitalDocumento |
| `Api/Controllers/DocDigitalController.cs` | New | 4 REST endpoints |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| DocDigital API unavailable | Medium | Circuit breaker + stub fallback in dev |
| OAuth2 token expiry mid-operation | Low | Token cache with 1-min safety margin |
| API schema changes | Low | Versioned endpoint; integration tests vs stub |

## Rollback Plan

Revert migration for DocDigitalDocumento table. Remove DI registrations. SubBandeja.DocDigital enum entries remain harmless without service. No existing data affected.

## Dependencies

- DocDigital API credentials (ClientId + ClientSecret) in appsettings
- Existing `SubBandeja.DocDigital` and `TipoFormato.REC` enum values (already present)

## Success Criteria

- [ ] `GET /api/docdigital/bandeja` returns inbox items (200)
- [ ] `POST /api/docdigital/registrar` creates Documento with Formato=REC (201)
- [ ] Polling syncs new inbox items every 15min without errors for 1h
- [ ] `POST /api/docdigital/enviar` sends signed PDF, tracks estado=Pendiente
- [ ] EstadoSeguimiento transitions correctly through full lifecycle
- [ ] `GET /api/docdigital/documentos/{id}/pdf` downloads official PDF
- [ ] Stub implementations pass integration tests without real API
