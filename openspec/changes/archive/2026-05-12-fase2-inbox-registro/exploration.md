# Exploration: Fase 2 — Inbox y Registro (Módulos 1 y 2)

> **Change**: `fase2-inbox-registro`
> **Date**: 2026-05-12
> **Explored by**: SDD Explore agent

---

## Executive Summary

**Inbox (Tasks 2.1, 2.2, 2.3):** ✅ YA IMPLEMENTADO al 100% en backend y frontend. No requiere trabajo nuevo.

**Registro (Tasks 2.4, 2.5, 2.6, 2.7):** ❌ COMPLETAMENTE AUSENTE. No existe `DocumentosController.cs`, no existe `Application/Documentos/`, no existe `RegisterDocPage`, no existe `lib/api/documentos.ts`. Es TODO por construir.

---

## 1. Current State — What Exists

### 1.1 BACKEND — Bandeja (Inbox) ✅ COMPLETE

| Component | Ruta | Estado |
|-----------|------|--------|
| `BandejaController.cs` | `api/DocFlow.Api/Controllers/BandejaController.cs` | ✅ 8 endpoints: GET, detalle, recibir, derivar, reenviar, devolver, archivar, anular, destacar |
| `GetBandejaQuery` + Handler | `Application/Bandeja/Queries/GetBandeja/` | ✅ Con filtros: fecha, búsqueda, formato, número, correlativo, materia, destinoInterno, paginación |
| `GetDocumentoDetalleQuery` + Handler | `Application/Bandeja/Queries/GetDocumentoDetalle/` | ✅ Con adjuntos, tareas, historial, observaciones, referencias |
| Commands (7) | `Application/Bandeja/Commands/` | ✅ Recibir, Derivar, Reenviar, Devolver, Archivar, Anular, Destacar |
| DTOs | `Application/Bandeja/DTOs/` | ✅ BandejaItemDto, DocumentoDetalleDto, PaginatedBandejaResponse |
| `IBandejaRepository` | `Domain/Interfaces/IBandejaRepository.cs` | ✅ Full interface |
| `BandejaRepository` | `Infrastructure/Repositories/BandejaRepository.cs` | ✅ Full implementation with EF Core |
| `Documento.cs` entity | `Domain/Entities/Documento.cs` | ✅ With state machine: Recibir, Derivar, Firmar, Archivar, Anular, etc. |
| `Movimiento.cs` | `Domain/Entities/Movimiento.cs` | ✅ Audit trail |
| `DocumentoConfiguration` | `Infrastructure/Data/Configurations/DocumentoConfiguration.cs` | ✅ Fluent API, soft delete, indices |
| Enums | `Domain/Enums/` | ✅ EstadoDocumento (8 estados), TipoFormato (10 formatos), SubBandeja (5 tipos) |

**Key detail**: `BandejaRepository.GetBandejaAsync` applies sub-bandeja filtering but currently only filters by `usuarioId` for ALL sub-bandejas. The sub-bandeja enum exists but actual filtering by origin (DocDigital, Email, Facturas, OC) is NOT implemented in the repository — every sub-bandeja returns the same documents for that user. The `SubBandeja` parameter is received but not used to apply origin-specific filters.

### 1.2 FRONTEND — Inbox ✅ COMPLETE

| Component | Ruta | Estado |
|-----------|------|--------|
| `InboxPage.tsx` | `ui/src/pages/InboxPage.tsx` | ✅ Page with modals for derivar/confirm, row expansion for detalle |
| `InboxTemplate.tsx` | `ui/src/components/templates/InboxTemplate.tsx` | ✅ Layout: InboxPanel + FilterPanel + ActionBar + DataGrid + Pagination |
| `InboxPanel.tsx` | `ui/src/components/organisms/InboxPanel.tsx` | ✅ 5 sub-bandeja tabs |
| `FilterPanel.tsx` | `ui/src/components/organisms/FilterPanel.tsx` | ✅ Basic + expandable filters |
| `ActionBar.tsx` | `ui/src/components/organisms/ActionBar.tsx` | ✅ 7 actions with role-based RBAC |
| `DataGrid.tsx` | `ui/src/components/organisms/DataGrid.tsx` | ✅ Generic, selects, expand, loading skeleton |
| `useBandeja.ts` | `ui/src/hooks/useBandeja.ts` | ✅ TanStack Query + mutation + sessionStorage prefs |
| `lib/api/bandeja.ts` | `ui/src/lib/api/bandeja.ts` | ✅ API + mock data |
| `types/bandeja.ts` | `ui/src/types/bandeja.ts` | ✅ All types: BandejaItem, Filtros, Indicadores, AccionBandeja, DerivarPayload, DocumentoDetalle |
| Routes | `ui/src/routes/index.tsx` | ✅ `/inbox` configured with ProtectedRoute + Lazy loading |

### 1.3 DEPENDENCIES (Fase 0 + Fase 1) ✅ READY

- Auth: AuthContext, ProtectedRoute, http.ts with JWT interceptors, refresh token rotation ✅
- UI atoms: Button, Input, Select, Badge, Spinner, Datepicker, etc. ✅
- UI molecules: SearchBar, FormField, Pagination, BadgeGroup, AlertToast, DropdownMenu, etc. ✅
- Templates: AppLayout, AuthLayout, ProtectedRoute ✅
- Test infra: Vitest + Testing Library config ✅

---

## 2. Gaps — What's Missing

### 2.1 BACKEND — Documentos Registration (Tasks 2.4, 2.5, 2.6, 2.7) ❌

#### CRITICAL — Entirely missing:

| What | Path | Impact |
|------|------|--------|
| `DocumentosController.cs` | `api/DocFlow.Api/Controllers/` | ❌ No existe. Necesita endpoints: POST, GET (list), GET {id}, PUT, DELETE |
| `Application/Documentos/` | carpeta completa | ❌ No existe. Necesita Commands (Crear, Actualizar, Eliminar) + Queries (List, Get) |
| `IDocumentoRepository` | `Domain/Interfaces/` | ❌ No existe. O se reusa IBandejaRepository (tiene GetByIdAsync, SaveAsync) |
| DTOs de creación/respuesta | `Application/Documentos/DTOs/` | ❌ No existen |
| Validadores por flujo | `Application/Documentos/Validators/` | ❌ LLEGAN vs CIRCULAN vs SALEN tienen reglas distintas |
| Flujos de numeración auto | — | ❌ CIRCULAN/SALEN necesitan auto-generar número correlativo por año+formato |

#### Entity gaps — Documento.cs needs expansion:

The `Documento` entity has the core fields but is **missing** several fields required by the API spec:

| Campo faltante | Especificado en spec | Prioridad |
|----------------|---------------------|-----------|
| `DestinatarioExterno` | SALEN obligatorio | 🔴 HIGH |
| `FechaVencimiento` | Opcional | 🟡 MEDIUM |
| `CategoriaId` | Opcional | 🟡 MEDIUM |
| `SubcategoriaId` | Opcional | 🟡 MEDIUM |
| `Clasificacion` | Opcional | 🟡 MEDIUM |
| `Cite` / `CodigoCite` | Opcional | 🟡 MEDIUM |
| `DepartamentoOriginadorId` | Requerido en POST | 🟡 MEDIUM |
| `MedioEnvio` | Opcional | 🟢 LOW |
| `ContactoNombre`, `ContactoRut`, `ContactoResponsable` | Opcional | 🟢 LOW |

#### Factory method gaps:

`Documento.Crear()` actualmente:
- Siempre setea `Estado = Pendiente` y `EsExterno = true`
- No acepta flujo, no maneja CIRCULAN (→ Borrador) ni SALEN (→ Borrador)
- No recibe `departamentoOriginadorId`, `categoriaId`, etc.

### 2.2 FRONTEND — Registration Forms (Tasks 2.4, 2.5, 2.6) ❌

| What | Path | Impact |
|------|------|--------|
| `RegisterDocPage.tsx` | `ui/src/pages/RegisterDocPage.tsx` | ❌ No existe. Ruta `/documentos/nuevo` será el entry point |
| `FormTemplate.tsx` | `ui/src/components/templates/FormTemplate.tsx` | ❌ No existe (listado en AGENTS.md pero no implementado) |
| `DocumentForm.tsx` | `ui/src/components/organisms/DocumentForm.tsx` | ❌ No existe. Formulario dinámico según flujo |
| `Stepper.tsx` | `ui/src/components/organisms/Stepper.tsx` | ❌ No existe (listado en AGENTS.md pero no implementado) |
| `lib/api/documentos.ts` | `ui/src/lib/api/documentos.ts` | ❌ No existe. Necesita funciones createDocumento, getDocumentos, etc. |
| `types/documento.ts` | `ui/src/types/documento.ts` | ❌ No existe. Tipos para creación/respuesta de documento |
| `hooks/useDocumento.ts` | `ui/src/hooks/` | ❌ No existe. Hook para mutations de documento |
| Ruta `/documentos/nuevo` | `ui/src/routes/index.tsx` | ❌ No configurada |

---

## 3. Approaches

### Approach A: Build Everything (Recommended)

Create the entire registration feature — backend + frontend — as a single cohesive change.

**Backend:**
1. Expand `Documento.cs` entity with missing fields
2. Create `CrearDocumentoCommand` + Handler (with FluentValidation per flow)
3. Create `ActualizarDocumentoCommand` + Handler
4. Create `EliminarDocumentoCommand` + Handler
5. Create `ListDocumentosQuery` + Handler (GET /api/documentos with filters)
6. Create DTOs: `CrearDocumentoRequest`, `DocumentoResponse`, `DocumentoListResponse`
7. Create `DocumentosController.cs` with 5 endpoints
8. Create `IDocumentoRepository` (or expand `IBandejaRepository`)
9. Create `DocumentoRepository` (or expand `BandejaRepository`)
10. Add migration for new fields
11. Add `DataSeeder` entries for testing

**Frontend:**
1. Create `types/documento.ts`
2. Create `lib/api/documentos.ts`
3. Create `hooks/useDocumento.ts` (or similar)
4. Create `Stepper.tsx` organism
5. Create `FormTemplate.tsx` template
6. Create `DocumentForm.tsx` organism (dynamic by flow)
7. Create `RegisterDocPage.tsx`
8. Add route `/documentos/nuevo` with query param `?flujo=`
9. Add navigation from InboxPage ("Ir a Registro")

**Pros:**
- Single coherent feature
- All validations and flows in one pass
- No stale code left behind

**Cons:**
- Large change — likely exceeds 400-line PR budget
- Entity changes (migration) affect existing data

**Effort**: High (~600-800 lines backend, ~500-700 lines frontend)

### Approach B: Split into 2 PRs

PR #1: Backend (entity expansion + DocumentosController + CQRS) — task 2.7
PR #2: Frontend (pages + forms + API integration) — tasks 2.4-2.6

**Pros:**
- Each PR under 400 lines
- Backend can be tested independently (Swagger)
- Frontend can use mock data initially

**Cons:**
- Two review cycles
- Need a dummy backend or wait for PR #1 merge

**Effort**: PR #1 Medium, PR #2 Medium

---

## 4. Recommendation

**Approach B (Split into 2 PRs)** — dado el volumen total estimado (~1100-1500 líneas), es la opción más segura para proteger la capacidad de revisión.

Sin embargo, el Inbox (tasks 2.1-2.3) está **completamente implementado** — esos PRs no son necesarios. El trabajo real es solo Registro (2.4-2.7).

### Delivery Strategy

| PR | Scope | Lines (est.) | Dependencies |
|----|-------|-------------|--------------|
| PR #1 | Backend: Expand entity + DocumentosController + CQRS + migration | ~600-800 | Fase 0 entities + Fase 1 auth |
| PR #2 | Frontend: RegisterDocPage + FormTemplate + Stepper + DocumentForm + API integration | ~500-700 | PR #1 (for real API types), can start with mock data |

### Prerequisite Tasks Before Implementation

1. Expand `Documento.cs` entity with: `DestinatarioExterno`, `FechaVencimiento`, `CategoriaId`, `SubcategoriaId`, `Clasificacion`, `Cite`, `DepartamentoOriginadorId`, `MedioEnvio`, `ContactoNombre`, `ContactoRut`, `ContactoResponsable`
2. Modify `Documento.Crear()` factory to handle 3 flows (LLEGAN → Pendiente, CIRCULAN → Borrador/EsExterno=false, SALEN → Borrador)
3. Update `DocumentoConfiguration.cs` for new columns
4. Create EF Migration

---

## 5. Risks

| Risk | Probability | Impact | Mitigation |
|------|------------|--------|------------|
| Entity changes break existing Bandeja queries | Low | High | Add fields as nullable, use shadow properties; BandejaRepository doesn't select new fields |
| Auto-número correlativo por año+formato no trivial | Medium | Medium | Use database sequence per year or application-level counter with retry |
| CIRCULAN/SALEN state machine differs from current Documento entity | Medium | Medium | Add `CrearInterno()`, `CrearSalida()` factory methods or pass flow parameter to `Crear()` |
| Frontend form is complex (3 flows, dynamic fields) | Medium | Medium | Use RHF + Zod with discriminated union schemas per flow |
| PR budget exceeded | High | Medium | Split as recommended (PR #1 backend, PR #2 frontend) |

---

## 6. Ready for Proposal

**Yes**. The exploration is complete. The orchestrator should proceed to `sdd-propose` with the split-PR strategy.

Key message to convey:
> Inbox (2.1-2.3) está 100% implementado — no requiere trabajo. Registro (2.4-2.7) está 100% por construir: backend entity expansion + DocumentosController + CQRS + frontend RegisterDocPage + forms. Se recomienda dividir en 2 PRs (~600-800 líneas backend, ~500-700 frontend).

---

## Files Referenced

### Backend
- `api/DocFlow.Api/Controllers/BandejaController.cs` — ✅ exists
- `api/DocFlow.Application/Bandeja/Queries/GetBandeja/` — ✅ exists
- `api/DocFlow.Application/Bandeja/Commands/*.cs` — ✅ 7 commands exist
- `api/DocFlow.Application/Bandeja/DTOs/` — ✅ exists
- `api/DocFlow.Domain/Entities/Documento.cs` — ✅ exists (needs expansion)
- `api/DocFlow.Domain/Entities/Movimiento.cs` — ✅ exists
- `api/DocFlow.Domain/Enums/EstadoDocumento.cs` — ✅ exists
- `api/DocFlow.Domain/Enums/TipoFormato.cs` — ✅ exists
- `api/DocFlow.Domain/Enums/SubBandeja.cs` — ✅ exists
- `api/DocFlow.Domain/Interfaces/IBandejaRepository.cs` — ✅ exists
- `api/DocFlow.Infrastructure/Repositories/BandejaRepository.cs` — ✅ exists
- `api/DocFlow.Infrastructure/Data/Configurations/DocumentoConfiguration.cs` — ✅ exists
- `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` — ✅ exists

### Frontend
- `ui/src/pages/InboxPage.tsx` — ✅ exists
- `ui/src/components/templates/InboxTemplate.tsx` — ✅ exists
- `ui/src/components/organisms/InboxPanel.tsx` — ✅ exists
- `ui/src/components/organisms/FilterPanel.tsx` — ✅ exists
- `ui/src/components/organisms/ActionBar.tsx` — ✅ exists
- `ui/src/components/organisms/DataGrid.tsx` — ✅ exists
- `ui/src/hooks/useBandeja.ts` — ✅ exists
- `ui/src/lib/api/bandeja.ts` — ✅ exists
- `ui/src/types/bandeja.ts` — ✅ exists
- `ui/src/routes/index.tsx` — ✅ exists (with /inbox route)

### Specs
- `specs.md` — Módulos 1 y 2 specs
- `api/specs.md` — API specs detalladas
- `ui/specs.md` — UI specs detalladas
