# Design: Módulo 10 — Proveedores

## Technical Approach

CQRS + MediatR + FluentValidation, same in-file command/validator/handler pattern as Reportes. Rut value object enforces modulo-11 at construction (invalid RUT cannot exist in memory). ChileProveedor via `IChileProveedorService` with stub (dev) / HTTP (prod), DI-swappable, non-blocking. 5 PRs: Domain → Infrastructure → Application → API → Frontend.

## Architecture Decisions

| Decision | Choice | Rejected | Rationale |
|----------|--------|----------|-----------|
| Rut validation layer | Domain VO (Rut record with static `Create()`) | FluentValidation-only in Application | Spec requires "MUST reject invalid checksums" — domain-level enforcement prevents any layer from creating invalid RUT. Modulo-11 is Chilean legal requirement, not API concern. |
| ChileProveedor interface location | `Domain.Interfaces.IChileProveedorService` returning `ChileProveedorResult?` | Application layer interface | Spec CP-02 explicitly requires interface at Domain. Stub/HTTP are infrastructure concerns, but contract lives in Domain per Clean Architecture. |
| Verification timing | Dedicated `POST /api/proveedores/verificar` (+ creation auto-check) | Only during POST creation or frontend-only lookup | Spec CP-01 requires auto-fill "at form time" BEFORE submission. Backend verification endpoint allows frontend pre-validation; server also runs verification during creation if `verificarChileProveedor=true` in request. |
| Search implementation | EF Core `Where(r => r.Nombre.ToLower().Contains(search) \|\| r.Rut.Numero.ToString().Contains(search) \|\| r.Giro.ToLower().Contains(search))` | Full-text index / SQL `LIKE` | Case-insensitive partial match per spec PRV-07. EF LINQ keeps queries portable across PostgreSQL/SQL Server. No RUT dots to normalize since stored as Rut VO components. |
| Historial projection | Deferred — open question | N/A | Proposal lists historial as in-scope but no Documento→Proveedor FK exists yet, and Factura/OC modules are not built. Implement as GET endpoint later when schema supports joins. |

## Data Flow

```
Frontend (ProveedoresPage)
  │
  ├─ Search form → GET /api/proveedores?search=&page=&pageSize= → ListQuery → ProveedorRepository.GetListAsync() → EF Core
  │
  ├─ Create form → POST /api/proveedores → CrearProveedorCommand → Rut.Create() validation → ProveedorRepository.AddAsync() → DB
  │                    │
  │                    └─ (optional) ChileProveedorService.ConsultarPorRutAsync(rut) → external API or stub → auto-fill or warning
  │
  ├─ Verification → POST /api/proveedores/verificar {rut} → VerificarChileProveedorQuery → service lookup → ChileProveedorResultDto
  │
  └─ Toggle → PUT /api/proveedores/{id}/activar|desactivar → Activar/DesactivarCommand → Proveedor.Activar()/Desactivar() → Save
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Domain/Enums/EstadoProveedor.cs` | Create | Activo, Inactivo |
| `api/DocFlow.Domain/ValueObjects/Rut.cs` | Create | Rut record: Numero (int), DigitoVerificador (string). Static `Create(raw)` validates modulo-11, strips dots, uppercases K. Throws on invalid. |
| `api/DocFlow.Domain/Entities/Proveedor.cs` | Create | Id, Rut (VO), Nombre, Giro, Direccion, Telefono, Email, Contacto, Estado, CreadoEn. Factory `Crear()` + `Activar()`/`Desactivar()`. |
| `api/DocFlow.Domain/Interfaces/IProveedorRepository.cs` | Create | CRUD: AddAsync, GetByIdAsync, GetListAsync(search, page, pageSize, incluirInactivos), UpdateAsync, ExistsByRutAsync |
| `api/DocFlow.Domain/Interfaces/IChileProveedorService.cs` | Create | `Task<ChileProveedorResult?> ConsultarPorRutAsync(string rut)` + `ChileProveedorResult` record (RazonSocial, Giro, Direccion) |
| `api/DocFlow.Infrastructure/Data/Configurations/ProveedorConfiguration.cs` | Create | Table `proveedores`, snake_case columns, RUT unique index, enum conversion, max lengths |
| `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` | Modify | Add `DbSet<Proveedor> Proveedores` |
| `api/DocFlow.Infrastructure/Repositories/ProveedorRepository.cs` | Create | EF Core implementation: paginated search with conditional `Where()` |
| `api/DocFlow.Infrastructure/Services/ChileProveedorService.cs` | Create | HTTP impl via `IHttpClientFactory`, stub returning null |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modify | Register `IProveedorRepository`, `IChileProveedorService` |
| `api/DocFlow.Application/Proveedores/Commands/CrearProveedor/CrearProveedorCommand.cs` | Create | Command + Validator (RUT format via VO, required fields, uniqueness check) + Handler (calls Rut.Create, ChileProveedor lookup, repo.AddAsync) |
| `api/DocFlow.Application/Proveedores/Commands/ActualizarProveedor/ActualizarProveedorCommand.cs` | Create | Rejects RUT changes (immutable per spec PRV-03), validates mutable fields |
| `api/DocFlow.Application/Proveedores/Commands/ActivarProveedor/ActivarProveedorCommand.cs` | Create | Idempotent — calls entity.Activar() |
| `api/DocFlow.Application/Proveedores/Commands/DesactivarProveedor/DesactivarProveedorCommand.cs` | Create | Idempotent — calls entity.Desactivar() |
| `api/DocFlow.Application/Proveedores/Queries/ListProveedores/ListProveedoresQuery.cs` | Create | Pagination + search + incluirInactivos flag |
| `api/DocFlow.Application/Proveedores/Queries/GetProveedor/GetProveedorQuery.cs` | Create | Single by ID, 404 if missing |
| `api/DocFlow.Application/Proveedores/Queries/VerificarChileProveedor/VerificarChileProveedorQuery.cs` | Create | Calls IChileProveedorService, returns result or null/warning |
| `api/DocFlow.Application/Proveedores/DTOs/ProveedorDto.cs` | Create | Full detail DTO |
| `api/DocFlow.Application/Proveedores/DTOs/ProveedorListItemDto.cs` | Create | Summary for list |
| `api/DocFlow.Application/Proveedores/DTOs/ChileProveedorResultDto.cs` | Create | Verification result (datos, encontrado, advertencia) |
| `api/DocFlow.Api/Controllers/ProveedoresController.cs` | Create | 6 endpoints + verification action, `[Authorize]` |
| `ui/src/types/proveedor.ts` | Create | ProveedorDto, ProveedorListItemDto, ChileProveedorResultDto, request/response types |
| `ui/src/lib/api/proveedores.ts` | Create | API functions: listProveedores, getProveedor, crearProveedor, actualizarProveedor, activarProveedor, desactivarProveedor, verificarChileProveedor |
| `ui/src/hooks/useProveedores.ts` | Create | TanStack Query hooks: useProveedoresList, useProveedor, useCrearProveedor, useActualizarProveedor, useToggleProveedor, useVerificarChileProveedor |
| `ui/src/pages/ProveedoresPage.tsx` | Create | DataGrid with search, create/edit modal dialog, activate/deactivate toggle, ChileProveedor button |

## Interfaces / Contracts

```csharp
// Rut VO — modulo-11 validation at construction
public sealed record Rut
{
    public int Numero { get; }
    public string DigitoVerificador { get; }
    public static Rut Create(string raw);
    public string Formatted => $"{Numero}-{DigitoVerificador}";
}

// ChileProveedorResult — domain record
public sealed record ChileProveedorResult(string RazonSocial, string Giro, string? Direccion);
```

```typescript
// Frontend types
interface ProveedorDto {
  id: string; rut: string; nombre: string; giro: string;
  direccion: string; telefono: string; email: string;
  contacto: string; estado: 'Activo' | 'Inactivo'; creadoEn: string;
}
interface ChileProveedorResultDto {
  encontrado: boolean; razonSocial?: string; giro?: string;
  direccion?: string; advertencia?: string;
}
```

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Unit — Domain | Rut.Create() modulo-11: valid, K-digit, invalid checksum, format variants; Proveedor.Crear()/Activar()/Desactivar() | xUnit, parameterized tests (12+ cases) |
| Unit — Application | Command validators (required fields, duplicate RUT, RUT immutability); handler behavior (mock repo/service) | xUnit + Moq, one test class per command/query |
| Integration — API | All 6 endpoints: 201, 200, 400, 404, 409, pagination edge cases | WebApplicationFactory + Testcontainers |
| Frontend | ProveedoresPage renders, modal opens/closes, search filters, ChileProveedor check | Vitest + Testing Library |

## Migration / Rollout

Migration is additive (new `proveedores` table + unique index on RUT). Rollback drops table. DI registrations isolated — remove to disable module. Frontend lazy-loaded.

## Open Questions

- [ ] **Historial de transacciones**: Proposal lists as in-scope but no Documento→Proveedor FK exists and Factura/OC modules not yet built. Defer to separate endpoint when downstream modules exist?
- [ ] **ChileProveedor credentials**: Production OAuth2 credentials needed. Stub suffices for development.
