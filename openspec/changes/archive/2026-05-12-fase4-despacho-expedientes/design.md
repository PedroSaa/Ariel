# Design: Fase 4 — Expedientes, Archivadores y Despacho Final

## Technical Approach

Greenfield domain layer (entities confirmed absent on disk) + CQRS application layer + thin REST controllers + TanStack Query frontend. All follow existing codebase conventions: `private set` entities with `static Crear()`, FluentValidation inline with MediatR handlers, snake_case EF configs, record DTOs, lazy-loaded React pages with custom hooks.

## Architecture Decisions

| Decision | Choice | Alternatives | Rationale |
|----------|--------|-------------|-----------|
| Expediente↔Documento | M:N via join entity `ExpedienteDocumento` (composite unique) | FK on Documento | Multiple docs can belong to multiple expedientes; join table is the normalized solution |
| Tree view | Flat `ParentId` on `HitoDocumento` | Nested sets / Closure table | Simpler to implement, sufficient for ≤500 nodes; no recursive CTE needed |
| Bitácora | Separate `BitacoraExpediente` entity, append-only, immutable after creation | Event sourcing / JSON column | Matches existing `Movimiento` pattern; simple audit trail with FK to Expediente |
| SLA | Calculated in `AlertaPlazoQueryHandler`: `fechaPlazo < NOW` → Vencido, `<24h` → PorVencer | Hangfire job / SQL Agent | KISS: query-based is sufficient; no background job infrastructure needed |
| TareaExpediente | Separate entity with richer state machine (Pendiente→EnProgreso→Completada) | Reuse Documento.Tarea | Tarea (for Documento) has only bool `Completada`; expediente tasks need explicit lifecycle + assignee FK |
| Hitos | `HitoDocumento` entity with `ParentId` for tree and `Completado` | Separate Hito + Tree tables | Single table handles both flat CRUD and tree via `ParentId`; keeps joins simple |
| Historial | Field-level diff via `IReadOnlyList<CambioCampo>` computed from `PropertyEntry.OriginalValue` in handler | Save full before/after snapshots | Lightweight; no extra table; derived from EF change tracker |

## Data Flow

```
React Page → useExpedientes (TanStack Query) → api/expedientes → Controller → MediatR
                                                                         │
  Handler ──→ IExpedienteRepository ──→ DocFlowDbContext ──→ PostgreSQL/SQL Server
       └──→ Movimiento/Bitacora entity (audit trail)
```

Tree view flow:
```
GET /api/expedientes/{id}/tree
  → ListExpedienteTreeQueryHandler
    → repo.GetHitosAsync(expedienteId)
    → repo.GetDocumentosAsync(expedienteId) via ExpedienteDocumento join
    → handler builds TreeNodeDto list client-side from flat results (ParentId-based nesting)
```

## File Changes — 7 PRs

### PR1: Domain Entities + EF Configs + Migration
| File | Action | Description |
|------|--------|-------------|
| `Domain/Entities/Expediente.cs` | Create | Id, Nombre, Descripcion, FechaCreacion, EstadoExpediente, CreadoPor, CreadoEn, ActualizadoEn. Factory: `Crear()`. State transitions: `Cerrar()`, `Archivar()`, `Reabrir()` |
| `Domain/Entities/HitoDocumento.cs` | Create | Id, ExpedienteId, ParentId?, Nombre, Completado, FechaCompletado, Orden. Static `Crear()`. Method: `MarcarCompletado()` |
| `Domain/Entities/ExpedienteDocumento.cs` | Create | Join entity: ExpedienteId, DocumentoId. Composite unique index. Static `Crear()` |
| `Domain/Entities/BitacoraExpediente.cs` | Create | Id, ExpedienteId, UsuarioId, Fecha, Accion, Detalle. Append-only. Static `Crear()` |
| `Domain/Entities/TareaExpediente.cs` | Create | Id, ExpedienteId, Titulo, Descripcion, AsignadoA (FK Usuario), Estado (enum: Pendiente/EnProgreso/Completada), FechaLimite, Prioridad. Factory + state machine |
| `Domain/Entities/Archivador.cs` | Create | Id, Anio, Mes, Caja, Descripcion, EstadoArchivador (Activo/EnPrestamo/Inactivo), CreadoEn. Factory: `Crear()`. Method: `Prestar()`, `Devolver()` |
| `Domain/Entities/Prestamo.cs` | Create | Id, ArchivadorId, UsuarioId, FechaPrestamo, FechaDevolucion?, Observacion. Static `Crear()` |
| `Domain/Enums/EstadoExpediente.cs` | Create | Pendiente, EnProceso, Cerrado, Archivado |
| `Domain/Enums/EstadoArchivador.cs` | Create | Activo, EnPrestamo, Inactivo |
| `Domain/Enums/EstadoTareaExpediente.cs` | Create | Pendiente, EnProgreso, Completada |
| `Domain/Interfaces/IExpedienteRepository.cs` | Create | CRUD + tree + bitacora + historial methods |
| `Domain/Interfaces/IArchivadorRepository.cs` | Create | CRUD + prestamo/devolucion methods |
| `Infrastructure/Data/Configurations/ExpedienteConfiguration.cs` | Create | snake_case, HasDefaultSchema("docflow") |
| `Infrastructure/Data/Configurations/HitoDocumentoConfiguration.cs` | Create | Index on ExpedienteId + ParentId |
| `Infrastructure/Data/Configurations/ExpedienteDocumentoConfiguration.cs` | Create | Composite PK (ExpedienteId, DocumentoId) |
| `Infrastructure/Data/Configurations/BitacoraExpedienteConfiguration.cs` | Create | Index on ExpedienteId, Fecha |
| `Infrastructure/Data/Configurations/TareaExpedienteConfiguration.cs` | Create | FK to Usuario (AsignadoA) |
| `Infrastructure/Data/Configurations/ArchivadorConfiguration.cs` | Create | Index on Anio, Mes |
| `Infrastructure/Data/Configurations/PrestamoConfiguration.cs` | Create | FK to Archivador, Usuario |
| `Infrastructure/Data/DocFlowDbContext.cs` | Modify | Add 7 DbSets: Expedientes, HitoDocumentos, ExpedienteDocumentos, BitacoraExpedientes, TareaExpedientes, Archivadores, Prestamos |
| `Infrastructure/Data/Migrations/` | Auto | EF migration generated from above |

### PR2: Expedientes Application Layer
| File | Action | Description |
|------|--------|-------------|
| `Application/Expedientes/Commands/CrearExpediente/CrearExpedienteCommand.cs` | Create | Record + Validator + Handler. Returns `Guid`. Creates Expediente via static factory, saves, records Movimiento. Duplicate nombre→ValidationException |
| `Application/Expedientes/Commands/ActualizarExpediente/` | Create | Similar pattern. Field changes logged to bitácora via diff |
| `Application/Expedientes/Commands/GestionarDocumentos/` | Create | AgregarDocumentoCommand + RemoverDocumentoCommand. M:N join operations |
| `Application/Expedientes/Commands/GestionarHitos/` | Create | CrearHitoCommand (with parentId for tree), MarcarHitoCompletadoCommand |
| `Application/Expedientes/Commands/GestionarTareas/` | Create | CrearTareaCommand, ActualizarEstadoTareaCommand |
| `Application/Expedientes/Queries/GetExpediente/` | Create | Query + Handler + Validator (separate files). Returns ExpedienteDetalleDto with related data |
| `Application/Expedientes/Queries/ListExpedientes/` | Create | Paginated search with estado filter, full-text search, sort |
| `Application/Expedientes/Queries/GetExpedienteTree/` | Create | Flat query → in-memory tree build via ParentId |
| `Application/Expedientes/Queries/GetBitacora/` | Create | Date-range filtered, paginated bitácora entries |
| `Application/Expedientes/Queries/GetHistorial/` | Create | Returns `IReadOnlyList<CambioCampoDto>` computed in handler |
| `Application/Expedientes/DTOs/ExpedienteDto.cs` | Create | ExpedienteItemDto, ExpedienteDetalleDto, ExpedienteCreateRequest, TreeNodeDto, BitacoraItemDto, CambioCampoDto |

### PR3: Archivadores Application Layer
| File | Action | Description |
|------|--------|-------------|
| `Application/Archivadores/Commands/CrearArchivador/` | Create | Command + Validator + Handler. Returns Guid |
| `Application/Archivadores/Commands/ActualizarArchivador/` | Create | Update with field validation |
| `Application/Archivadores/Commands/RegistrarPrestamo/` | Create | State transition Activo→EnPrestamo. Reject if already lent→409 |
| `Application/Archivadores/Commands/RegistrarDevolucion/` | Create | EnPrestamo→Activo, set FechaDevolucion. Reject if not lent→409 |
| `Application/Archivadores/Queries/GetArchivador/` | Create | Detail with loan history |
| `Application/Archivadores/Queries/ListArchivadores/` | Create | Filter: anio, mes, estado, descripcion; paginated |
| `Application/Archivadores/DTOs/ArchivadorDto.cs` | Create | ArchiverItemDto, ArchiverDetalleDto, PrestamoDto, Vencido flag |

### PR4: API Controllers
| File | Action | Description |
|------|--------|-------------|
| `Api/Controllers/ExpedientesController.cs` | Create | Full CRUD endpoints + sub-resources for documentos, hitos, tareas, bitácora, historial, tree. `[Authorize]`. Thin MediatR delegation |
| `Api/Controllers/ArchivadoresController.cs` | Create | CRUD + prestamo/devolucion endpoints |
| `Api/Controllers/DespachoController.cs` | Create | POST /api/despacho (placeholder — full impl in PR5) |
| `Infrastructure/DependencyInjection.cs` | Modify | Register `IExpedienteRepository`, `IArchivadorRepository` |

### PR5: Despacho Enhancements
| File | Action | Description |
|------|--------|-------------|
| `Application/Despacho/Commands/DespacharDocumento/` | Create | Command + Validator + Handler. Validates Firmado→Despachado. Non-Firmado→422. Records Movimiento with observacion |
| `Application/Despacho/Queries/GetAlertasPlazo/` | Create | Query + Handler. Returns `AlertaPlazoDto[]`: Vencido (fechaPlazo < NOW), PorVencer (<24h from NOW). Excludes Despachado/Archivado |
| `Application/Despacho/DTOs/AlertaPlazoDto.cs` | Create | DocumentoId, Numero, Estado, FechaPlazo, TipoAlerta (Vencido|PorVencer), HorasRestantes |
| `Application/Bandeja/Commands/DerivarDocumentoCommand.cs` | Modify | Add `fechaPlazo = NOW + plazoDias` (default 3) in Movimiento.Crear call |
| `Domain/Entities/Movimiento.cs` | Modify | Add `FechaPlazo?` property + populate in `Crear()` |
| `Infrastructure/Data/Configurations/MovimientoConfiguration.cs` | Modify | Add `fecha_plazo` column |
| `Infrastructure/Data/Migrations/` | Auto | New migration for Movimiento.FechaPlazo column |
| `Api/Controllers/DespachoController.cs` | Modify | Wire POST /api/despacho + GET /api/despacho/alertas-plazo |

### PR6: Frontend Expedientes
| File | Action | Description |
|------|--------|-------------|
| `ui/src/pages/ExpedientesPage.tsx` | Create | DataGrid + search bar + estado chips + pagination. Lazy-loaded. Uses `useExpedientes` hook |
| `ui/src/pages/ExpedienteDetailPage.tsx` | Create | Tabs: Información, Documentos (TreeView organism), Hitos, Tareas (kanban-style), Bitácora (Timeline organism), Historial (table) |
| `ui/src/hooks/useExpedientes.ts` | Create | TanStack Query: `useQuery` for list/detail/tree, `useMutation` for CRUD |
| `ui/src/types/expediente.ts` | Create | ExpedienteItem, ExpedienteDetalle, TreeNode, BitacoraEntry, etc. |
| `ui/src/lib/api/expedientes.ts` | Create | Axios functions: getExpedientes, getExpediente, createExpediente, updateExpediente, getTree, getBitacora, getHistorial |
| `ui/src/routes/index.tsx` | Modify | Add `/expedientes` and `/expedientes/:id` routes (lazy) |

### PR7: Frontend Archivadores
| File | Action | Description |
|------|--------|-------------|
| `ui/src/pages/ArchiversPage.tsx` | Create | DataGrid + filter bar (anio, mes, estado). Row click→detail modal with docs + loan history. Lazy-loaded |
| `ui/src/hooks/useArchivers.ts` | Create | TanStack Query: list/detail mutations for CRUD + prestamo/devolucion |
| `ui/src/types/archiver.ts` | Create | ArchiverItem, ArchiverDetalle, PrestamoItem |
| `ui/src/lib/api/archivers.ts` | Create | Axios functions |
| `ui/src/routes/index.tsx` | Modify | Add `/archivadores` route (lazy) |
| `ui/src/components/organisms/ModalDialog.tsx` | None | Reuse existing organism for préstamo modal |
| `ui/src/components/organisms/DataGrid.tsx` | None | Reuse existing organism |

## Interfaces / Contracts

```csharp
// PR1 — Domain interfaces (key methods only)
public interface IExpedienteRepository
{
    Task<Expediente?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<(IReadOnlyList<Expediente> Items, int Total)> SearchAsync(
        string? busqueda, string? estado, int pagina, int tamanoPagina, CancellationToken ct);
    Task SaveAsync(Expediente expediente, CancellationToken ct);
    Task<IReadOnlyList<HitoDocumento>> GetHitosAsync(Guid expedienteId, CancellationToken ct);
    Task<IReadOnlyList<Documento>> GetDocumentosAsync(Guid expedienteId, CancellationToken ct);
    Task AddBitacoraAsync(BitacoraExpediente entrada, CancellationToken ct);
    Task<IReadOnlyList<BitacoraExpediente>> GetBitacoraAsync(Guid expedienteId, DateTime? desde, DateTime? hasta, CancellationToken ct);
}
```

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Domain Unit | State machines (Expediente, Archivador, TareaExpediente), factory invariants | xUnit: `[Fact]` per transition. Test invalid transitions throw `InvalidOperationException` |
| Application Unit | Validators reject bad input, handlers call repo correctly | xUnit + Moq: mock repo, verify `SaveAsync` called, verify Movimiento created |
| API Integration | Controllers return correct status codes, Swagger docs correct | WebApplicationFactory + InMemory EF |
| Frontend Unit | Pages render loading/data/error states | Vitest + Testing Library: mock TanStack hooks |
| Frontend Integration | DataGrid filters, pagination, tab switching, modal open/close | Testing Library: render page, interact |

## Migration / Rollout

- No data migration required (greenfield tables)
- EF Migration generated via `dotnet ef migrations add AddExpedientesArchivadores`
- Rollback: `dotnet ef database update <previous-migration>`
- No feature flags needed; new endpoints are additive

## Open Questions

- None — all decisions captured above
