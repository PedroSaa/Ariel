# Design: fase16-admin-sistema

## Technical Approach

Extend the existing Clean Architecture backend with 6 new CQRS feature folders under `Application/Admin/`, 5 new Domain entities, and 6 new controllers under `/api/admin/*`. The frontend adds an `AdminLayout` template with role-guard and 6 lazy-loaded pages under `/admin/*`. All new code lives in isolated namespaces — no existing controllers are modified.

## Architecture Decisions

### Decision: Separate `Admin/` feature folder in Application

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Nested under existing features (e.g. `Documentos/`) | Inconsistent with admin-only scope | ❌ |
| Single `AdminController` with all endpoints | God-controller; hard to maintain | ❌ |
| `Application/Admin/{Domain}/` + one controller per domain | Clean separation, mirrors proposal | ✅ |

**Rationale**: Mirrors the existing pattern (`Bandeja/`, `Documentos/`) — each domain has Commands/, Queries/, DTOs/.

### Decision: ApiKey masking in Query layer (not Infrastructure)

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Mask in Infrastructure repository | Leaks presentation concern into data layer | ❌ |
| Mask in Controller | Duplicated if multiple callers | ❌ |
| Computed property on DTO in Query handler | Single responsibility, query layer owns presentation | ✅ |

**Rationale**: `GetIntegracionQueryHandler` maps `ApiKey` → `ApiKeyMasked = "****" + apiKey[^4..]`. The raw key never leaves Infrastructure.

### Decision: `IAuditoriaRepository.Add` as cross-cutting write — inject in handlers

| Option | Tradeoff | Decision |
|--------|----------|----------|
| MediatR notification / domain event | Extra indirection for a simple cross-cut | ❌ |
| Direct injection in relevant handlers | Explicit, traceable, consistent with existing pattern | ✅ |

**Rationale**: Existing handlers inject repositories directly. Auditing 3 handlers (CrearUsuario, DesactivarUsuario, UpsertConfiguracion) is low enough to stay explicit without a pipeline behavior.

### Decision: EF migration deferred — DbSet + Configuration + TODO only

**Choice**: Add `DbSet<T>` and `IEntityTypeConfiguration<T>` for all 5 new entities; add a `// TODO: add migration when build is available` comment in `DocFlowDbContext.cs`. No migration file created.

**Rationale**: Build environment unavailable. Entities are fully mapped so migration can be generated later with `dotnet ef migrations add AdminEntities`.

### Decision: AdminLayout as new template (not inside AppLayout)

**Choice**: New `AdminLayout.tsx` in `components/templates/` with left sidebar nav (6 sections). Admin route group wraps with `ProtectedRoute allowedRoles={['Administrador']}` and then `AdminLayout`.

**Rationale**: Admin nav is structurally different from the main app nav. Reusing `AppLayout` would require conditional rendering logic that would pollute the shared template.

## Data Flow

### Backend — CQRS write (example: CrearUsuario)

```
POST /api/admin/usuarios
        │
AdminUsuariosController
        │  Send(CrearUsuarioCommand)
        ▼
ValidationBehavior (FluentValidation)
        │
CrearUsuarioHandler
        ├─→ IUsuarioAdminRepository.Exists(email) → 409 if duplicate
        ├─→ IUsuarioAdminRepository.Create(usuario)
        └─→ IAuditoriaRepository.Add(registro)
```

### Backend — CQRS read with masking (example: GetIntegracion)

```
GET /api/admin/integraciones/{id}
        │
AdminIntegracionesController
        │  Send(GetIntegracionQuery)
        ▼
GetIntegracionHandler
        ├─→ IIntegracionRepository.GetById(id)
        └─→ AutoMapper: ConfiguracionIntegracion → IntegracionDto
              ApiKeyMasked = "****" + apiKey[^4..]
```

### Frontend — admin navigation

```
/admin/*
  └─ ProtectedRoute(allowedRoles=['Administrador'])
       └─ AdminLayout (sidebar with 6 links)
            └─ Outlet → lazy page
                  └─ TanStack Query → adminXxxApi.ts → Axios → /api/admin/*
```

## File Changes

### Domain

| File | Action | Description |
|------|--------|-------------|
| `DocFlow.Domain/Entities/ConfiguracionSistema.cs` | Create | Key-value config entity |
| `DocFlow.Domain/Entities/ConfiguracionIntegracion.cs` | Create | Integration config entity |
| `DocFlow.Domain/Entities/RegistroAuditoria.cs` | Create | Immutable audit log entity |
| `DocFlow.Domain/Entities/Respaldo.cs` | Create | Backup record entity |
| `DocFlow.Domain/Enums/TipoIntegracion.cs` | Create | DocDigital, FirmaGob, SII, ChileProveedor, MercadoPublico, Email |
| `DocFlow.Domain/Enums/EstadoRespaldo.cs` | Create | Pendiente, Completado, Fallido |
| `DocFlow.Domain/Interfaces/IUsuarioAdminRepository.cs` | Create | GetPaginated, GetById, Create, Update, Exists |
| `DocFlow.Domain/Interfaces/IDepartamentoRepository.cs` | Create | GetAll, GetById, Create, Update |
| `DocFlow.Domain/Interfaces/IConfiguracionRepository.cs` | Create | GetAll, GetByClave, Upsert |
| `DocFlow.Domain/Interfaces/IIntegracionRepository.cs` | Create | GetAll, GetById, Update |
| `DocFlow.Domain/Interfaces/IAuditoriaRepository.cs` | Create | GetPaginated, Add |
| `DocFlow.Domain/Interfaces/IRespaldoRepository.cs` | Create | GetAll, TriggerBackup |

### Application

| File | Action | Description |
|------|--------|-------------|
| `Application/Admin/Usuarios/Commands/CrearUsuarioCommand.cs` | Create | Validator + Handler (+ audit write) |
| `Application/Admin/Usuarios/Commands/ActualizarUsuarioCommand.cs` | Create | Validator + Handler |
| `Application/Admin/Usuarios/Commands/ActivarUsuarioCommand.cs` | Create | Handler |
| `Application/Admin/Usuarios/Commands/DesactivarUsuarioCommand.cs` | Create | Handler (+ audit write) |
| `Application/Admin/Usuarios/Commands/ResetPasswordUsuarioCommand.cs` | Create | Handler (hashes + invalidates refresh tokens) |
| `Application/Admin/Usuarios/Queries/ListUsuariosQuery.cs` | Create | Paginated + filterable (rol, departamento, activo) |
| `Application/Admin/Usuarios/Queries/GetUsuarioQuery.cs` | Create | By ID |
| `Application/Admin/Usuarios/DTOs/UsuarioAdminDto.cs` | Create | Flat DTO |
| `Application/Admin/Departamentos/Commands/CrearDepartamentoCommand.cs` | Create | Validator + Handler |
| `Application/Admin/Departamentos/Commands/ActualizarDepartamentoCommand.cs` | Create | Validator + Handler |
| `Application/Admin/Departamentos/Commands/ActivarDepartamentoCommand.cs` | Create | Handler |
| `Application/Admin/Departamentos/Commands/DesactivarDepartamentoCommand.cs` | Create | Handler (+ audit write) |
| `Application/Admin/Departamentos/Queries/ListDepartamentosQuery.cs` | Create | Filterable by activo |
| `Application/Admin/Departamentos/Queries/GetDepartamentoQuery.cs` | Create | By ID |
| `Application/Admin/Departamentos/DTOs/DepartamentoAdminDto.cs` | Create | Flat DTO |
| `Application/Admin/Configuracion/Commands/UpsertConfiguracionCommand.cs` | Create | Validator + Handler (+ audit write) |
| `Application/Admin/Configuracion/Queries/ListConfiguracionQuery.cs` | Create | Returns all entries |
| `Application/Admin/Configuracion/Queries/GetConfiguracionQuery.cs` | Create | By clave, 404 if not found |
| `Application/Admin/Configuracion/DTOs/ConfiguracionDto.cs` | Create | Flat DTO |
| `Application/Admin/Integraciones/Commands/ActualizarIntegracionCommand.cs` | Create | Validator + Handler (stub — no HTTP) |
| `Application/Admin/Integraciones/Queries/ListIntegracionesQuery.cs` | Create | List with masked ApiKey |
| `Application/Admin/Integraciones/Queries/GetIntegracionQuery.cs` | Create | By ID, masked ApiKey |
| `Application/Admin/Integraciones/DTOs/IntegracionDto.cs` | Create | Includes ApiKeyMasked, no raw ApiKey |
| `Application/Admin/Auditoria/Queries/ListAuditoriaQuery.cs` | Create | Paginated + filterable |
| `Application/Admin/Auditoria/Queries/GetAuditoriaQuery.cs` | Create | By ID |
| `Application/Admin/Auditoria/DTOs/RegistroAuditoriaDto.cs` | Create | Flat DTO |
| `Application/Admin/Respaldos/Commands/TriggerRespaldoCommand.cs` | Create | Stub: creates record with Estado=Completado |
| `Application/Admin/Respaldos/Queries/ListRespaldosQuery.cs` | Create | Returns all backups |
| `Application/Admin/Respaldos/DTOs/RespaldoDto.cs` | Create | Flat DTO |

### Infrastructure

| File | Action | Description |
|------|--------|-------------|
| `Infrastructure/Data/Configurations/ConfiguracionSistemaConfiguration.cs` | Create | snake_case mapping |
| `Infrastructure/Data/Configurations/ConfiguracionIntegracionConfiguration.cs` | Create | snake_case mapping |
| `Infrastructure/Data/Configurations/RegistroAuditoriaConfiguration.cs` | Create | snake_case mapping, no update/delete |
| `Infrastructure/Data/Configurations/RespaldoConfiguration.cs` | Create | snake_case mapping |
| `Infrastructure/Data/DocFlowDbContext.cs` | Modify | Add 4 DbSets + TODO migration comment |
| `Infrastructure/Data/DataSeeder.cs` | Modify | Seed 4 ConfiguracionSistema defaults + 3 IntegrationStub records |
| `Infrastructure/Repositories/UsuarioAdminRepository.cs` | Create | EF implementation of IUsuarioAdminRepository |
| `Infrastructure/Repositories/DepartamentoRepository.cs` | Create | EF implementation of IDepartamentoRepository |
| `Infrastructure/Repositories/ConfiguracionRepository.cs` | Create | EF implementation of IConfiguracionRepository |
| `Infrastructure/Repositories/IntegracionRepository.cs` | Create | EF implementation (stub — returns seeded data) |
| `Infrastructure/Repositories/AuditoriaRepository.cs` | Create | EF implementation of IAuditoriaRepository |
| `Infrastructure/Repositories/RespaldoRepository.cs` | Create | EF implementation; TriggerBackup creates stub record |
| `Infrastructure/DependencyInjection.cs` | Modify | Register 6 new repository interfaces |

### Api

| File | Action | Description |
|------|--------|-------------|
| `Api/Controllers/AdminUsuariosController.cs` | Create | CRUD + activate/deactivate/reset-password |
| `Api/Controllers/AdminDepartamentosController.cs` | Create | CRUD + activate/deactivate |
| `Api/Controllers/AdminConfiguracionController.cs` | Create | List + get by clave + upsert |
| `Api/Controllers/AdminIntegracionesController.cs` | Create | List + get + update |
| `Api/Controllers/AdminAuditoriaController.cs` | Create | Paginated list + detail (read-only) |
| `Api/Controllers/AdminRespaldosController.cs` | Create | List + trigger |

### Frontend

| File | Action | Description |
|------|--------|-------------|
| `ui/src/components/templates/AdminLayout.tsx` | Create | Left sidebar with 6 nav links, Administrador-only |
| `ui/src/pages/admin/AdminUsuariosPage.tsx` | Create | DataGrid + create/edit/activate/reset-password modals |
| `ui/src/pages/admin/AdminDepartamentosPage.tsx` | Create | DataGrid + create/edit/activate modals |
| `ui/src/pages/admin/AdminConfiguracionPage.tsx` | Create | Key-value form list with inline edit |
| `ui/src/pages/admin/AdminIntegracionesPage.tsx` | Create | Cards per integration + edit modal |
| `ui/src/pages/admin/AdminAuditoriaPage.tsx` | Create | Read-only paginated DataGrid |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Create | List + trigger button |
| `ui/src/lib/api/adminUsuariosApi.ts` | Create | Axios calls for usuarios admin endpoints |
| `ui/src/lib/api/adminDepartamentosApi.ts` | Create | Axios calls for departamentos admin endpoints |
| `ui/src/lib/api/adminConfiguracionApi.ts` | Create | Axios calls for configuracion admin endpoints |
| `ui/src/lib/api/adminIntegracionesApi.ts` | Create | Axios calls for integraciones admin endpoints |
| `ui/src/lib/api/adminAuditoriaApi.ts` | Create | Axios calls for auditoria admin endpoints |
| `ui/src/lib/api/adminRespaldosApi.ts` | Create | Axios calls for respaldos admin endpoints |
| `ui/src/routes/index.tsx` | Modify | Add `/admin/*` route group with `ProtectedRoute(allowedRoles=['Administrador'])` + `AdminLayout` |

## Interfaces / Contracts

```csharp
// Domain/Interfaces/IUsuarioAdminRepository.cs
public interface IUsuarioAdminRepository
{
    Task<(IEnumerable<Usuario> Items, int Total)> GetPaginatedAsync(
        int pagina, int limite, RolUsuario? rol, Guid? departamentoId, bool? activo, CancellationToken ct);
    Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct);
    Task CreateAsync(Usuario usuario, CancellationToken ct);
    Task UpdateAsync(Usuario usuario, CancellationToken ct);
    Task<bool> ExistsAsync(string email, CancellationToken ct);
}

// Domain/Interfaces/IAuditoriaRepository.cs
public interface IAuditoriaRepository
{
    Task<(IEnumerable<RegistroAuditoria> Items, int Total)> GetPaginatedAsync(
        int pagina, int limite, Guid? usuarioId, string? entidad,
        DateTime? desde, DateTime? hasta, CancellationToken ct);
    Task AddAsync(RegistroAuditoria registro, CancellationToken ct);
}
```

```typescript
// ui/src/lib/api/adminUsuariosApi.ts (shape)
export interface UsuarioAdminDto {
  id: string;
  nombreCompleto: string;
  email: string;
  rol: string;
  departamentoId: string | null;
  activo: boolean;
  creadoEn: string;
}

export interface ListUsuariosParams {
  pagina?: number;
  limite?: number;
  rol?: string;
  departamentoId?: string;
  activo?: boolean;
}
```

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Application (unit) | CrearUsuarioHandler: duplicate email → 409; audit write called | xUnit + Moq; mock `IUsuarioAdminRepository`, `IAuditoriaRepository` |
| Application (unit) | GetIntegracionHandler: ApiKey masking returns `****` prefix | xUnit; assert `ApiKeyMasked` pattern |
| Application (unit) | UpsertConfiguracionHandler: creates if not exists, updates if exists | xUnit + Moq |
| Api (integration) | All `/api/admin/*` endpoints return 403 for non-Administrador | WebApplicationFactory + seeded Operador token |
| Api (integration) | TriggerRespaldo returns 201 with Estado=Completado | WebApplicationFactory |
| Frontend (unit) | ProtectedRoute redirects non-Administrador from `/admin/*` | Vitest + Testing Library |

## Migration / Rollout

No migration file created. Steps when build is available:
1. `dotnet ef migrations add AdminEntities` from `DocFlow.Infrastructure`
2. `dotnet ef database update`
3. `DataSeeder` runs on startup and inserts default config + stub integrations if tables are empty.

## Open Questions

- [ ] Should `DesactivarDepartamento` block if the department has active users? (Not specified in spec — currently allows deactivation regardless.)
- [ ] `ResetPasswordUsuario` spec mentions "invalidate all refresh tokens" — confirm whether a `RefreshTokens` table exists or if this is deferred.
