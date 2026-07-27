# Design: Módulo 11 — DocDigital (Gobierno Digital)

## Technical Approach

New vertical slice following existing `Proveedores`/`ChileProveedorService` patterns. Domain entities + interfaces → Application CQRS (MediatR) → Infrastructure (HttpClient + EF Core + BackgroundService) → API Controller. Stub/dev implementations mirror `ChileProveedorService`. Existing `Documento`, `SubBandeja.DocDigital`, and `TipoFormato.REC` remain unchanged.

## Architecture Decisions

| Decision | Choice | Rejected | Rationale |
|----------|--------|----------|-----------|
| DocDigital identity | New `DocDigitalDocumento` entity (FK to Documento) | Add columns to Documento | Single Responsibility; tracking lifecycle is a separate concern |
| OAuth2 token caching | In-memory `ConcurrentDictionary<string, TokenCacheEntry>` in `DocDigitalAuthService` | IDistributedCache (Redis) | Dev-first; upgrade path to Redis for production maintained via interface |
| Polling engine | `IHostedService` → `BackgroundService` | Hangfire | Alignment with `sdd/fase8-docdigital/proposal` scope; Hangfire deferred |
| Stub strategy | Single class + env flag, following `ChileProveedorService` | Separate stub/prod classes | Proven pattern in codebase; one less DI registration |

## Data Flow

```
DocDigital API (external) ────→ DocDigitalService ──→ DocDigitalAuthService (OAuth2)
                                       │                          │
                 ┌─────────────────────┤                          │
                 ▼                     ▼                          ▼
    DocDigitalPollingService    Application Handlers      Token Cache (memory)
    (BackgroundService 15min)   (CQRS via MediatR)
                 │                     │
                 ▼                     ▼
      DocDigitalDocumentoRepo ──→ DocFlowDbContext (postgres)
                 │
                 ▼
          Documento entity (FK)
```

## File Changes

### Domain (PR #1)
| File | Action | Description |
|------|--------|-------------|
| `Domain/Entities/DocDigitalDocumento.cs` | Create | Tracking entity: Id, DocumentoId FK, DocDigitalId, Cite, EstadoSeguimiento, FechaUltimaActualizacion |
| `Domain/Enums/EstadoSeguimiento.cs` | Create | Pendiente, Entregado, Lectura, Archivado |
| `Domain/Interfaces/IDocDigitalAuthService.cs` | Create | `ObtenerTokenAsync()` → (AccessToken, ExpiresAt) tuple |
| `Domain/Interfaces/IDocDigitalService.cs` | Create | Bandeja, Registrar, Enviar, Estado, DescargarPdf |
| `Domain/Interfaces/IDocDigitalDocumentoRepository.cs` | Create | CRUD + GetByDocDigitalId, GetPendientesEnviados |

### Infrastructure (PR #2)
| File | Action | Description |
|------|--------|-------------|
| `Infrastructure/Services/DocDigitalAuthService.cs` | Create | HttpClient + in-memory token cache; stub returns dummy token |
| `Infrastructure/Services/DocDigitalService.cs` | Create | HttpClient to api.doc.digital.gob.cl; stub returns sample data |
| `Infrastructure/Repositories/DocDigitalDocumentoRepository.cs` | Create | EF Core implementation |
| `Infrastructure/Data/Configurations/DocDigitalDocumentoConfiguration.cs` | Create | Fluent API: snake_case, DocDigitalId unique index, FK to documentos, HasConversion on enum |
| `Infrastructure/Data/DocFlowDbContext.cs` | Modify | Add `DbSet<DocDigitalDocumento>` |
| `Infrastructure/DependencyInjection.cs` | Modify | Register 3 new services + DbSet |

### Application (PR #3)
| File | Action | Description |
|------|--------|-------------|
| `Application/DocDigital/Commands/RegistrarDocDigital/RegistrarDocDigitalCommand.cs` | Create | Create Documento (REC) + DocDigitalDocumento; duplicate check |
| `Application/DocDigital/Commands/EnviarDocDigital/EnviarDocDigitalCommand.cs` | Create | Verify firma → upload to DocDigital → set Entregado |
| `Application/DocDigital/Commands/RefreshTracking/RefreshTrackingCommand.cs` | Create | Force status refresh from DocDigital API |
| `Application/DocDigital/Queries/GetDocDigitalBandeja/GetDocDigitalBandejaQuery.cs` | Create | Proxy to DocDigital inbox |
| `Application/DocDigital/Queries/ListDocDigitalDocumentos/ListDocDigitalDocumentosQuery.cs` | Create | Paginated list with filters |
| `Application/DocDigital/Queries/GetDocDigitalPdf/GetDocDigitalPdfQuery.cs` | Create | Download + cache as Adjunto |
| `Application/DocDigital/DTOs/` | Create | BandejaItemDto, DocDigitalDocumentoDto, etc. |

### API (PR #4)
| File | Action | Description |
|------|--------|-------------|
| `Api/Controllers/DocDigitalController.cs` | Create | 5 endpoints following ProveedoresController pattern |
| `Api/appsettings.json` | Modify | Add `DocDigital:BaseUrl`, `DocDigital:ClientId`, `DocDigital:ClientSecret`, `DocDigital:PollingIntervalMinutes` |

### Polling (PR #5)
| File | Action | Description |
|------|--------|-------------|
| `Infrastructure/BackgroundJobs/DocDigitalPollingService.cs` | Create | BackgroundService, 15min interval, circuit breaker (3 retries, 5min cooldown) |
| `Infrastructure/DependencyInjection.cs` | Modify | Register as `AddHostedService<DocDigitalPollingService>()` |

### Frontend (PR #6)
| File | Action | Description |
|------|--------|-------------|
| `ui/src/types/docdigital.ts` | Create | EstadoSeguimiento, DocDigitalBandejaItem, DocDigitalDocumentoDto, request DTOs |
| `ui/src/lib/api/docdigital.ts` | Create | API client functions (5 endpoints) |
| `ui/src/hooks/useDocDigital.ts` | Create | TanStack Query hooks |
| `ui/src/pages/DocDigitalPage.tsx` | Create | Bandeja DocDigital with status badges, or integrate into InboxPage sub-tab |

## Interfaces / Contracts

```csharp
// Domain/Interfaces/IDocDigitalAuthService.cs
public interface IDocDigitalAuthService
{
    Task<(string AccessToken, DateTime ExpiresAt)> ObtenerTokenAsync(CancellationToken ct = default);
}

// Domain/Interfaces/IDocDigitalService.cs
public interface IDocDigitalService
{
    Task<IReadOnlyList<DocDigitalBandejaItem>> ObtenerBandejaAsync(string accessToken, CancellationToken ct);
    Task<string> RegistrarDocumentoAsync(string accessToken, /* ... */, CancellationToken ct);
    Task EnviarDocumentoAsync(string accessToken, /* ... */, byte[] signedPdf, CancellationToken ct);
    Task<EstadoSeguimiento> ObtenerEstadoAsync(string accessToken, string docDigitalId, CancellationToken ct);
    Task<byte[]> DescargarPdfAsync(string accessToken, string docDigitalId, CancellationToken ct);
}
```

## Testing Strategy

| Layer | What | Approach |
|-------|------|----------|
| Domain | EstadoSeguimiento transitions, DocDigitalDocumento factory | xUnit unit tests |
| Application | Command/Query handlers with mocked interfaces | xUnit + Moq |
| Infrastructure | Stub services return expected data, EF Core config validates schema | xUnit + WebApplicationFactory |
| API | Controller returns correct status codes for each scenario | xUnit + WebApplicationFactory |
| Frontend | Hook renders loading/error/success states | Vitest + Testing Library |

## Rollout

No migration required for existing data. DocDigitalDocumento is a new table. Stub implementations active by default in dev (no real API calls). Production activation requires valid credentials in appsettings. Polling service auto-registers as hosted service but no-ops when no credentials configured.

## Open Questions

- [ ] Are DocDigital API credentials (ClientId/ClientSecret) available for dev testing?
