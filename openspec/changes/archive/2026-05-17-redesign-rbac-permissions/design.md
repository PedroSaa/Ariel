# Design: Rediseño RBAC con Permisos Granulares

## Technical Approach

Introducir entidades `Permiso` y `RolPermiso` (join N:N), un sistema `[HasPermission]` basado en `IAuthorizationHandler` que coexiste con `[Authorize(Roles)]`, y un `PermissionService` scoped por request. Seed con GUIDs determinísticos. API de permisos con reemplazo atómico vía PUT. Frontend con hook `useHasPermission` + `ProtectedRoute` extendido.

## Architecture Decisions

| Decisión | Elección | Alternativas | Por qué |
|----------|----------|-------------|--------|
| Modelo de autorización | `PermissionRequirement` + `IAuthorizationHandler` | Filtro inline | Nativo de ASP.NET Core, componible con `[Authorize(Roles)]`, sin middleware custom |
| Join entity | `RolPermiso` (clase explícita con PK compuesta) | N:N implícito (EF auto) | Expone `RolId+PermisoId` para reemplazo atómico; consistente con config explícita existente |
| Seed | GUIDs determinísticos (V5 namespace-based) | IDs secuenciales, auto-increment | Reproducible entre entornos; seed idempotente sin duplicados |
| Cache de permisos | Scoped por request | JWT claims, cache distribuida | Sin bloat de JWT; EF first-level cache evita round-trip dentro del request; claims como optimización futura |
| Contrato API permisos | Reemplazo atómico full (`PUT`) | Add/remove incremental (`POST`/`DELETE`) | UI más simple (enviar todos los checked); sin lógica de diff; spec exige reemplazo total |
| Coexistencia | Ambos sistemas en paralelo | Migrar todo de una vez | Riesgo cero a auth existente; adopción gradual |

## Data Flow

**Login:**
```
AuthController.Login
  → JwtProvider (genera token con "role" claim del enum RolUsuario)
  → AuthUserMapper.ToDto (lee permisos[] desde BD vía usuario.RolId → Rol.RolPermisos → Permiso.Nombre)
  → Frontend AuthContext almacena user.permisos[]
```

**Autorización backend:**
```
[HasPermission("admin.usuarios.ver")] en Controller
  → ASP.NET Core Policy Evaluation
  → PermissionAuthorizationHandler.HandleRequirementAsync
    → IPermissionService.HasPermissionAsync(userId, permissionName)
      → Query: Rol.RolPermisos.Any(rp => rp.Permiso.Nombre == permissionName)
    → context.Succeed(requirement) o 403 Forbidden
```

**Frontend:**
```
useHasPermission("admin.usuarios.ver")
  → Lee state.user.permisos[] desde AuthContext
  → Retorna true/false
  → ProtectedRoute: requiredPermissions prop adicional
  → AppLayout/Sidebar: condicional por permiso en vez de string comparison
```

## File Changes

| Archivo | Acción | Descripción |
|---------|--------|-------------|
| `Domain/Entities/Permiso.cs` | Nuevo | Entity: Id, Nombre, Descripcion, Grupo, EsSistema |
| `Domain/Entities/RolPermiso.cs` | Nuevo | Join entity con PK compuesta (RolId, PermisoId) |
| `Domain/Entities/Rol.cs` | Modificar | Agregar `ICollection<RolPermiso> RolPermisos` |
| `Domain/Interfaces/IPermisoRepository.cs` | Nuevo | Interface para queries de permisos |
| `Domain/Interfaces/IRolRepository.cs` | Modificar | Agregar `GetByIdWithPermisosAsync` |
| `Application/Common/Authorization/PermissionRequirement.cs` | Nuevo | `IAuthorizationRequirement` con nombre de permiso |
| `Application/Common/Authorization/PermissionAuthorizationHandler.cs` | Nuevo | Handler que resuelve vía `IPermissionService` |
| `Application/Common/Authorization/HasPermissionAttribute.cs` | Nuevo | `[HasPermission("...")]` extiende `AuthorizeAttribute` |
| `Application/Common/Interfaces/IPermissionService.cs` | Nuevo | Interface: `GetUserPermissions`, `HasPermissionAsync` |
| `Application/Admin/Permisos/Queries/ListPermisosQuery.cs` | Nuevo | Query: lista todos los permisos |
| `Application/Admin/Permisos/Commands/AsignarPermisosRolCommand.cs` | Nuevo | Command: reemplazo atómico de permisos de un rol |
| `Application/Admin/Roles/Queries/GetRol/GetRolQuery.cs` | Modificar | Incluir permisos en respuesta RolDto |
| `Application/Admin/Roles/DTOs/RolDto.cs` | Modificar | Agregar campo `Permisos[]` |
| `Application/Auth/DTOs/AuthUserMapper.cs` | Modificar | Leer permisos desde BD vía RolId |
| `Infrastructure/Data/Configurations/PermisoConfiguration.cs` | Nuevo | EF config: tabla `permisos`, unique en Nombre |
| `Infrastructure/Data/Configurations/RolPermisoConfiguration.cs` | Nuevo | EF config: PK compuesta, FKs |
| `Infrastructure/Data/Configurations/RolConfiguration.cs` | Modificar | Agregar `HasMany(rp => rp.RolPermisos)` |
| `Infrastructure/Data/DocFlowDbContext.cs` | Modificar | Agregar `DbSet<Permiso>`, `DbSet<RolPermiso>` |
| `Infrastructure/Data/Migrations/XXXX_RbacPermissions.cs` | Nuevo | Migration + seed con GUIDs determinísticos |
| `Infrastructure/Repositories/PermisoRepository.cs` | Nuevo | Implementa `IPermisoRepository` |
| `Infrastructure/Services/PermissionService.cs` | Nuevo | Cache scoped por request |
| `Infrastructure/DependencyInjection.cs` | Modificar | Registrar `PermissionService`, `PermisoRepository` |
| `Api/Controllers/PermisosController.cs` | Nuevo | `GET /api/admin/permisos` |
| `Api/Controllers/RolesController.cs` | Modificar | Agregar `GET|PUT /{id}/permisos` |
| `Api/Program.cs` | Modificar | Registrar policies dinámicamente |
| `ui/src/types/auth.ts` | Modificar | Agregar `permisos: string[]` a `User` |
| `ui/src/contexts/AuthContext.tsx` | Modificar | Almacenar y exponer `permisos` |
| `ui/src/hooks/usePermissions.ts` | Nuevo | Hook `useHasPermission` |
| `ui/src/lib/api/admin/adminRolesApi.ts` | Modificar | Agregar `getPermisosRol`, `assignPermisos` |
| `ui/src/lib/api/admin/adminPermisosApi.ts` | Nuevo | API calls de permisos |
| `ui/src/components/templates/ProtectedRoute.tsx` | Modificar | Aceptar `requiredPermissions` |
| `ui/src/components/templates/AppLayout.tsx` | Modificar | Usar permisos para visibilidad de nav |
| `ui/src/pages/admin/AdminRolesPage.tsx` | Modificar | Panel de checkboxes de permisos al editar rol |

## Interfaces / Contracts

```csharp
// Nuevos endpoints
GET /api/admin/permisos → 200 { id, nombre, descripcion, grupo }[]
GET /api/admin/roles/{id}/permisos → 200 { permisos: [{ id, nombre, descripcion, grupo }] }
PUT /api/admin/roles/{id}/permisos → body { permisoIds: string[] } → 200

// RolDto extendido
public record RolDto(Guid Id, string Nombre, string? Descripcion, bool EsSistema,
    IReadOnlyList<PermisoDto>? Permisos);
```

```typescript
// UI types
interface User {
  // ...existing
  permisos: string[];  // NEW: ["admin.usuarios.ver", "bandeja.ver", ...]
}

interface ProtectedRouteProps {
  allowedRoles?: readonly string[];
  requiredPermissions?: readonly string[];  // NEW
  unauthorizedElement?: ReactNode;
}
```

## Testing Strategy

| Capa | Qué probar | Enfoque |
|------|-----------|---------|
| Unit | `PermissionAuthorizationHandler` | Mock `IPermissionService`; test allow/deny (xUnit + Moq) |
| Unit | `AsignarPermisosRolCommand` | Mock repos; test reemplazo atómico |
| Unit | `ListPermisosQuery` | Mock repos; test listado |
| Unit | `useHasPermission` hook | `renderHook` con mock `AuthContext` |
| Integration | `GET /api/admin/permisos` | `WebApplicationFactory` + test DB |
| Integration | `PUT /api/admin/roles/{id}/permisos` | Seed + assign + verify |
| Integration | `[HasPermission]` en endpoint | Request con token válido e inválido |
| Component | `ProtectedRoute` con permissions | Testing Library; mock `AuthContext` |

## Migration / Rollout

No se requiere migración de datos existentes — la tabla `permisos` es nueva. Seed corre en primera migración y es idempotente. Usuarios existentes mantienen acceso vía `[Authorize(Roles)]`. Rollback: revertir migración + remover registros de `Program.cs`.

## Open Questions

None.
