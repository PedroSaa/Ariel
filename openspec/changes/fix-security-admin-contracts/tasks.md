# Tasks: fix-security-admin-contracts

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: pending
400-line budget risk: High

## Review Workload

~800-1100 changed lines. 12 fixes across 25+ files, 2 slices.

| Unit | Goal | PR |
|------|------|----|
| 1 | Entity, DTOs, Auth, Roles, ResetPassword, ClaveUnica — core fixes | PR 1 (base=main) |
| 2 | Public routes, Integraciones by name, Auditoría export, Respaldos aliases | PR 2 (base=main) |

## Phase 1: Foundation

- [x] 1.1 `Domain/Entities/Usuario.cs` — Add `ClaveUnicaId (string?)` + `SetClaveUnicaId()`
- [x] 1.2 `UsuarioConfiguration.cs` — Map `claveunica_id` column
- [x] 1.3 `Migrations/AddClaveUnicaId.cs` — Additive nullable migration
- [x] 1.4 `PermisosDto.cs` — `bool Reportes` → `string Reportes`
- [x] 1.5 `PermisosDtoConverter.cs` — JsonConverter (accepts bool or string)
- [x] 1.6 `LoginRequestDto.cs` — Add `string? MfaCode`
- [x] 1.7 `IIntegracionRepository.cs` — Add `GetByNombreAsync(string)`
- [x] 1.8 `IAuditoriaRepository.cs` — Add `string? Accion` param to `GetPaginatedAsync`

## Phase 2: Slice 1 — Core

- [x] 2.1 `LoginCommand.cs` — Add `MfaCode` field; handler verifies MFA inline
- [x] 2.2 `AuthController.cs` — Pass `mfaCode` to command; serialize `Reportes` as string
- [x] 2.3 `ResetPasswordUsuarioCommand.cs` — Return `IRequest<string>` with newPassword
- [x] 2.4 `AdminUsuariosController.cs` — ResetPassword returns `{ "newPassword" }`
- [x] 2.5 `GetRolQuery.cs` — Create query + handler returning `RolDto`
- [x] 2.6 `RolesController.cs` — Add `GET {id}` action (404 if missing)
- [x] 2.7 `ClaveUnicaController.cs` — Store `sub` claim as `ClaveUnicaId`

## Phase 3: Slice 2 — Extensions

- [x] 3.1 `UsuariosPublicController.cs` — `GET /api/usuarios` + `{id}` (any auth)
- [x] 3.2 `RolesPublicController.cs` — `GET /api/roles` (any auth)
- [x] 3.3 `IntegracionRepository.cs` — Implement `GetByNombreAsync`
- [x] 3.4 `AdminIntegracionesController.cs` — `{servicio}` without GUID constraint; parse Guid vs name
- [x] 3.5 `AuditoriaRepository.cs` — Filter by `Accion` in `GetPaginatedAsync`
- [x] 3.6 `ListAuditoriaQuery.cs` — Add `string? Accion` filter
- [x] 3.7 `AdminAuditoriaController.cs` — Add `accion` param + `GET exportar`
- [x] 3.8 `ExportAuditoriaQuery.cs` — Query + handler returning CSV bytes
- [x] 3.9 `IAuditoriaCsvService.cs` — CSV service interface
- [x] 3.10 `AuditoriaCsvService.cs` — CSV service impl (CsvHelper)
- [x] 3.11 `AdminRespaldosController.cs` — `POST` alias for `/trigger` + `GET|PUT /configuracion`

## Phase 4: Tests

- [x] 4.1 Unit: PermisosDto deserialization (bool → `"ver"`/`"none"`, string passthrough)
- [x] 4.2 Unit: LoginCommand with mfaCode (valid → tokens, missing → requiresMfa)
- [x] 4.3 Unit: ResetPassword returns newPassword string
- [x] 4.4 Unit: GetRolQuery (existing → 200, missing → 404)
- [x] 4.5 Unit: ExportAuditoriaQuery generates CSV bytes (slice 2)
- [x] 4.6 Integration: Route aliases match originals (WebApplicationFactory) (slice 2)
- [x] 4.7 Integration: Migration ClaveUnicaId is additive (slice 2)
- [x] 4.8 Integration: `PUT integraciones/{servicio}` with GUID and service name (slice 2)
