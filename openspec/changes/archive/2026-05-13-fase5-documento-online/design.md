# Design: Módulo 6 — Documento Online

## Technical Approach

Embedded OnlyOffice Document Server (self-hosted Docker) via `@onlyoffice/document-editor-react`. Backend serves editor config with JWT-secured callbacks, file-system version storage (full .docx copies), and OnlyOffice Conversion API for PDF export. Follows existing Clean Architecture + CQRS + TanStack Query patterns. Specs: 3 delta specs (documento-online 9 REQs, document-detail 2 MOD + 1 ADD, document-registration 1 ADD).

## Architecture Decisions

| Decision | Choice | Alternative(s) | Rationale |
|----------|--------|----------------|-----------|
| Editor engine | OnlyOffice Document Server (self-hosted Docker) | CKEditor 5, TinyMCE | Only native .docx fidelity; HTML editors lose formatting on round-trip — unacceptable for government templates |
| License | Developer Edition (paid) for prod; Community Edition (AGPL, 20-conn limit) for dev | Only Community | Developer Edition removes connection limits and AGPL obligation |
| PDF conversion | OnlyOffice Conversion API (same server) | LibreOffice headless, OpenXML SDK | Avoids second service dependency; conversion runs on same Document Server container |
| Version storage | Full .docx copies under `Versiones/{id}/v{N}.docx` | Delta/patch-based | .docx is ZIP; deltas impractical without proprietary diff tooling |
| Template storage | Filesystem under `Plantillas/{Formato}.docx`, configured via `appsettings.json` `TemplateBasePath` | DB-stored blobs | Filesystem is simpler for admin-managed templates; avoids EF Blob overhead |
| JWT for callbacks | OnlyOffice signs callbacks with shared secret (`OnlyOffice:Secret` in `appsettings.json`); backend validates via `IOnlyOfficeJwtService` | No JWT, API key | OnlyOffice mandates JWT for production callbacks; shared-secret HMAC is their standard |
| Editor key | `{documentoOnlineId}_{versionActual}` per session | Random UUID | Prevents editing conflicts: if version increments on another tab, key mismatch blocks stale edits |

## Data Flow

```
User clicks tab          Backend                        OnlyOffice DS
    │                      │                                │
    ├─GET /online/config──→├─IPlantillaResolver.Resolve()   │
    │                      ├─Build config JSON              │
    │←──config + JWT───────┤                                │
    │                      │                                │
    ├─DocumentEditor mounts─┼───────────────────────────────→│
    │                      │  (loads template via config.url)│
    │  [User edits .docx]  │                                │
    │                      │                                │
    │                      │←──POST /callback (JWT + .docx)─┤
    │                      ├─IOnlyOfficeJwtService.Validate()│
    │                      ├─Save .docx → Versiones/{id}/vN │
    │                      ├─Create VersionDocumentoOnline   │
    │                      ├─Create Adjunto (tipo=DocOnline) │
    │                      ├─Update DocumentoOnline.estado   │
    │                      └──→ {"error":0} ────────────────→│
    │                      │                                │
    ├─POST /online/export──→├─OnlyOffice Conversion API─────→│
    │←──PDF blob───────────┤                                │
```

## File Changes

### Backend — Domain

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Domain/Entities/DocumentoOnline.cs` | Create | 1:1 child of Documento. `Id`, `DocumentoId`, `PlantillaRuta`, `ContenidoEstado` (enum), `VersionActual`, `EditadoPor` (FK→Usuario), `FechaEdicion`. Factory: `Crear()`. Methods: `Guardar()`, `Restaurar()`. Navigation: `Documento`, `Versiones`. |
| `api/DocFlow.Domain/Entities/VersionDocumentoOnline.cs` | Create | `Id`, `DocumentoOnlineId`, `VersionNumero`, `ContenidoRuta` (path to .docx), `TamanoBytes`, `CreadoPor` (FK→Usuario), `FechaCreacion`. Factory: `Crear()`. |
| `api/DocFlow.Domain/Enums/ContenidoEstado.cs` | Create | `Borrador`, `Guardado`, `Firmado` |
| `api/DocFlow.Domain/Interfaces/IPlantillaResolver.cs` | Create | `string? Resolve(TipoFormato formato)` — returns relative path or null |
| `api/DocFlow.Domain/Interfaces/IDocumentoOnlineRepository.cs` | Create | `GetByIdAsync`, `GetByDocumentoIdAsync`, `GetVersionsAsync`, `SaveAsync`, `AddVersionAsync` |
| `api/DocFlow.Domain/Entities/Documento.cs` | Modify | Add `DocumentoOnline? DocumentoOnline` navigation property and `TieneDocumentoOnline` computed indicator |

### Backend — Infrastructure

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Infrastructure/Data/Configurations/DocumentoOnlineConfiguration.cs` | Create | `documentos_online` table, snake_case, `docflow` schema, FK cascade to `documentos` |
| `api/DocFlow.Infrastructure/Data/Configurations/VersionDocumentoOnlineConfiguration.cs` | Create | `versiones_documento_online` table, FK cascade to `documentos_online` |
| `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` | Modify | Add `DocumentosOnline`, `VersionesDocumentoOnline` DbSets |
| `api/DocFlow.Infrastructure/Services/PlantillaResolver.cs` | Create | Implements `IPlantillaResolver`; reads `TemplateBasePath` from config; maps `TipoFormato` → `{base}/{formato}.docx` |
| `api/DocFlow.Infrastructure/Services/OnlyOfficeDocumentService.cs` | Create | Implements `IOnlyOfficeDocumentService`; calls Document Server Conversion API via `HttpClient` |
| `api/DocFlow.Infrastructure/Services/OnlyOfficeJwtService.cs` | Create | Implements `IOnlyOfficeJwtService`; HMAC-SHA256 sign/validate with shared secret from `OnlyOffice:Secret` |
| `api/DocFlow.Infrastructure/Repositories/DocumentoOnlineRepository.cs` | Create | EF Core repository for DocumentoOnline + versions |
| `api/DocFlow.Infrastructure/Data/Migrations/*_AddDocumentoOnline.cs` | Create | Migration for new tables |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modify | Register `IPlantillaResolver`, `IOnlyOfficeDocumentService`, `IOnlyOfficeJwtService`, `IDocumentoOnlineRepository` |
| `api/DocFlow.Api/appsettings.json` | Modify | Add `OnlyOffice:DocumentServerUrl`, `OnlyOffice:Secret`, `TemplateBasePath` |

### Backend — Application (CQRS)

| Folder | File | Description |
|--------|------|-------------|
| `Documentos/Online/Commands/OpenDocumentoOnline/` | `OpenDocumentoOnlineCommand.cs`, `Validator.cs`, `Handler.cs` | Creates/returns config for editor init |
| `Documentos/Online/Commands/SaveDocumentoOnline/` | `SaveDocumentoOnlineCommand.cs`, `Validator.cs`, `Handler.cs` | Callback handler: validate JWT, save .docx, create version + adjunto |
| `Documentos/Online/Commands/ExportDocumentoOnlinePdf/` | `ExportDocumentoOnlinePdfCommand.cs`, `Validator.cs`, `Handler.cs` | Calls Conversion API, returns PDF bytes |
| `Documentos/Online/Commands/RestoreVersion/` | `RestoreVersionCommand.cs`, `Validator.cs`, `Handler.cs` | Restores .docx from version; admin-only (checked in handler) |
| `Documentos/Online/Queries/GetDocumentoOnlineConfig/` | `GetDocumentoOnlineConfigQuery.cs`, `Handler.cs` | Builds OnlyOffice editor config JSON |
| `Documentos/Online/Queries/GetDocumentoOnlineVersions/` | `GetDocumentoOnlineVersionsQuery.cs`, `Handler.cs` | Version history list |
| `Documentos/Online/Queries/GetDocumentoOnlineFields/` | `GetDocumentoOnlineFieldsQuery.cs`, `Handler.cs` | Dynamic merge fields (fecha, numero, remitente, destinatario) |
| `Documentos/Online/Queries/GetDocumentoOnlineCurrent/` | `GetCurrentDocumentoOnlineQuery.cs`, `Handler.cs` | Current state (estado, versionActual, etc.) |
| `Documentos/Online/DTOs/` | `DocumentoOnlineConfigDto.cs`, `VersionDocumentoOnlineDto.cs`, etc. | DTOs for responses |
| `Documentos/Online/Interfaces/` | `IOnlyOfficeDocumentService.cs`, `IOnlyOfficeJwtService.cs` | Integration interfaces (in Application layer) |

### Backend — API

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Api/Controllers/DocumentoOnlineController.cs` | Create | 6 endpoints (see below) |

### Frontend

| File | Action | Description |
|------|--------|-------------|
| `ui/src/types/documento-online.ts` | Create | `DocumentoOnlineConfig`, `VersionDocumentoOnline`, `CampoDinamico`, `DocumentoOnlineEstado` |
| `ui/src/lib/api/documento-online.ts` | Create | `getDocumentoOnlineConfig`, `getVersionHistory`, `restoreVersion`, `exportPdf`, `getFields` |
| `ui/src/hooks/useDocumentoOnline.ts` | Create | TanStack Query: `useDocumentoOnlineConfig`, `useVersionHistory`, `useExportPdf`, `useRestoreVersion` |
| `ui/src/components/organisms/DocumentEditor.tsx` | Create | Wraps `@onlyoffice/document-editor-react`; lazy-loads config; handles load/error states; read-only badge |
| `ui/src/components/molecules/VersionHistoryPanel.tsx` | Create | Version list with restore button (admin-only, confirmation dialog) |
| `ui/src/components/organisms/DocDetailTabs.tsx` | Modify | Add `DocumentoOnlineTab` export; add to `buildDocDetailTabs()` between Adjuntos and Observaciones when `data.tieneDocumentoOnline` |
| `ui/src/pages/DocDetailPage.tsx` | Modify | Pass `tieneDocumentoOnline` from API; TabPanel uses conditional visible tabs |
| `ui/src/components/organisms/TabPanel.tsx` | Modify | Add optional `visible?: boolean` to `Tab` interface; filter invisible tabs from render |

## Endpoints

| Method | Route | Auth | Returns |
|--------|-------|------|---------|
| `GET` | `/api/documentos/{id}/online/config` | Required | OnlyOffice init config JSON |
| `POST` | `/api/documentos/{id}/online/callback` | JWT (OnlyOffice) | `{"error":0}` or `{"error":1}` |
| `GET` | `/api/documentos/{id}/online/versions` | Required | `VersionDocumentoOnlineDto[]` |
| `POST` | `/api/documentos/{id}/online/versions/{version}/restore` | Admin | 200 / 403 |
| `POST` | `/api/documentos/{id}/online/export` | Required | PDF `application/pdf` |
| `GET` | `/api/documentos/{id}/online/fields` | Required | `CampoDinamicoDto[]` |

## Interfaces / Contracts

```csharp
// Domain interface — resolved by infrastructure
public interface IPlantillaResolver
{
    string? Resolve(TipoFormato formato);
}

// Application interfaces — OnlyOffice integration
public interface IOnlyOfficeJwtService
{
    string CreateToken(Dictionary<string, object> payload);
    bool ValidateToken(string token);
}

public interface IOnlyOfficeDocumentService
{
    Task<byte[]> ConvertToPdfAsync(byte[] docxBytes, CancellationToken ct);
}
```

## Testing Strategy

| Layer | What | Approach |
|-------|------|----------|
| Domain unit | `DocumentoOnline.Crear()`, `Guardar()`, `Restaurar()` state machine; `IPlantillaResolver` mock | xUnit + Moq |
| Application unit | Command/Query handlers with mocked repos + services | xUnit + Moq |
| Application unit | Validators (file size cap 50MB, required fields) | FluentValidation test helpers |
| Infrastructure integration | `PlantillaResolver` resolving from test filesystem | xUnit + temp directory |
| Infrastructure integration | `OnlyOfficeJwtService` sign/validate round-trip | xUnit |
| API integration | Controller endpoints with WebApplicationFactory | WebApplicationFactory |
| Frontend unit | `DocumentEditor` load/error states; `VersionHistoryPanel` render | Vitest + Testing Library |
| Frontend integration | `useDocumentoOnline` hook with mocked API | Vitest + renderHook |

## Migration

Additive: two new tables (`documentos_online`, `versiones_documento_online`). No data migration. Rollback via `dotnet ef database update <previous>`. No existing data affected.

## Open Questions

- [ ] Developer Edition license cost — contact OnlyOffice sales for pricing
- [ ] Document Server Docker container RAM allocation (min 4GB) — confirm infra capacity
- [ ] `Adjunto` entity currently lacks `TipoAdjunto` field — add via same migration or separate? Check if field exists
