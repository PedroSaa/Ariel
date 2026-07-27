# Tasks: admin-roles-completion

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~700–850 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR 1: Backend (domain → API) | PR 2: Frontend + tests |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| ✅ 1 | Backend: domain, infra, commands, controller | PR 1 | ✅ COMPLETE — this slice |
| 2 | Frontend: API client, page, layout, routes + tests | PR 2 | Base: main. Depends on PR 1 for API to exist. |

## Phase 1: Domain & Infrastructure

- [x] 1.1 `Domain/Entities/Rol.cs`: + `EsSistema` prop, + `ICollection<Usuario> Usuarios` nav
- [x] 1.2 `Domain/Entities/Usuario.cs`: + `Guid? RolId`, + `Rol? RolEntity` nav (named RolEntity to avoid conflict with existing `RolUsuario Rol` enum)
- [x] 1.3 `Domain/Interfaces/IRolRepository.cs`: + `DeleteAsync(Rol)`, + `GetByIdWithUsuariosAsync(Guid)`
- [x] 1.4 `Infrastructure/Repositories/RolRepository.cs`: implement new methods (include `.Include(r => r.Usuarios)`)
- [x] 1.5 `Infrastructure/Data/Configurations/RolConfiguration.cs`: + col `es_sistema`, `HasMany(r => r.Usuarios)`
- [x] 1.6 `Infrastructure/Data/Configurations/UsuarioConfiguration.cs`: + FK `rol_id` → `roles`

## Phase 2: Application — Commands

- [x] 2.1 Create `EliminarRolCommand.cs` (record with `Guid Id`, `IRequest`)
- [x] 2.2 Create `EliminarRolCommandValidator.cs` (RuleFor Id.NotEmpty)
- [x] 2.3 Create `EliminarRolCommandHandler.cs`: validate EsSistema→409, Usuarios→409, DeleteAsync, audit write
- [x] 2.4 `CrearRolCommandHandler.cs`: inject `IAuditoriaRepository` + `ICurrentUser`, write audit "RolCreado"
- [x] 2.5 `ActualizarRolCommandHandler.cs`: inject `IAuditoriaRepository` + `ICurrentUser`, write audit "RolActualizado"

## Phase 3: API & Frontend

- [x] 3.1 `Application/DTOs/RolDto.cs`: + `bool EsSistema`
- [x] 3.2 `Application/Queries/ListRolesQuery.cs`: map `EsSistema` in projection
- [x] 3.3 `Api/RolesController.cs`: + `DELETE /{id:guid}` returning 204 / 404 / 409
- [x] 3.4 `ui/src/lib/api/admin/adminRolesApi.ts`: create `getRoles`, `crearRol`, `actualizarRol`, `eliminarRol`
- [x] 3.5 `ui/src/pages/admin/AdminRolesPage.tsx`: DataGrid + modal create/edit + delete confirm + inline errors
- [x] 3.6 `ui/src/components/templates/AdminLayout.tsx`: + nav item "Roles" → `/admin/roles`
- [x] 3.7 `ui/src/routes/index.tsx`: + lazy import + `/admin/roles` route

## Phase 4: Tests

- [x] 4.1 Create `EliminarRolCommandValidatorTests.cs`: EmptyId fails
- [x] 4.2 Create `EliminarRolCommandHandlerTests.cs`: 5 cases — success, sistema, assigned, not-found, null-userId
- [x] 4.3 `CrearRolCommandHandlerTests.cs`: update constructor, assert audit "RolCreado" written
- [x] 4.4 `ActualizarRolCommandHandlerTests.cs`: update constructor, assert audit "RolActualizado" written
- [x] 4.5 `Api.Tests/RolesControllerTests.cs`: + 4 unit tests — DELETE 204, 409 sistema, 409 usuarios, 404
- [x] 4.6 `ui/src/pages/admin/AdminRolesPage.test.tsx`: smoke + create modal + delete sistema disabled + server error + nav link
