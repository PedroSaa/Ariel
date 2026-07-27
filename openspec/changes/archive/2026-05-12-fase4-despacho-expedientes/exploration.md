# Exploration Report: Fase 4 — Despacho y Expedientes

**Date:** 2026-05-12
**Change:** `fase4-despacho-expedientes`
**Modules:** 4 (Expedientes), 7 (Despacho y Derivación), 8 (Archivadores y Carpetas)

---

## 1. What Exists for Despacho (Módulo 7)

### 1.1 Bandeja Controller & Commands — COMPLETE

| Component | Location | Status |
|-----------|----------|--------|
| `BandejaController.cs` | `api/DocFlow.Api/Controllers/` | ✅ 7 endpoints: Recibir, Derivar, Reenviar, Devolver, Archivar, Anular, Destacar |
| `DerivarDocumentoCommand` | `api/DocFlow.Application/Bandeja/Commands/` | ✅ + Validator + Handler |
| `RecibirDocumentoCommand` | same | ✅ + Validator + Handler |
| `ReenviarDocumentoCommand` | same | ✅ + Validator + Handler |
| `DevolverDocumentoCommand` | same | ✅ + Validator + Handler |
| `ArchivarDocumentoCommand` | same | ✅ + Validator + Handler |
| `AnularDocumentoCommand` | same | ✅ + Validator + Handler |
| `DestacarDocumentoCommand` | same | ✅ + Validator + Handler |

**Current pattern:** Every command handler:
1. Loads `Documento` via `IBandejaRepository.GetByIdAsync()`
2. Calls a domain method on the entity (e.g., `doc.Derivar(destinatarioId, departamentoId)`)
3. Saves the document (`SaveAsync`)
4. Records a `Movimiento` entity (`AddMovimientoAsync`)

### 1.2 Documento Domain Entity — Dispatch Methods

`Documento.cs` has working state machine methods:
- `Derivar(destinatarioId, departamentoId?)` — validates state Pendiente/Recibido
- `Recibir()` — validates state Pendiente
- `Reenviar(destinatarioId, departamentoId?)` — validates Recibido/EnProceso
- `Archivar()` — any state → Archivado
- `Anular()` — blocks Firmado/Despachado/Cerrado/Archivado
- `Despachar()` — validates Firmado → Despachado (method exists but no command/endpoint)
- `Firmar()` — validates Recibido/EnProceso → Firmado
- `IniciarProceso()` — validates Recibido → EnProceso

### 1.3 Movimiento Entity — Tracking

`Movimiento.cs` records every action:
- `DocumentoId`, `UsuarioId`, `Accion` (string), `Observacion?`, `DestinatarioId?`, `FechaMovimiento`
- Created via `Movimiento.Crear()` factory with all fields
- Stored in `movimientos` table with EF config
- Used in `DocumentoDetalleDto` as "Historial"

### 1.4 Bandeja Repository

`IBandejaRepository` / `BandejaRepository`:
- `GetBandejaAsync()` — filtered inbox with pagination
- `GetByIdAsync()` — single doc lookup
- `GetDetalleAsync()` — full doc with .Includes for Movimientos, Tareas, Adjuntos, Referencias, Observaciones
- `SaveAsync()` / `AddMovimientoAsync()`

### 1.5 Frontend Dispatch

| Component | Status |
|-----------|--------|
| `ActionBar.tsx` | ✅ 7 actions with RBAC filtering |
| `InboxPage.tsx` | ✅ Full derivar/reenviar modal with UserSearchSelect + observación |
| `bandeja.ts` (API client) | ✅ `getBandeja()`, `getDocumentoDetalle()`, `ejecutarAccion()` |
| `bandeja.ts` (types) | ✅ Complete types: AccionBandeja, DerivarPayload, DocumentoDetalle, etc. |

---

## 2. What's Missing from Despacho (Módulo 7)

### 2.1 Despacho Final (Enviar a Oficina de Partes → Despachar)
- `Despachar()` method exists on `Documento` entity but **no command, no endpoint**
- No concept of "Oficina de Partes" as a routing step
- No distinction between "despacho interno" and "despacho exterior"

### 2.2 Derivaciones Paralelas (Múltiples destinos simultáneos)
- Current `Documento.Derivar()` sets a **single** `DestinatarioId`
- No support for `List<Guid>` destinatarios
- No model for tracking parallel derivations

### 2.3 9 Flujos Especializados (specs Module 7)
| # | Flujo | Roles | Status |
|---|-------|-------|--------|
| 1 | Decreto Sección 1 y 2 Pagos | Revisor → Aprobador → Firmante | ❌ |
| 2 | Decreto Subsidios | Revisor → Aprobador → Firmante | ❌ |
| 3 | Pago Facturas | Solicitante → Aprobador → Tesorería | ❌ |
| 4 | Decretos Personal | RRHH → Director → Firmante | ❌ |
| 5 | Visación Bases Licitación | Comité → Fiscal → Firmante | ❌ |
| 6 | Transparencia Activa | Responsable → Publicador | ❌ |
| 7 | Transparencia Pasiva/SAI | Receptor → Analista → Respuesta | ❌ |
| 8 | Tramitación Libre | Configurable | ❌ |
| 9 | Oficios DocDigital | Usuario → Oficina de Partes → Despacho | ❌ |

**None implemented.** These require:
- Workflow definition entity/structure
- Aprobación secuencial (approval chain)
- Role-based step transitions
- Integration with individual modules (Facturas, RRHH, DocDigital)

### 2.4 Workflow de Aprobación
- No approval chain model
- No sequential approvers
- No rejection/revision feedback loop

### 2.5 Plazos de Derivación / Alertas
- No due dates on derivations
- No SLA tracking
- No notification system for overdue items

### 2.6 Derivación con Observación
- ✅ Already supported via `DerivarDocumentoCommand.Observacion` field

---

## 3. What Exists for Expedientes (Módulo 4)

### 3.1 Domain Entities — NONE IMPLEMENTED

The Fase 0 spec (`openspec/specs/domain-entities-phase0/spec.md`) defines:
- `Expediente` entity (REQ-02-01) — nombre, descripcion, estado (Pendiente/EnProceso/Cerrado), CreadoPor FK
- `Hito` entity (REQ-02-02) — nombre, descripcion, FK to Expediente, Completado flag

**Neither entity is implemented.** No `.cs` files exist for them.

Also missing (from specs.md Module 4):
- **Bitácora:** fecha, usuario, acción, detalle
- **Historial de cambios:** fecha, usuario, acción, campo, valorAnterior, valorNuevo
- **Tareas de expediente:** The existing `Tarea` entity is document-linked only (`DocumentoId`), not expediente-linked
- **Referencias entre expedientes:** Current `Referencia` entity links documentos only

### 3.2 Application Layer — NONE
- No `Application/Expedientes/` directory
- No commands, queries, DTOs, or handlers

### 3.3 API Controllers — NONE
- No `ExpedientesController.cs`
- Specs.md defines endpoints: `GET/POST /api/expedientes`, `GET/PUT /{id}`, `GET/POST /{id}/documentos`, `GET /{id}/bitacora`, `GET /{id}/historial`

### 3.4 Infrastructure — NONE
- No EF Core configurations for Expediente or Hito tables
- No migration includes these entities
- `DocFlowDbContext` has no `DbSet<Expediente>` or `DbSet<Hito>`
- No repository interfaces/implementations

### 3.5 Frontend — NONE
- Sidebar has "Expedientes" link (route `/expedientes`) but **route not registered** in `routes/index.tsx`
- No `ExpedientesPage.tsx` (listed in AGENTS.md but file doesn't exist)
- No API client (`lib/api/expedientes.ts`)
- No types (`types/expediente.ts`)
- No `ExpedienteDetalle` component

---

## 4. What Exists for Archivadores (Módulo 8)

### 4.1 Domain Entities — NONE IMPLEMENTED

Fase 0 spec defines:
- `Archivador` entity (REQ-02-05) — anio, mes, caja, descripcion, estado (Archivado/Activo/EnPrestamo)
- `Prestamo` entity (REQ-02-06) — archivadorId FK, usuarioId FK, fechaPrestamo, fechaDevolucion?

**Neither entity is implemented.**

### 4.2 Application Layer — NONE
- No `Application/Archivadores/` directory

### 4.3 API Controllers — NONE
- `ArchivosController.cs` exists but is for **file downloads** (adjunto PDFs), NOT for archivadores
- No `ArchivadoresController.cs`
- Specs defines: `GET/POST /api/archivadores`, `GET/PUT /{id}`, `POST /{id}/prestamo`, `POST /{id}/devolucion`

### 4.4 Infrastructure — NONE
- No EF configs, no migration tables, no DbSets, no repositories

### 4.5 Frontend — NONE
- Sidebar has "Archivadores" link (route `/archivadores`) but **route not registered**
- No `ArchiversPage.tsx` (listed in AGENTS.md)
- No API client
- No types

---

## 5. Gap Summary by Task

| Task | Backend Entities | Application | API | Frontend | Overall |
|------|-----------------|-------------|-----|----------|---------|
| 4.1 Derivación/Despacho | ⚠️ Despachar() exists, no Oficina Partes | ⚠️ No DespacharCommand | ⚠️ No endpoint | ✅ ActionBar ready | **60%** |
| 4.2 9 Flujos Especializados | ❌ No workflow entity | ❌ Nothing | ❌ Nothing | ❌ Nothing | **0%** |
| 4.3 Tracking/Trazabilidad | ✅ Movimiento exists | ✅ Historial in detalle | ✅ BandejaController detalle | ✅ DocumentoDetalle | **90%** |
| 4.4 CRUD Expedientes + Tree | ❌ No Expediente entity | ❌ Nothing | ❌ Nothing | ❌ Nothing | **0%** |
| 4.5 Hitos/Tareas/Bitácora/Historial | ❌ No Hito, Bitácora, Historial | ❌ Nothing | ❌ Nothing | ❌ Nothing | **0%** |
| 4.6 CRUD Archivadores + Préstamos | ❌ No Archivador, Prestamo | ❌ Nothing | ❌ Nothing | ❌ Nothing | **0%** |
| 4.7 API Endpoints Completos | — | — | ❌ Controllers missing | — | **0%** |

---

## 6. PR Strategy Recommendation

### Strategy: Layered PRs (bottom-up, blocking → non-blocking)

```
PR1: Domain Entities (Expediente, Hito, Archivador, Prestamo)
├── DocFlow.Domain/Entities/Expediente.cs
├── DocFlow.Domain/Entities/Hito.cs
├── DocFlow.Domain/Entities/Archivador.cs
├── DocFlow.Domain/Entities/Prestamo.cs
├── DocFlow.Domain/Enums/EstadoExpediente.cs
├── DocFlow.Domain/Enums/EstadoArchivador.cs
├── DocFlow.Infrastructure/Data/Configurations/* (4 new)
├── DocFlow.Infrastructure/Data/Migrations/* (1 migration)
└── DocFlow.Domain/Interfaces/IExpedienteRepository.cs
    DocFlow.Domain/Interfaces/IArchivadorRepository.cs
    (mínimo: alta de entidades en DB, sin lógica de negocio compleja)

PR2: Expedientes Application Layer (tasks 4.4 + 4.5)
├── Application/Expedientes/Commands/Create/CrearExpediente
├── Application/Expedientes/Commands/Update/ActualizarExpediente
├── Application/Expedientes/Commands/ChangeState/CambiarEstado
├── Application/Expedientes/Queries/GetExpediente
├── Application/Expedientes/Queries/ListExpedientes
├── Application/Expedientes/Queries/GetDocumentos (tree view)
├── Application/Expedientes/Commands/LinkDocument (vincular/desvincular)
├── Application/Expedientes/Hitos/* (CRUD + completar)
├── Application/Expedientes/Bitacora/* (registro automático en acciones)
├── Application/Expedientes/Historial/* (registro de cambios de campo)
├── DTOs + Validators
└── IExpedienteRepository implementation (BandejaRepository pattern)

PR3: Archivadores Application Layer (task 4.6)
├── Application/Archivadores/Commands/Create/CrearArchivador
├── Application/Archivadores/Commands/Update
├── Application/Archivadores/Queries/GetArchivador
├── Application/Archivadores/Queries/ListArchivadores
├── Application/Archivadores/Commands/Prestamo/RegistrarPrestamo
├── Application/Archivadores/Commands/Devolucion/RegistrarDevolucion
├── DTOs + Validators
└── IArchivadorRepository implementation

PR4: API Controllers (task 4.7)
├── Controllers/ExpedientesController.cs
├── Controllers/ArchivadoresController.cs
├── DI registration (Infrastructure/Application)
└── Swagger/OpenAPI annotations

PR5: Frontend Expedientes (task 4.4 UI half)
├── pages/ExpedientesPage.tsx
├── components/organisms/ExpedienteDetail.tsx
├── TreeView organism (docs in expediente)
├── lib/api/expedientes.ts
├── types/expediente.ts
├── hooks/useExpedientes.ts
└── Route registration

PR6: Frontend Archivadores (task 4.6 UI half)
├── pages/ArchiversPage.tsx
├── lib/api/archivadores.ts
├── types/archivador.ts
├── hooks/useArchivadores.ts
└── Route registration

PR7: Despacho Enhancements (tasks 4.1 + 4.2)
├── Flujos especializados configuration (workflow definitions)
├── DespacharCommand + endpoint
├── Oficina de Partes routing step
├── Derivaciones paralelas (multi-destino)
├── Plazos de derivación (SLA tracking)
└── Frontend: workflow visualization in InboxPage
```

### Rationale:
- **PR1 is blocking** — no expediente/archivador work can start without domain entities and DB tables
- **PR2-3 can be developed in parallel** (different bounded contexts)
- **PR4 depends on PR2-3** (controllers need application handlers)
- **PR5-6 can start after PR4** or in parallel with mock APIs
- **PR7 is independent** — enhances existing bandeja/despacho, can ship separately
- Each PR maps cleanly to a reviewable work unit (<400 lines ideally)

### Risk: Fase 0 entities never implemented
The Fase 0 spec defines Expediente, Hito, Archivador, Prestamo, Proveedor, Factura, SolicitudOIRS. **Only Proveedor, Factura, and SolicitudOIRS are missing** from implementation. The Fase 4 entities (Expediente, Hito, Archivador, Prestamo) need immediate creation.

---

## 7. Key Technical Decisions Needed

1. **Expediente ↔ Documento relationship:** Many-to-many (a document can be in multiple expedientes)? Or 1:N (a document belongs to one expediente)? The spec says "vincular/desvincular documentos" suggesting M:N with a join table.

2. **Bitácora vs Historial:** Bitácora = high-level actions (crear expediente, cambiar estado, vincular doc). Historial = field-level changes (descripción changed from A to B). Both are similar to Movimiento but at expediente level, not documento level.

3. **Tareas de expediente:** Current `Tarea` entity is document-scoped (`DocumentoId`). Expediente tasks need either:
   - A new `TareaExpediente` entity, OR
   - A polymorphic `Tarea` with nullable `DocumentoId` and `ExpedienteId`

4. **Flujos especializados:** These are essentially named workflow templates. Should they be:
   - Hardcoded enum/config (simpler, but rigid)
   - Stored in DB as `WorkflowDefinition` → `WorkflowStep` entities (flexible, more complex)

5. **Tree view of documents:** How to model hierarchy? Nested folders/hitos with documents at leaves? Flat list with parent references?
