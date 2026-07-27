# Tasks: Rediseño RBAC con Permisos Granulares

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: stacked-to-main
400-line budget risk: High

**Estimated lines**: ~1000+ | **Split**: PR 1 Domain+Infra → PR 2 Auth+API → PR 3 Frontend → PR 4 Tests

## Phase 1: Domain + Infrastructure (PR 1)

- [x] 1.1 Create `Domain/Entities/Permiso.cs` — Id, Nombre, Descripcion, Grupo, EsSistema
- [x] 1.2 Create `Domain/Entities/RolPermiso.cs` — composite PK (RolId, PermisoId)
- [x] 1.3 Modify `Domain/Entities/Rol.cs` — add `ICollection<RolPermiso> RolPermisos`
- [x] 1.4 Create `Domain/Interfaces/IPermisoRepository.cs`
- [x] 1.5 Modify `Domain/Interfaces/IRolRepository.cs` — add `GetByIdWithPermisosAsync`
- [x] 1.6 Create `Infrastructure/Data/Configurations/PermisoConfiguration.cs`
- [x] 1.7 Create `Infrastructure/Data/Configurations/RolPermisoConfiguration.cs`
- [x] 1.8 Modify `Infrastructure/Data/Configurations/RolConfiguration.cs` — add `HasMany`
- [x] 1.9 Modify `Infrastructure/Data/DocFlowDbContext.cs` — add `DbSet<Permiso>`, `DbSet<RolPermiso>`
- [x] 1.10 Create migration + seed (~28 permissions, deterministic GUIDs, idempotent) ⚠️ migration file not generated (requires `dotnet ef migrations add`)
- [x] 1.11 Create `Infrastructure/Repositories/PermisoRepository.cs`
- [x] 1.12 Modify `Infrastructure/DependencyInjection.cs` — register services

## Phase 2: Auth + API (PR 2)

- [x] 2.1 Create `Application/Common/Authorization/PermissionRequirement.cs`
- [x] 2.2 Create `Application/Common/Authorization/HasPermissionAttribute.cs`
- [x] 2.3 Create `Application/Common/Authorization/PermissionAuthorizationHandler.cs`
- [x] 2.4 Create `Application/Common/Interfaces/IPermissionService.cs`
- [x] 2.5 Create `Infrastructure/Services/PermissionService.cs` — scoped cache
- [x] 2.6 Create `Application/Admin/Permisos/Queries/ListPermisosQuery.cs` + validator
- [x] 2.7 Create `Application/Admin/Permisos/Commands/AsignarPermisosRolCommand.cs` + validator
- [x] 2.8 Modify `Application/Admin/Roles/Queries/GetRol/GetRolQuery.cs` — include permisos
- [x] 2.9 Create `Application/Admin/Permisos/DTOs/PermisoDto.cs`
- [x] 2.10 Modify `Application/Admin/Roles/DTOs/RolDto.cs` — add `Permisos` field
- [x] 2.11 Modify `Application/Auth/DTOs/AuthUserMapper.cs` — read permisos from BD
- [x] 2.12 Create `Api/Controllers/PermisosController.cs` — `GET /api/admin/permisos`
- [x] 2.13 Modify `Api/Controllers/RolesController.cs` — add `GET|PUT /{id}/permisos`
- [x] 2.14 Modify `Api/Program.cs` — register HasPermission policy

## Phase 3: Frontend (PR 3)

- [x] 3.1 Modify `ui/src/types/auth.ts` — add `permisos: string[]` to User
- [x] 3.2 Create `ui/src/lib/api/admin/adminPermisosApi.ts`
- [x] 3.3 Modify `ui/src/lib/api/admin/adminRolesApi.ts` — add permiso endpoints
- [x] 3.4 Create `ui/src/hooks/usePermissions.ts` — `useHasPermission`
- [x] 3.5 Modify `ui/src/contexts/AuthContext.tsx` — expose `permisos`
- [x] 3.6 Modify `ui/src/components/templates/ProtectedRoute.tsx` — accept `requiredPermissions`
- [x] 3.7 Modify `ui/src/components/templates/AppLayout.tsx` — permisos-based nav
- [x] 3.8 Modify `ui/src/pages/admin/AdminRolesPage.tsx` — checkbox panel, collapsible groups

## Phase 4: Tests + Validation (PR 4)

- [x] 4.1 Unit: `PermissionAuthorizationHandler` — mock IPermissionService, test allow/deny (3 tests)
- [x] 4.2 Unit: `AsignarPermisosRolCommand` — atomic replacement, unknown ID rejection (7 tests: 4 handler + 3 validator)
- [x] 4.3 Unit: `ListPermisosQuery` — list and empty case (3 tests)
- [x] 4.4 Unit: `useHasPermission` hook — `renderHook` with mocked AuthContext (3 tests)
- [ ] 4.5 Integration: `GET /api/admin/permisos` — WebApplicationFactory ⚠️ blocked: WebApplicationFactory requires entry point restructuring
- [ ] 4.6 Integration: `PUT /api/admin/roles/{id}/permisos` — seed + assign + verify
- [ ] 4.7 Integration: `[HasPermission]` endpoint — valid/invalid token
- [x] 4.8 Component: `ProtectedRoute` with permissions — Testing Library (3 tests)
