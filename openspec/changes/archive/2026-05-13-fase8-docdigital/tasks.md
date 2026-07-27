# Tasks: Módulo 11 — DocDigital (Gobierno Digital)

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~1500 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR 1 → PR 2 → PR 3 → PR 4 → PR 5 → PR 6 |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Base | Notes |
|------|------|-----------|------|-------|
| 1 | Domain types & interfaces | PR 1 | feature/fase8-docdigital | Tests included |
| 2 | Infrastructure services & repo | PR 2 | PR 1 branch | Stub implementations |
| 3 | Application CQRS handlers | PR 3 | PR 2 branch | Tests included |
| 4 | API controller & config | PR 4 | PR 3 branch | Integration tests |
| 5 | Background polling service | PR 5 | PR 4 branch | Circuit breaker logic |
| 6 | Frontend views & hooks | PR 6 | PR 5 branch | Vitest + Testing Library |

## Phase 1: Domain (PR #1)

- [x] 1.1 Create `api/DocFlow.Domain/Enums/EstadoSeguimiento.cs` — Pendiente, Entregado, Lectura, Archivado
- [x] 1.2 Create `api/DocFlow.Domain/Entities/DocDigitalDocumento.cs` — Id, DocumentoId (FK), DocDigitalId, Cite, EstadoSeguimiento, FechaUltimaActualizacion
- [x] 1.3 Create `api/DocFlow.Domain/Interfaces/IDocDigitalAuthService.cs` — ObtenerTokenAsync → (AccessToken, ExpiresAt)
- [x] 1.4 Create `api/DocFlow.Domain/Interfaces/IDocDigitalService.cs` — Bandeja, Registrar, Enviar, Estado, DescargarPdf
- [x] 1.5 Create `api/DocFlow.Domain/Interfaces/IDocDigitalDocumentoRepository.cs` — CRUD + GetByDocDigitalId, GetPendientesEnviados
- [x] 1.6 Write `api/DocFlow.Domain.Tests/` — unit tests for estado lifecycle state machine and factory invariants

## Phase 2: Infrastructure (PR #2)

- [x] 2.1 Create `api/DocFlow.Infrastructure/Services/DocDigitalAuthService.cs` — HttpClient + in-memory token cache; stub returns dummy token
- [x] 2.2 Create `api/DocFlow.Infrastructure/Services/DocDigitalService.cs` — HttpClient to api.doc.digital.gob.cl; stub returns sample data
- [x] 2.3 Create `api/DocFlow.Infrastructure/Repositories/DocDigitalDocumentoRepository.cs` — EF Core implementation
- [x] 2.4 Create `api/DocFlow.Infrastructure/Data/Configurations/DocDigitalDocumentoConfiguration.cs` — Fluent API, snake_case, DocDigitalId unique index, FK to documentos
- [x] 2.5 Modify `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` — Add `DbSet<DocDigitalDocumento>`
- [x] 2.6 Modify `api/DocFlow.Infrastructure/DependencyInjection.cs` — Register 3 new services + repository

## Phase 3: Application (PR #3)

- [x] 3.1 Create `api/DocFlow.Application/DocDigital/DTOs/` — BandejaItemDto, DocDigitalDocumentoDto, RegistrarRequest, EnviarRequest
- [x] 3.2 Create `RegistrarDocDigital` command/handler — duplicate check by DocDigitalId (409), creates Documento (REC) + DocDigitalDocumento
- [x] 3.3 Create `EnviarDocDigital` command/handler — verify Firma (422), upload to DocDigital, set Entregado
- [x] 3.4 Create `RefreshTracking` command/handler — force status refresh from DocDigital API (individual or bulk)
- [x] 3.5 Create `GetDocDigitalBandeja` query/handler — proxy inbox items from DocDigital API
- [x] 3.6 Create `ListDocDigitalDocumentos` query/handler — paginated list with estado filter + date range
- [x] 3.7 Create `GetDocDigitalPdf` query/handler — download PDF, store as Adjunto, cache on subsequent calls
- [x] 3.8 Write `api/DocFlow.Application.Tests/` — unit tests for each handler with mocked services (xUnit + Moq)

## Phase 4: API (PR #4)

- [x] 4.1 Create `api/DocFlow.Api/Controllers/DocDigitalController.cs` — 6 endpoints: GET bandeja, POST registrar, POST enviar, GET documentos (paginated), GET documentos/{id}/pdf, POST tracking/refresh
- [x] 4.2 Modify `api/DocFlow.Api/appsettings.json` — Add DocDigital section (BaseUrl, ClientId, ClientSecret, PollingIntervalMinutes)
- [x] 4.3 Write `api/DocFlow.Api.Tests/` — integration tests for status codes: 200, 400, 404, 409, 422 (WebApplicationFactory)

## Phase 5: Background Polling (PR #5)

- [x] 5.1 Create `api/DocFlow.Infrastructure/BackgroundJobs/DocDigitalPollingService.cs` — BackgroundService with configurable interval (15min default), 3 retries with exponential backoff (1s, 2s, 4s), circuit breaker (3 consecutive auth failures → open, 5min cooldown → probe)
- [x] 5.2 Modify `api/DocFlow.Infrastructure/DependencyInjection.cs` — `AddHostedService<DocDigitalPollingService>()`

## Phase 6: Frontend (PR #6)

- [x] 6.1 Create `ui/src/types/docdigital.ts` — EstadoSeguimiento type, DocDigitalBandejaItem, DocDigitalDocumentoDto, request DTOs
- [x] 6.2 Create `ui/src/lib/api/docdigital.ts` — API client functions for all 6 endpoints
- [x] 6.3 Create `ui/src/hooks/useDocDigital.ts` — TanStack Query hooks (useDocDigitalBandeja, useDocDigitalDocumentos, useRegistrarDocDigital, useEnviarDocDigital, useDocDigitalPdf, useRefreshTracking)
- [x] 6.4 Create `ui/src/pages/DocDigitalPage.tsx` — Bandeja DocDigital view with estado badges and actions
- [x] 6.5 Write `ui/src/pages/DocDigitalPage.test.tsx` — hook states (loading, data, error), page rendering (Vitest + Testing Library)
