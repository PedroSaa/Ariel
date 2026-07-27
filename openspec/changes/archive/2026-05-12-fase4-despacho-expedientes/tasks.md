# Tasks: Fase 4 — Expedientes, Archivadores y Despacho Final

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~5100—5500 total (7 PRs, ~730 avg) |
| 400-line budget risk | **High** — PR1 (~1635), PR2 (~1520), PR3 (~720) each exceed |
| Chained PRs recommended | **Yes** |
| Suggested split | PR1→PR2a→PR2b→PR3→PR4→PR5→PR6→PR7 (stacked to main) |
| Delivery strategy | `ask-on-risk` |

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: pending
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Entities + enums + repo interfaces | PR 1a | ~700 lines. Base: main. Tests included. |
| 2 | EF configs + DbContext + migration | PR 1b | ~935 lines. Base: PR 1a. |
| 3 | Expediente CRUD commands/queries | PR 2a | ~800 lines. Base: PR 1b. |
| 4 | Expediente tree/hitos/bitácora/historial | PR 2b | ~720 lines. Base: PR 2a. |
| 5 | Archivadores app layer | PR 3 | ~720 lines. Base: PR 2b. |
| 6 | API controllers + DI registration | PR 4 | ~320 lines. Base: PR 3. |
| 7 | Despacho + SLA + Movimiento.FechaPlazo | PR 5 | ~530 lines. Base: PR 4. |
| 8 | Frontend Expedientes | PR 6 | ~630 lines. Base: PR 5. |
| 9 | Frontend Archivadores | PR 7 | ~390 lines. Base: PR 6 or parallel with PR 6. |

---

## Phase 1: Domain Foundation (PR 1a — Entities + Interfaces)

- [x] T4.1.1 Create `Domain/Enums/EstadoExpediente.cs` (Pendiente, EnProceso, Cerrado, Suspendido)
- [x] T4.1.2 Create `Domain/Enums/EstadoArchivador.cs` (Activo, EnPrestamo, Inactivo)
- [x] T4.1.3 Create `Domain/Enums/TipoHito.cs` (Inicio, Intermedio, Final) — also created `EstadoPrestamo.cs` (Activo, Devuelto, Vencido)
- [x] T4.1.4 Create `Domain/Entities/Expediente.cs` — Id, NumeroExpediente, Titulo, Descripcion, TipoExpediente, Estado, FechaCreacion, FechaCierre, DepartamentoId, ResponsableId, CreadoPor, CreadoEn, ActualizadoEn. Static `Crear()`. Methods: `Cerrar()`, `Suspender()`, `Reanudar()`. Nav: Documentos (M:N), Hitos, Bitacora, Tareas.
- [x] T4.1.5 Create `Domain/Entities/Hito.cs` — Id, ExpedienteId, Titulo, Descripcion, Fecha, TipoHito, Orden, Completado, ParentHitoId. Static `Crear()`. `MarcarCompletado()`, `MarcarPendiente()`. Guard: not already completado/pendiente. Self-referencing ParentHito for tree.
- [x] T4.1.6 Create `Domain/Entities/ExpedienteDocumento.cs` — join entity: ExpedienteId + DocumentoId, composite unique. FechaAgregado, AgregadoPorId. Static `Crear()`. No state transitions.
- [x] T4.1.7 Create `Domain/Entities/BitacoraExpediente.cs` — Id, ExpedienteId, UsuarioId, Fecha, Accion, Detalle, EntidadAfectada, EntidadId. Static `Crear()`. Append-only (no update methods).
- [x] T4.1.8 Create `Domain/Entities/TareaExpediente.cs` — Id, ExpedienteId, Descripcion, AsignadoAId (FK Usuario), FechaVencimiento, Completada (bool), FechaCompletado, CompletadoPorId. Static `Crear()` + `Completar(usuarioId)` + `Reabrir()`. Guard: cannot complete already-completed task.
- [x] T4.1.9 Create `Domain/Entities/Archivador.cs` — Id, Anio, Mes, Caja, Descripcion, EstadoArchivador, CreadoEn, ActualizadoEn. Static `Crear()`. `Prestar()` (Activo→EnPrestamo), `Devolver()` (EnPrestamo→Activo). Guard invalid transitions.
- [x] T4.1.10 Create `Domain/Entities/Prestamo.cs` — Id, ArchivadorId, UsuarioId, FechaPrestamo, FechaDevolucion?, Observacion, EstadoPrestamo. Static `Crear()`. `Devolver()`. Guard: cannot return already-returned loan.
- [x] T4.1.11 Create `Domain/Interfaces/IExpedienteRepository.cs` — GetByIdAsync, GetWithDocumentsAsync, GetWithHitosAsync, GetWithBitacoraAsync, GetTreeAsync, SearchAsync, SaveAsync, GetDocumentoLinkAsync, AddDocumentoAsync, RemoveDocumentoAsync, GetDocumentosAsync, AddHitoAsync, GetHitosAsync, GetHitoByIdAsync, AddBitacoraAsync, GetBitacoraAsync.
- [x] T4.1.12 Create `Domain/Interfaces/IArchivadorRepository.cs` — GetByIdAsync, GetWithPrestamosAsync, SearchAsync, SaveAsync, AddPrestamoAsync, GetPrestamoActivoAsync, GetPrestamosAsync, UpdatePrestamoAsync.
- [ ] T4.1.13 Write domain unit tests (`DocFlow.Domain.Tests`): state transitions (Expediente 4 states, Archivador Prestar/Devolver, TareaExpediente Pendiente→EnProgreso→Completada), factory invariants, invalid transitions throw InvalidOperationException. **Tests: REQ-02-08, REQ-02-09, REQ-02-10.**

## Phase 2: EF Configuration + Migration (PR 1b — Infra)

- [ ] T4.2.1 Create `Infrastructure/Data/Configurations/ExpedienteConfiguration.cs` — snake_case, docflow schema, index on Estado, FK CreadoPor→Usuario (Restrict).
- [ ] T4.2.2 Create `Infrastructure/Data/Configurations/HitoDocumentoConfiguration.cs` — snake_case, composite index (ExpedienteId, ParentId), FK→Expediente (Cascade).
- [ ] T4.2.3 Create `Infrastructure/Data/Configurations/ExpedienteDocumentoConfiguration.cs` — composite PK (ExpedienteId, DocumentoId), unique index.
- [ ] T4.2.4 Create `Infrastructure/Data/Configurations/BitacoraExpedienteConfiguration.cs` — snake_case, index on (ExpedienteId, Fecha), FK→Expediente (Cascade).
- [ ] T4.2.5 Create `Infrastructure/Data/Configurations/TareaExpedienteConfiguration.cs` — FK AsignadoA→Usuario (SetNull), FK→Expediente (Cascade).
- [ ] T4.2.6 Create `Infrastructure/Data/Configurations/ArchivadorConfiguration.cs` — snake_case, index on (Anio, Mes).
- [ ] T4.2.7 Create `Infrastructure/Data/Configurations/PrestamoConfiguration.cs` — FK→Archivador (Cascade), FK→Usuario (Restrict).
- [ ] T4.2.8 Modify `Infrastructure/Data/DocFlowDbContext.cs` — add 7 DbSets: Expedientes, HitoDocumentos, ExpedienteDocumentos, BitacoraExpedientes, TareaExpedientes, Archivadores, Prestamos.
- [ ] T4.2.9 Generate EF migration: `dotnet ef migrations add AddExpedientesArchivadores -p DocFlow.Infrastructure -s DocFlow.Api`. Verify clean apply/rollback. **Test: REQ-03-02.**

## Phase 3: Expedientes Application Layer (PR 2 — Commands + Queries)

- [ ] T4.3.1 Create `Application/Expedientes/Commands/CrearExpediente/` — Command + Validator (Nombre required, max 200) + Handler (static factory, save, record Movimiento "Creación"). Duplicate nombre→ValidationException (409). Returns Guid. **Tests: REQ-03-01.**
- [ ] T4.3.2 Create `Application/Expedientes/Commands/ActualizarExpediente/` — Command + Validator + Handler. Field diff→bitácora entries via EF change tracker. **Tests: REQ-03-04.**
- [ ] T4.3.3 Create `Application/Expedientes/Commands/GestionarDocumentos/AgregarDocumentoCommand` — link via ExpedienteDocumento. Duplicate→409. + RemoverDocumentoCommand — unlink. **Tests: REQ-03-05.**
- [ ] T4.3.4 Create `Application/Expedientes/Commands/GestionarHitos/CrearHitoCommand` — with optional ParentId for tree + MarcarHitoCompletadoCommand — sets FechaCompletado=UtcNow. **Tests: REQ-03-06.**
- [ ] T4.3.5 Create `Application/Expedientes/Commands/GestionarTareas/CrearTareaCommand` + ActualizarEstadoTareaCommand — calls entity state machine. **Tests: REQ-02-08 scenarios.**
- [ ] T4.3.6 Create `Application/Expedientes/Queries/GetExpediente/` — Query + Validator + Handler. Returns ExpedienteDetalleDto with related entities (Includes). NotFound→404. **Tests: REQ-03-02.**
- [ ] T4.3.7 Create `Application/Expedientes/Queries/ListExpedientes/` — paginated search: full-text (Nombre, Descripcion), estado filter, sort by FechaCreacion desc default. **Tests: REQ-03-03.**
- [ ] T4.3.8 Create `Application/Expedientes/Queries/GetExpedienteTree/` — flat query (hitos + documentos via join) → in-memory TreeNodeDto nesting by ParentId. Docs as leaf nodes under their linked hito (or root). **Tests: REQ-03-07.**
- [ ] T4.3.9 Create `Application/Expedientes/Queries/GetBitacora/` — date-range filtered, paginated bitácora. + `Application/Expedientes/Queries/GetHistorial/` — field-level diff from EF PropertyEntry.OriginalValue. **Tests: REQ-03-08.**
- [ ] T4.3.10 Create `Application/Expedientes/DTOs/` — ExpedienteItemDto, ExpedienteDetalleDto, TreeNodeDto, BitacoraItemDto, CambioCampoDto.

## Phase 4: Archivadores Application Layer (PR 3)

- [ ] T4.4.1 Create `Application/Archivadores/Commands/CrearArchivador/` — Command + Validator (Anio, Mes required, Caja max 20) + Handler. Returns Guid. **Tests: REQ-04-01.**
- [ ] T4.4.2 Create `Application/Archivadores/Commands/ActualizarArchivador/` — Command + Validator + Handler.
- [ ] T4.4.3 Create `Application/Archivadores/Commands/RegistrarPrestamo/` — Activo→EnPrestamo, create Prestamo entity. Already lent→409. + RegistrarDevolucion — EnPrestamo→Activo, set FechaDevolucion. No active loan→409. **Tests: REQ-04-02, REQ-04-03.**
- [ ] T4.4.4 Create `Application/Archivadores/Queries/GetArchivador/` — detail with Prestamos history, Vencido flag (active loan >30 days). + `ListArchivadores/` — filter by anio, mes, estado, search. Paginated. **Tests: REQ-04-05.**
- [ ] T4.4.5 Create `Application/Archivadores/DTOs/ArchivadorDto.cs` — ArchiverItemDto, ArchiverDetalleDto, PrestamoDto.

## Phase 5: API Controllers + DI (PR 4)

- [ ] T4.5.1 Create `Api/Controllers/ExpedientesController.cs` — `[Authorize]`, thin MediatR delegation. Endpoints: GET/POST/GET{id}/PUT + sub-resources: POST/DELETE /{id}/documentos, GET/POST /{id}/hitos/{hitoId}, GET/POST/PUT/{tareaId} /{id}/tareas, GET /{id}/bitacora, GET /{id}/historial, GET /{id}/tree.
- [ ] T4.5.2 Create `Api/Controllers/ArchivadoresController.cs` — `[Authorize]`. Endpoints: GET/POST/GET{id}/PUT + POST /{id}/prestamo, POST /{id}/devolucion.
- [ ] T4.5.3 Create `Api/Controllers/DespachoController.cs` — placeholder POST /api/despacho (full impl in PR5).
- [ ] T4.5.4 Create `Infrastructure/Repositories/ExpedienteRepository.cs` + `ArchivadorRepository.cs` — implement IExpedienteRepository, IArchivadorRepository.
- [ ] T4.5.5 Modify `Infrastructure/DependencyInjection.cs` — register IExpedienteRepository→ExpedienteRepository, IArchivadorRepository→ArchivadorRepository.

## Phase 6: Despacho Enhancements (PR 5)

- [ ] T4.6.1 Modify `Domain/Entities/Movimiento.cs` — add `FechaPlazo?` property. Populate in `Crear()` with optional fechaPlazo parameter.
- [ ] T4.6.2 Modify `Infrastructure/Data/Configurations/MovimientoConfiguration.cs` — add `fecha_plazo` column. Generate migration.
- [ ] T4.6.3 Modify `Application/Bandeja/Commands/DerivarDocumentoCommand.cs` — pass fechaPlazo = NOW + plazoDias (default 3 business days) in Movimiento.Crear call.
- [ ] T4.6.4 Create `Application/Despacho/Commands/DespacharDocumento/` — Command + Validator + Handler. Validates Firmado→Despachado (calls entity.Despachar()). Non-Firmado→422. Records Movimiento with observacion. **Tests: REQ-05-01.**
- [ ] T4.6.5 Create `Application/Despacho/Queries/GetAlertasPlazo/` — Query + Handler. Returns AlertaPlazoDto[]: Vencido (fechaPlazo < NOW), PorVencer (<24h from NOW). Excludes Despachado/Archivado docs. **Tests: REQ-05-02.**
- [ ] T4.6.6 Create `Application/Despacho/DTOs/AlertaPlazoDto.cs` — DocumentoId, Numero, Estado, FechaPlazo, TipoAlerta (Vencido|PorVencer), HorasRestantes.
- [ ] T4.6.7 Modify `Api/Controllers/DespachoController.cs` — wire POST /api/despacho + GET /api/despacho/alertas-plazo.

## Phase 7: Frontend Expedientes (PR 6)

- [ ] T4.7.1 Create `ui/src/types/expediente.ts` — ExpedienteItem, ExpedienteDetalle, TreeNode, BitacoraEntry, CambioCampo, request types.
- [ ] T4.7.2 Create `ui/src/lib/api/expedientes.ts` — axios functions: getExpedientes, getExpediente, create, update, getTree, getBitacora, getHistorial, manageDocumentos, manageHitos, manageTareas.
- [ ] T4.7.3 Create `ui/src/hooks/useExpedientes.ts` — TanStack Query: useExpedientesQuery (list with filters), useExpedienteQuery (detail), useTreeQuery, useExpedienteMutations (CRUD).
- [ ] T4.7.4 Create `ui/src/pages/ExpedientesPage.tsx` — DataGrid + search bar + estado chips + pagination. Lazy-loaded. Uses useExpedientes hook. Row click→navigate to detail. **Tests: loading, empty, error, filtered states.**
- [ ] T4.7.5 Create `ui/src/pages/ExpedienteDetailPage.tsx` — Tabs: Información, Documentos (TreeView organism), Hitos, Tareas (kanban-style columns), Bitácora (Timeline organism), Historial (diff table). **Tests: tab switching, tree render, empty states.**
- [ ] T4.7.6 Modify `ui/src/routes/index.tsx` — add `/expedientes` and `/expedientes/:id` lazy routes.

## Phase 8: Frontend Archivadores (PR 7)

- [ ] T4.8.1 Create `ui/src/types/archiver.ts` — ArchiverItem, ArchiverDetalle, PrestamoItem.
- [ ] T4.8.2 Create `ui/src/lib/api/archivers.ts` — axios functions: getArchivers, getArchiver, create, update, prestamo, devolucion.
- [ ] T4.8.3 Create `ui/src/hooks/useArchivers.ts` — TanStack Query: list query, detail query, CRUD + prestamo/devolucion mutations.
- [ ] T4.8.4 Create `ui/src/pages/ArchiversPage.tsx` — DataGrid + filter bar (anio, mes, estado). Row click→detail modal with docs list + loan history timeline. Vencido badge on active loans >30 days. **Tests: filtering, modal open/close, vencido flag.**
- [ ] T4.8.5 Modify `ui/src/routes/index.tsx` — add `/archivadores` lazy route.

## Phase 9: Integration Tests

- [ ] T4.9.1 Write API integration tests (`DocFlow.Api.Tests`): ExpedientesController — create→201, duplicate name→409, get→200 with includes, list→paginated, tree→flat→nested nesting, bitácora→date-filtered.
- [ ] T4.9.2 Write API integration tests: ArchivadoresController — create→201, prestamo→Activo→EnPrestamo (200), double-lend→409, devolucion→EnPrestamo→Activo (200), devolver-no-loan→409.
- [ ] T4.9.3 Write API integration tests: DespachoController — Firmado→Despachado (200), Pendiente→422, alertas-plazo→correct Vencido/PorVencer classification.
- [ ] T4.9.4 Write frontend integration tests: ExpedientesPage (render, search, pagination), ExpedienteDetailPage (tabs, tree, empty tree), ArchiversPage (filter, modal, loan history). Use Vitest + Testing Library.

## Dependencies

```
T4.1.x (Entities) → T4.2.x (EF/Migration) → T4.3.x (Expedientes App) → T4.5.x (Controllers)
                                           → T4.4.x (Archivadores App) → T4.5.x
                                                                    → T4.6.x (Despacho, depends on T4.5.3)
T4.5.x → T4.7.x (Frontend Expedientes, depends on T4.5.1)
T4.5.x → T4.8.x (Frontend Archivadores, depends on T4.5.2)
T4.3.x + T4.4.x + T4.6.x → T4.9.x (Integration tests, after all backend)
```
