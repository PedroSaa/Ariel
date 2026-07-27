# Tasks: Módulo 10 — Proveedores

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~1,200 |
| 400-line budget risk | Medium |
| Chained PRs recommended | Yes |
| Suggested split | PR1 → PR2 → PR3 → PR4 → PR5 |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: Medium

### Suggested Work Units

| Unit | Goal | PR | Base |
|------|------|----|------|
| 1 | Domain layer (VO, entity, interfaces, enums, tests) | PR 1 | feature/fase7-proveedores |
| 2 | Infrastructure (EF config, repo, stub service, DI) | PR 2 | PR 1 branch |
| 3 | Application (CQRS, validators, DTOs, tests) — ~460 lines, slightly over budget | PR 3 | PR 2 branch |
| 4 | API controller (7 endpoints, integration tests) | PR 4 | PR 3 branch |
| 5 | Frontend (types, API, hooks, page, route, tests) | PR 5 | PR 4 branch |

## Phase 1: Domain (PR1)

- [x] 1.1 Create `api/DocFlow.Domain/Enums/EstadoProveedor.cs` — Activo, Inactivo
- [x] 1.2 Create `api/DocFlow.Domain/ValueObjects/Rut.cs` — record with Numero (int), DigitoVerificador (string). Static `Create(raw)` validates modulo-11, strips dots, uppercases K. Throws on invalid. `Formatted` property.
- [x] 1.3 Create `api/DocFlow.Domain/Entities/Proveedor.cs` — Id, Rut (VO), Nombre, Giro, Direccion, Telefono, Email, Contacto, Estado, CreadoEn. Private ctor. `Crear()` factory sets Estado=Activo, CreadoEn=UtcNow. `Activar()`/`Desactivar()` methods.
- [x] 1.4 Create `api/DocFlow.Domain/Interfaces/IProveedorRepository.cs` — AddAsync, GetByIdAsync, GetListAsync(search, page, pageSize, incluirInactivos), UpdateAsync, ExistsByRutAsync
- [x] 1.5 Create `api/DocFlow.Domain/Interfaces/IChileProveedorService.cs` — `Task<ChileProveedorResult?> ConsultarPorRutAsync(string rut)` + ChileProveedorResult record (RazonSocial, Giro, Direccion)
- [x] 1.6 Write `tests/DocFlow.Domain.Tests/ValueObjects/RutTests.cs` — 12+ parametrized modulo-11 cases (valid, K-digit, 0-digit, invalid checksum, format variants)
- [x] 1.7 Write `tests/DocFlow.Domain.Tests/Entities/ProveedorTests.cs` — Crear factory, Activar/Desactivar idempotency

## Phase 2: Infrastructure (PR2)

- [x] 2.1 Create `api/DocFlow.Infrastructure/Data/Configurations/ProveedorConfiguration.cs` — table `proveedores`, snake_case columns, Rut owned entity (numero + digito), unique RUT index, Estado string conversion, max lengths
- [x] 2.2 Modify `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` — add `DbSet<Proveedor> Proveedores`
- [x] 2.3 Create `api/DocFlow.Infrastructure/Repositories/ProveedorRepository.cs` — EF search via `.Contains()` on Nombre, Rut.Numero, Giro. Paginated. Conditional incluirInactivos.
- [x] 2.4 Create `api/DocFlow.Infrastructure/Services/ChileProveedorService.cs` — stub returns null. `IHttpClientFactory` field reserved for future HTTP impl.
- [x] 2.5 Modify `api/DocFlow.Infrastructure/DependencyInjection.cs` — register IProveedorRepository (scoped) and IChileProveedorService (scoped)
- [x] 2.6 Generate EF Core migration

## Phase 3: Application (PR3)

- [x] 3.1 Create `api/DocFlow.Application/Proveedores/Commands/CrearProveedor/CrearProveedorCommand.cs` — record + FluentValidator (Rut format, required fields) + handler (Rut.Create, optional ChileProveedor lookup, repo.AddAsync, map to DTO)
- [x] 3.2 Create `api/DocFlow.Application/Proveedores/Commands/ActualizarProveedor/ActualizarProveedorCommand.cs` — validator rejects RUT changes (PRV-03 immutability). Handler reads entity, updates mutable fields, saves.
- [x] 3.3 Create `api/DocFlow.Application/Proveedores/Commands/ActivarProveedor/ActivarProveedorCommand.cs` — idempotent: get entity, Activar(), save
- [x] 3.4 Create `api/DocFlow.Application/Proveedores/Commands/DesactivarProveedor/DesactivarProveedorCommand.cs` — idempotent: get entity, Desactivar(), save
- [x] 3.5 Create `api/DocFlow.Application/Proveedores/Queries/ListProveedores/ListProveedoresQuery.cs` — validator (page>=1, pageSize 1-100) + handler with search, pagination, incluirInactivos
- [x] 3.6 Create `api/DocFlow.Application/Proveedores/Queries/GetProveedor/GetProveedorQuery.cs` — handler throws NotFoundException if missing
- [x] 3.7 Create `api/DocFlow.Application/Proveedores/Queries/VerificarChileProveedor/VerificarChileProveedorQuery.cs` — calls IChileProveedorService, maps to result DTO (encontrado, datos, advertencia)
- [x] 3.8 Create `api/DocFlow.Application/Proveedores/DTOs/ProveedorDto.cs` — full detail
- [x] 3.9 Create `api/DocFlow.Application/Proveedores/DTOs/ProveedorListItemDto.cs` — summary (id, rut, nombre, giro, estado)
- [x] 3.10 Create `api/DocFlow.Application/Proveedores/DTOs/ChileProveedorResultDto.cs` — encontrado, razonSocial?, giro?, direccion?, advertencia?
- [x] 3.11 Write unit tests for validators and handlers — xUnit + Moq, one class per command/query

## Phase 4: API (PR4)

- [x] 4.1 Create `api/DocFlow.Api/Controllers/ProveedoresController.cs` — `[Authorize]`, inject IMediator:
  - `POST /api/proveedores` → CrearProveedorCommand → 201 (PRV-02)
  - `PUT /api/proveedores/{id}` → ActualizarProveedorCommand → 200/400/404 (PRV-03)
  - `PUT /api/proveedores/{id}/activar` → ActivarProveedorCommand → 200/404 (PRV-04)
  - `PUT /api/proveedores/{id}/desactivar` → DesactivarProveedorCommand → 200/404 (PRV-04b)
  - `GET /api/proveedores` → ListProveedoresQuery → 200 (PRV-05/PRV-07)
  - `GET /api/proveedores/{id}` → GetProveedorQuery → 200/404 (PRV-06)
  - `POST /api/proveedores/verificar` → VerificarChileProveedorQuery → 200 (CP-01)
- [x] 4.2 Write integration tests for all endpoints — 15 tests with mocked MediatR (xUnit + Moq + FluentAssertions), verify 201/200/400/404/409, pagination edge cases

## Phase 5: Frontend (PR5) ✅ COMPLETE

- [x] 5.1 Create `ui/src/types/proveedor.ts` — TS interfaces matching backend DTOs
- [x] 5.2 Create `ui/src/lib/api/proveedores.ts` — 7 API functions (list, get, create, update, activate, deactivate, verify) via Axios http
- [x] 5.3 Create `ui/src/hooks/useProveedores.ts` — TanStack Query hooks: useProveedoresList (paginated), useProveedor, mutations with query invalidation
- [x] 5.4 Create `ui/src/pages/ProveedoresPage.tsx` — DataGrid with search, pagination, incluirInactivos toggle, create/edit modal (plain state, matching ArchiversPage pattern), activate/deactivate, ChileProveedor check button
- [x] 5.5 Modify `ui/src/routes/index.tsx` — add `/proveedores` lazy route under ProtectedRoute + AppLayout
- [x] 5.6 Write frontend tests — Vitest + Testing Library: render, modal open/close, search interaction, ChileProveedor verification (14 tests)
