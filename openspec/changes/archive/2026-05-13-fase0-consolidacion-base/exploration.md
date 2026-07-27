# Exploration: fase0-consolidacion-base

## Current State

### Backend Domain Entities

**Existing entities (9):**

| Entity | File | State |
|--------|------|-------|
| Documento | `api/DocFlow.Domain/Entities/Documento.cs` | ✅ Functional — full state machine, rich domain model |
| Usuario | `api/DocFlow.Domain/Entities/Usuario.cs` | ✅ Functional — basic fields, password hash, role |
| Departamento | `api/DocFlow.Domain/Entities/Departamento.cs` | ✅ Functional — name, code, active |
| Movimiento | `api/DocFlow.Domain/Entities/Movimiento.cs` | ✅ Functional — action, observation, recipient |
| Adjunto | `api/DocFlow.Domain/Entities/Adjunto.cs` | ✅ Functional — filename, URL, size, bytes |
| Tarea | `api/DocFlow.Domain/Entities/Tarea.cs` | ✅ Functional — description, completed |
| Observacion | `api/DocFlow.Domain/Entities/Observacion.cs` | ✅ Functional — text, user, doc |
| Referencia | `api/DocFlow.Domain/Entities/Referencia.cs` | ✅ Functional — doc ↔ doc reference |
| Contenido | `api/DocFlow.Domain/Entities/Contenido.cs` | ✅ Functional — binary content storage |

**Existing enums (4):**
- `EstadoDocumento` — Pendiente, Recibido, EnProceso, Firmado, Despachado, Archivado, Anulado, Cerrado
- `TipoFormato` — REC, PAR, MEM, DES, CIR, INF, OFI, RES, ORD, CAR
- `RolUsuario` — Administrador, Usuario, Operador, MinistroDeFe, Receptor, Firmante
- `SubBandeja` — Principal, DocDigital, Email, Facturas, OrdenesCompra

**Missing entities (from specs, 20 modules):**

| Entity | Module(s) | Key Fields |
|--------|-----------|------------|
| **Expediente** | #4 Expedientes | nombre, descripción, estado (Pendiente/Proceso/Cerrado), fechaCreación, usuarioCreador |
| **Hito** (Carpeta) | #4 Expedientes | nombre, descripción, fecha, estado, documentos[] |
| **Proveedor** | #10 Proveedores | RUT, Nombre/Razón Social, Giro, Dirección, Teléfono, Email, Contacto, Estado |
| **Factura** (DTE) | #13 Facturas DTE | folio, RUT proveedor, monto, tipo DTE (33/34/56/61/52), estado validación, XML |
| **SolicitudOIRS** | #15 OIRS | código seguimiento, tipo, categoría, solicitante, materia, descripción, estado, plazo |
| **Archivador** | #8 Archivadores | año, mes, caja/kardex, descripción, estado (Archivado/Activo/EnPréstamo) |
| **Prestamo** | #8 Archivadores | documento, usuario prestatario, fecha préstamo, fecha devolución |
| **Marcaje** | #19 Marcaje Tiempo | usuario, tipo (Entrada/Salida/Pausa/Ausencia/HoraExtra), método, GPS, timestamp |
| **Permiso** | #17 RRHH | tipo (Vacaciones/Adm/Matrimonio/etc.), fechas, días, motivo, estado, adjuntos |
| **HoraExtra** | #17 RRHH | fecha, horas, modalidad (compensación/pago), motivo, estado, validación mensual |
| **Licencia** | #17 RRHH | folio, tipo, fechas inicio/término, documento digitalizado, estado |
| **Liquidacion** | #17 RRHH | funcionario, mes, archivo SMC, estado firma, periodo |
| **FirmaTicket** | #18 Firma Electrónica | documento, propósito, estado (Pendente/Enviado/Firmado/Error), JWT claims |
| **Configuracion** | #20 Administración | key-value store para configuración global del sistema |
| **AuditoriaLog** | #20 Administración | usuario, acción, entidad, detalle, timestamp |
| **Noticia** | #16 Portal | título, contenido, imagen, fecha publicación, estado |
| **Evento** | #16 Portal | título, descripción, fecha, ubicación, estado |
| **Encuesta** | #16 Portal | título, preguntas[], activa, fechas |
| **Correspondencia** | #16 Portal | nombre, email, asunto, mensaje, adjuntos, estado |
| **Tramite** | #16 Portal | código, nombre, descripción, requisitos, estado |

**Missing supporting types:**
- `ValueObjects/` directory — empty, needs RUT, Cite, Prioridad, Email
- `DomainEvents/` directory — empty, needs DocumentoCreadoEvent, DocumentoFirmadoEvent
- `Interfaces/` — only IBandejaRepository and ICatalogosRepository exist (need IExpedienteRepository, IProveedorRepository, IFacturaRepository, IOirsRepository, IArchivadorRepository, IMarcajeRepository, IPermisoRepository, etc.)

### EF Core Configuration

**Existing configurations (9):** Match existing entities exactly:
- `UsuarioConfiguration.cs`
- `TareaConfiguration.cs`
- `ReferenciaConfiguration.cs`
- `ObservacionConfiguration.cs`
- `MovimientoConfiguration.cs`
- `DocumentoConfiguration.cs`
- `DepartamentoConfiguration.cs`
- `ContenidoConfiguration.cs`
- `AdjuntoConfiguration.cs`

**DbContext** registers 9 DbSets matching the 9 entities. Uses schema "docflow", snake_case naming, applies configurations from assembly.

**Missing configurations:** One per new entity listed above (~20 new configurations needed).

### Migrations

**Existing:** Single migration `20260511033302_InitialCreate` covering 9 tables:
- departamentos, documentos, usuarios, adjuntos, contenidos, movimientos, observaciones, referencias, tareas
- With proper FKs, indexes (unique email, unique correlativo, unique dept code)

**Next migration:** Will add all new entity tables + update existing ones if needed.

### Frontend Atoms

**Existing atoms (5):**

| Atom | File | State |
|------|------|-------|
| Button | `ui/src/components/atoms/Button.tsx` | ✅ Functional — variants (primary/secondary/ghost/danger), sizes (sm/md/lg), loading state |
| Input | `ui/src/components/atoms/Input.tsx` | ✅ Functional — error state, disabled, forwardRef |
| Select | `ui/src/components/atoms/Select.tsx` | ✅ Functional — options array, placeholder, error state, forwardRef |
| Badge | `ui/src/components/atoms/Badge.tsx` | ✅ Functional — variants (default/success/warning/danger/info/neutral), sizes |
| Spinner | `ui/src/components/atoms/Spinner.tsx` | ✅ Functional — sizes (sm/md/lg), animate-spin |

**Missing atoms (per AGENTS.md structure):**

| Atom | Priority | Notes |
|------|----------|-------|
| **Label** | High | Needed by FormField molecule |
| **Icon** | High | Used across many organisms |
| **Checkbox** | High | Multi-select in DataGrid, forms |
| **Radio** | Medium | Surveys, single-select options |
| **Toggle** | High | Enable/disable settings, MFA toggle, user active/inactive |
| **Tooltip** | Medium | Indicators T/I/A/R/O/F, status info |
| **Avatar** | Medium | User profile in header |
| **Divider** | Low | Section separators |
| **Datepicker** | High | Used in 15+ forms across modules — currently using native `<Input type="date">` as workaround |

**No index.ts barrel file exists** for atoms — needs creation.

### Frontend Molecules

**Existing molecules (6):**

| Molecule | File | State |
|----------|------|-------|
| AlertToast | `ui/src/components/molecules/AlertToast.tsx` | ✅ Functional — types (success/error/info/warning), auto-dismiss |
| BadgeGroup | `ui/src/components/molecules/BadgeGroup.tsx` | ✅ Functional — T/I/A/R/O/F indicators |
| DropdownMenu | `ui/src/components/molecules/DropdownMenu.tsx` | Likely functional |
| FilterChip | `ui/src/components/molecules/FilterChip.tsx` | Likely functional |
| Pagination | `ui/src/components/molecules/Pagination.tsx` | ✅ Functional — page controls |
| UserSearchSelect | `ui/src/components/molecules/UserSearchSelect.tsx` | Likely functional |

**Missing molecules (per specs):**

| Molecule | Priority | Notes |
|----------|----------|-------|
| **FormField** | Critical | Label + Input + Error — used in EVERY form across ALL modules |
| **SearchBar** | High | Full-text search in Inbox, Consulta, Expedientes |
| **FileUploader** | High | Drag & drop in Documento, Expedientes, OIRS, Portal |
| **Breadcrumb** | Medium | Navigation in DocDetail, Expedientes |
| **DataTableCell** | Low | Custom cell rendering |
| **SignaturePad** | Low (deferred) | FirmaGob integration — not Phase 0 |
| **RichTextEditor** | Low (deferred) | Complex, defer to later phase |
| **FilterChip** | ✅ Exists | Already implemented |

### Frontend Organisms

**Existing organisms (7):**

| Organism | File | State |
|----------|------|-------|
| DataGrid | `ui/src/components/organisms/DataGrid.tsx` | ✅ Functional — columns, selection, skeleton, expand, row click |
| FilterPanel | `ui/src/components/organisms/FilterPanel.tsx` | ✅ Functional — basic + expanded filters |
| ActionBar | `ui/src/components/organisms/ActionBar.tsx` | ✅ Functional — role-based actions |
| InboxPanel | `ui/src/components/organisms/InboxPanel.tsx` | Likely functional |
| ModalDialog | `ui/src/components/organisms/ModalDialog.tsx` | ✅ Functional — sizes, ESC close, scroll lock |
| DocumentoDetalle | `ui/src/components/organisms/DocumentoDetalle.tsx` | Likely functional |
| ThemeSwitcher | `ui/src/components/organisms/ThemeSwitcher.tsx` | Likely functional |

**Missing organisms (per specs):**

| Organism | Priority | Notes |
|----------|----------|-------|
| **Header** | Critical | Currently embedded inline in AppLayout — must extract as standalone organism |
| **Sidebar** | Critical | Currently embedded inline in AppLayout — must extract as standalone organism |
| **TabPanel** | High | Used in DocDetail, Expedientes, Facturas, OIRS, RRHH |
| **Stepper** | Medium | Registro documento, Expedientes, firma workflows |
| **Timeline** | Medium | Historial, Bitácora, OIRS seguimiento |
| **TreeView** | Medium | Expedientes carpetas/hitos |
| **DocumentCard** | Low | Card view in bandeja |
| **DocumentForm** | Low (deferred) | Registro module — not Phase 0 core |
| **DrawerPanel** | Medium | Preview adjuntos, quick detail |
| **InboxPanel** | ✅ Exists | Already implemented |

### Frontend Templates / Layouts

**Existing templates (3):**

| Template | File | State |
|----------|------|-------|
| AppLayout | `ui/src/components/templates/AppLayout.tsx` | ⚠️ **Monolithic** — Sidebar + Header are inline, not extracted |
| InboxTemplate | `ui/src/components/templates/InboxTemplate.tsx` | ✅ Functional — full bandeja template |
| ProtectedRoute | `ui/src/components/templates/ProtectedRoute.tsx` | ✅ Functional — auth guard |

**Missing templates:**

| Template | Priority | Notes |
|----------|----------|-------|
| **AuthLayout** | Critical | Login page layout (centered, no sidebar) |
| **PortalLayout** | Low (deferred) | Public citizen portal — not Phase 0 |
| **DocDetailTemplate** | Low (deferred) | Document detail structure |
| **FormTemplate** | Low (deferred) | Form registration structure |

**Key finding:** AppLayout has Header and Sidebar code INLINE — not as separate organism components. Phase 0 task 0.5 requires extracting these into standalone Header and Sidebar organisms, then creating AuthLayout for login.

---

## Affected Areas

### Backend
- `api/DocFlow.Domain/Entities/` — Add ~20 new entity files
- `api/DocFlow.Domain/Enums/` — Add new enums (EstadoExpediente, EstadoFactura, EstadoOIRS, TipoDTE, TipoPermiso, etc.)
- `api/DocFlow.Domain/ValueObjects/` — Create directory + add RUT, Cite, etc.
- `api/DocFlow.Domain/Interfaces/` — Add repository interfaces for new entities
- `api/DocFlow.Infrastructure/Data/Configurations/` — Add ~20 new EF configurations
- `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` — Add new DbSets
- `api/DocFlow.Infrastructure/Data/Migrations/` — New migration for all new tables

### Frontend
- `ui/src/components/atoms/` — Add 9 missing atoms + create index.ts barrel
- `ui/src/components/molecules/` — Add FormField (critical), SearchBar, FileUploader, Breadcrumb
- `ui/src/components/organisms/` — Extract Header + Sidebar from AppLayout, add TabPanel, DrawerPanel
- `ui/src/components/templates/` — Create AuthLayout, refactor AppLayout to use Header + Sidebar organisms

---

## Approaches

### 1. Full Sweep (Recommended)
Complete all 5 tasks in order: entities → configurations → migration → atoms → layouts. Each task depends on the previous one being complete (entities before configs, configs before migration). Atoms and layouts are independent of backend but depend on each other (layouts use organisms, organisms use atoms).

- **Pros:** Single coherent deliverable, clean migration, no partial states
- **Cons:** Large change — may exceed 400-line PR budget
- **Effort:** Medium

### 2. Split Backend + Frontend as Separate PRs
Backend entities/configs/migration in PR #1, frontend atoms/layouts in PR #2.

- **Pros:** Each PR stays under 400 lines, easier to review
- **Cons:** Two separate PRs, need to coordinate
- **Effort:** Medium

### 3. Minimal Viable Entities Only
Only add the entities explicitly named in the task description (Factura, Proveedor, Expediente, Hito, SolicitudOIRS) plus Archivador/Prestamo for completeness. Defer RRHH, Portal, Firma entities to later phases.

- **Pros:** Smaller scope, faster delivery
- **Cons:** Incomplete migration, will need another migration soon
- **Effort:** Low

---

## Recommendation

**Approach 2: Split Backend + Frontend PRs.** The backend work (entities + configs + migration) is logically independent from the frontend work (atoms + layouts). Each PR will be reviewable in under 60 minutes. Within each PR, use chained commits as work units.

For the backend PR, limit entities to those needed for Phase 0 core functionality: Expediente, Hito, Proveedor, Factura, Archivador, Prestamo, SolicitudOIRS. Defer RRHH/Portal/Firma entities to their respective phase implementations.

For the frontend PR, implement all missing atoms (9) + critical molecules (FormField, SearchBar, FileUploader) + extract Header/Sidebar + create AuthLayout + create TabPanel. Defer complex organisms (TreeView, Timeline, Stepper, RichTextEditor) to later phases.

---

## Risks

1. **Migration size:** Adding 7+ new entity tables in one migration could be large. However, EF Core migrations are additive-only, so rollback is clean.
2. **Entity incompleteness:** Existing Tarea entity is simpler than spec (spec has título, asignado, estado, fecha límite, prioridad, nota completación — current only has descripción, completada). May need to update existing entities alongside new ones.
3. **AppLayout refactor risk:** Extracting Header/Sidebar from AppLayout affects the only working layout. Must ensure InboxPage still works after refactor.
4. **No existing tests:** No test infrastructure visible for backend or frontend. Changes are risky without coverage.

---

## Ready for Proposal

**Yes.** The exploration is complete. The orchestrator should tell the user:

1. The scope is well-defined: 5 tasks covering backend entities (7 core new entities), EF configurations, one migration, ~9 missing atoms, and layout extraction/creation.
2. Recommendation is to split into 2 PRs: backend + frontend.
3. Key decision needed: should we update existing entities (e.g., Tarea) to match specs, or defer to later phases?
4. The existing Tarea, Observacion, and Referencia entities are simpler than the full spec requires — this is a known gap.
