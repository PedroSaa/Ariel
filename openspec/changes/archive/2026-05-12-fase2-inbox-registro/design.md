# Design: Fase 2 — Inbox y Registro (Backend + Frontend)

## Technical Approach

2 PRs. PR1: expand `Documento.cs` (~14 fields), `DocumentosController` with 5 CRUD endpoints, CQRS handlers + per-flow validators, EF migration. PR2: `RegisterDocPage` with flow-type stepper, `DocumentForm` (RHF+Zod discriminated union), API layer. Flow type derived from `TipoFormato` — no redundant column. `ParaDestinatarios` stored as JSON column with EF value converter.

---

## Architecture Decisions

### Decision 1: Flow Type Derivation

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Add `FlowType` column | Denormalized, needs sync with formato | ❌ Rejected |
| Derive from `TipoFormato` (REC/PAR→LLEGAN, MEM/DES/CIR/INF→CIRCULAN, OFI/RES/ORD/CAR→SALEN) | No redundant data, helper method needed | ✅ **Chosen** |

**Rationale**: The flow is 100% derivable from the formato enum. A separate column would need sync logic and adds no querying value — LINQ can filter by formato set. Factory methods use a `FlowType` parameter for validation only.

### Decision 2: ParaDestinatarios Storage

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Relational table `DocumentoDestinatario` | Normalized, but heavy for simple internal routing | ❌ Rejected |
| JSON column `string` + EF value converter | Simple, app-level serialization | ✅ **Chosen** |

**Rationale**: CIRCULAN recipients are internal GUIDs only — no need for a full entity. JSON column keeps the schema flat. EF Core 9 value converter handles serialize/deserialize transparently.

### Decision 3: Attachment Upload Strategy

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Inline multipart/form-data on POST | Complex controller, but single request | ✅ **Chosen** (spec requirement) |
| Separate POST `/api/documentos/{id}/adjuntos` | Cleaner, but 2-step flow for user | ❌ Rejected |

**Rationale**: Spec REQ-10 explicitly requires multipart/form-data with metadata + files in one request. The controller parses a `metadata` JSON part and `files` binary parts. Max 10 files, 10MB each. Files stored via existing `LocalFileStorageService`.

### Decision 4: Repository Strategy

**Choice**: Reuse `IBandejaRepository` for reads (GetByIdAsync, GetDetalleAsync already exist). New `IDocumentoRepository` for writes (AddAsync, UpdateAsync, DeleteAsync, ListAsync).

**Rationale**: `BandejaRepository` already has `GetByIdAsync`, `SaveAsync`. Rather than overloading it with list/filter concerns, a new `DocumentoRepository` handles document-specific CRUD while `BandejaRepository` remains the inbox query path. Both use the same `DocFlowDbContext`.

### Decision 5: Auto-Numeración Strategy

**Choice**: Application-level counter per año+formato with retry on collision. Store `UltimoNumero` in a config table or use the max correlativo per year + formato as seed.

**Alternatives considered**: DB sequence per year (heavy to maintain).

**Rationale**: PostgreSQL serial/sequence is tied to a column — we need per-{año,formato} numbering (e.g., OFI-2026-0001, RES-2026-0001). An app-level approach with retry is simpler and matches the existing `Correlativo` auto-increment pattern.

---

## Data Flow

### PR1 — Backend Data Flow

```
HTTP Request
    │
    ▼
DocumentosController
    │ CreateDocument(CrearDocumentoCommand)
    │ UpdateDocument(ActualizarDocumentoCommand)
    │ GetDocument(GetDocumentoQuery)
    │ ListDocuments(ListDocumentosQuery)
    │ DeleteDocument(EliminarDocumentoCommand)
    ▼
MediatR → Command/Query Handler
    │       → FluentValidation (per flow)
    ▼
IDocumentoRepository / IBandejaRepository
    │
    ▼
DocFlowDbContext → PostgreSQL
```

### PR2 — Frontend Data Flow

```
RegisterDocPage
    │ flow selection → query param ?flujo=
    ▼
FormTemplate (layout)
    ├── Stepper (Tipo → Datos → Adjuntos/Refs)
    │       └── step count changes per flow
    └── DocumentForm (RHF + Zod)
            │
            ├── LLEGAN section: CargoRemitente, InstitucionOrigen, NroDocumentoOrigen, CheckDigit, Folios, Urgente, Reservado
            ├── CIRCULAN section: ParaDestinatarios, DeArea, Folios
            └── SALEN section: DestinatarioExterno, CargoDestinatario, InstitucionDestino, ViaEnvio, Folios
                │
                ▼
            POST /api/documentos (multipart/form-data)
                │
                ▼
            redirect → /inbox
```

---

## File Changes

### PR1 — Backend (6 create, 3 modify)

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Domain/Entities/Documento.cs` | Modify | +14 fields, +3 factory methods (CrearLlegan, CrearCirculan, CrearSalida), existing Crear() untouched |
| `api/DocFlow.Domain/Enums/TipoDocumentoEnum.cs` | Create | Enum: Interno, Externo, Reservado |
| `api/DocFlow.Domain/Enums/FlowType.cs` | Create | Enum: LLEGAN, CIRCULAN, SALEN (command-level, not persisted) |
| `api/DocFlow.Domain/Interfaces/IDocumentoRepository.cs` | Create | Interface: AddAsync, UpdateAsync, DeleteAsync, ListAsync, GetByIdAsync, GetCorrelativoAsync |
| `api/DocFlow.Infrastructure/Data/Configurations/DocumentoConfiguration.cs` | Modify | +14 column mappings, JSON converter for ParaDestinatarios |
| `api/DocFlow.Infrastructure/Repositories/DocumentoRepository.cs` | Create | EF Core implementation |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modify | +AddScoped<IDocumentoRepository, DocumentoRepository> |
| `api/DocFlow.Application/Documentos/Commands/CrearDocumento/` | Create | CrearDocumentoCommand + Handler + 3 Validators (LleganValidator, CirculanValidator, SalenValidator) |
| `api/DocFlow.Application/Documentos/Commands/ActualizarDocumento/` | Create | ActualizarDocumentoCommand + Handler + Validator |
| `api/DocFlow.Application/Documentos/Commands/EliminarDocumento/` | Create | EliminarDocumentoCommand + Handler + Validator |
| `api/DocFlow.Application/Documentos/Queries/GetDocumento/` | Create | GetDocumentoQuery + Handler + DTO |
| `api/DocFlow.Application/Documentos/Queries/ListDocumentos/` | Create | ListDocumentosQuery + Handler + Validator + DTO |
| `api/DocFlow.Application/Documentos/DTOs/` | Create | CrearDocumentoRequest, DocumentoResponse, DocumentoListResponse |
| `api/DocFlow.Api/Controllers/DocumentosController.cs` | Create | 5 endpoints: POST, GET (list), GET {id}, PUT {id}, DELETE {id} |
| `api/DocFlow.Infrastructure/Data/Migrations/` | Create | New migration for Documento expansion |

### PR2 — Frontend (6 create, 1 modify)

| File | Action | Description |
|------|--------|-------------|
| `ui/src/types/documento.ts` | Create | TypeScript types for CrearDocumentoRequest, DocumentoResponse, FlowType, etc. |
| `ui/src/lib/api/documentos.ts` | Create | API functions: createDocumento, getDocumentos, getDocumento, updateDocumento, deleteDocumento |
| `ui/src/hooks/useDocumento.ts` | Create | TanStack Query mutations for document CRUD |
| `ui/src/components/organisms/Stepper.tsx` | Create | Stepper organism with configurable steps per flow type |
| `ui/src/components/templates/FormTemplate.tsx` | Create | Form layout template composing Stepper + DocumentForm sections |
| `ui/src/components/organisms/DocumentForm.tsx` | Create | RHF + Zod form with discriminated schema per flow |
| `ui/src/pages/RegisterDocPage.tsx` | Create | Entry point: flow selection → FormTemplate → submit → redirect |
| `ui/src/routes/index.tsx` | Modify | Add `/documentos/nuevo` route with lazy loading |

---

## Interfaces / Contracts

### Domain: FlowType (command-level, not persisted)

```csharp
public enum FlowType { LLEGAN, CIRCULAN, SALEN }
```

### Domain: Documento Entity — New Factory Methods

```csharp
// LLEGAN: Pendiente, EsExterno=true
public static Documento CrearLlegan(Guid id, int correlativo, string numero,
    DateOnly fechaDocumento, TipoFormato formato, string remitente,
    string materia, Guid creadoPor,
    string? cargoRemitente, string? institucionOrigen,
    string? nroDocumentoOrigen, string? checkDigit,
    int? folios, bool urgente, bool reservado,
    Guid? departamentoOriginadorId = null)

// CIRCULAN: Borrador, EsExterno=false
public static Documento CrearCirculan(Guid id, int correlativo, string numero,
    DateOnly fechaDocumento, TipoFormato formato, string materia,
    Guid creadoPor, List<Guid> paraDestinatarios, string deArea,
    int? folios)

// SALEN: Borrador, EsExterno=true
public static Documento CrearSalida(Guid id, int correlativo, string numero,
    DateOnly fechaDocumento, TipoFormato formato, string materia,
    Guid creadorPor, string destinatarioExterno, string? cargoDestinatario,
    string? institucionDestino, string viaEnvio,
    int? folios, bool urgente, bool reservado)
```

### API: CreateDocumentEndpoint

```csharp
// POST /api/documentos
// Content-Type: multipart/form-data
// Parts:
//   metadata: JSON with CrearDocumentoRequest
//   files: (multiple, optional) binary file parts

// On success: 201 Created, Location: /api/documentos/{id}
// On validation error: 400 with validation errors
```

### API: ListDocuments Endpoint

```csharp
// GET /api/documentos
// Query params: formato, estado, fechaDesde, fechaHasta, materia,
//               flowType (LLEGAN/CIRCULAN/SALEN), pagina (1), tamanoPagina (50)
// Returns: 200 with paginated DocumentoListResponse
```

### Frontend: DocumentForm Zod Schema (Discriminated Union)

```typescript
// Base fields: formato, materia, folios, urgente, reservado
// LLEGAN: remitente, cargoRemitente, institucionOrigen, nroDocumentoOrigen, checkDigit
// CIRCULAN: paraDestinatarios (Guid[]), deArea
// SALEN: destinatarioExterno, cargoDestinatario, institucionDestino, viaEnvio
```

---

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Unit — Domain | 3 factory methods produce correct initialState + EsExterno | xUnit + constructor assertions |
| Unit — Application | Each validator rejects invalid per-flow data, accepts valid | xUnit + FluentValidation test helper |
| Unit — Application | Handler throws KeyNotFoundException for missing doc | xUnit + Moq repository mock |
| Integration | DocumentosController POST returns 201 with Location header | WebApplicationFactory |
| Integration | GET nonexistent returns 404 | WebApplicationFactory |
| Integration | List flow filter returns correct subset | WebApplicationFactory + seeded data |
| Integration | PUT partial update leaves unchanged fields intact | WebApplicationFactory |
| Integration | DELETE sets EstaEliminado=true, list excludes it | WebApplicationFactory |
| Unit — Frontend | DocumentForm Zod schema rejects invalid per flow | Vitest + Zod safeParse |
| Component — Frontend | Stepper renders correct step count per flow | Vitest + Testing Library |
| E2E | Full flow: select flow → fill form → submit → redirect /inbox | Playwright (future) |

---

## Migration / Rollout

**PR #1 only**: New EF migration adds ~14 columns — all nullable. Existing Bandeja queries unaffected. Run `dotnet ef migrations add AddDocumentoFlowFields` then `dotnet ef database update`.

**Rollback PR #1**: `dotnet ef migrations remove` + `git revert`.

**PR #2**: No data impact — pure UI. Rollback: `git revert`.

---

## Open Questions

- [ ] Auto-numeración por año+formato: usar tabla `SecuenciasDocumento` en DB con rowversion para optimistic concurrency vs. aplicación-level con bloqueo?
- [ ] ¿El controlador multipart debe parsear el JSON manualmente o usar un custom model binder?
- [ ] CargoRemitente e InstitucionOrigen ¿se heredan de Remitente o son campos adicionales que complementan?
