# Tasks: Connect RBAC Source of Truth

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~390-460 (3 chained PRs, each < 400) |
| 400-line budget risk | Low (per PR) |
| Chained PRs recommended | Yes |
| Suggested split | PR 1: Seed+RolId → PR 2: AuthUserMapper → PR 3: HasPermission Pilot |
| Delivery strategy | auto-chain |
| Chain strategy | stacked-to-main |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: stacked-to-main
400-line budget risk: Low

### Work Units

| Unit | Goal | PR | Notes |
|------|------|----|-------|
| 1 | Seed 8 Rol + RolPermiso + assign RolId + auto-assign on create/update + expose in DTOs | PR 1 → main | 8 files: DataSeeder, commands, DTOs, queries, tests |
| 2 | Wire DB permisos into AuthUserMapper + repo Includes | PR 2 → main | 3 files: repos, mapper, tests |
| 3 | [HasPermission] pilot on AdminUsuariosController | PR 3 → main | 1 controller + tests |

## Phase 1: Seed + RolId — PR 1

### RED
- [x] 1.1 Test CrearUsuarioHandler auto-assigns RolId via IRolRepository
- [x] 1.2 Test ActualizarUsuarioHandler re-assigns RolId on enum change
- [x] 1.3 Test DataSeeder creates 8 Rol + correct RolPermiso + seed users have RolId
- [x] 1.4 Test admin list/GET return rolId in response (ListUsuarios + GetUsuario map RolId)

### GREEN
- [x] 1.5 DataSeeder: seed 8 Rol entities (idempotent guard) + RolPermiso matching enum matrix + assign RolId on seed users + inline migration for existing
- [x] 1.6 CrearUsuarioCommand: inject IRolRepository; auto-assign RolId after create
- [x] 1.7 ActualizarUsuarioCommand: inject IRolRepository; re-assign RolId on role change
- [x] 1.8 UsuarioAdminDto: add `string? RolId`; ListUsuarios/GetUsuario map it

### REFACTOR
- [x] 1.9 Clean constructors; verify null-safe RolId propagation

## Phase 2: AuthUserMapper — PR 2

### RED
- [x] 2.1 Test AuthUserMapper derives PermisosDto from dbPermisos list
- [x] 2.2 Test AuthUserMapper falls back to enum switch when dbPermisos null
- [x] 2.3 Test login & /me return permisos from DB (WebApplicationFactory)

### GREEN
- [x] 2.4 UsuarioRepository: add .Include(RolEntity→RolPermisos→Permiso) to all queries
- [x] 2.5 UsuarioAdminRepository: add .Include(RolEntity) to queries
- [x] 2.6 AuthUserMapper: accept dbPermisos param; derive DTO; keep enum fallback (ALREADY DONE in prior work)

### REFACTOR
- [x] 2.7 Remove dead enum-switch path when dbPermisos present; verify null propagation (ALREADY DONE — mapper handles both paths)

## Phase 3: HasPermission Pilot — PR 3

### RED
- [x] 3.1 Test [HasPermission] allows user with admin.usuarios.ver; denies without
- [x] 3.2 Test [Authorize(Roles)] still blocks non-admin despite [HasPermission]
- [ ] 3.3 E2E test normalizePermisos bridge produces correct string[]  *(out of scope for backend PR — frontend E2E, no E2E infra in this project)*

### GREEN
- [x] 3.4 AdminUsuariosController: add [HasPermission("admin.usuarios.ver")] on GET, [HasPermission("admin.usuarios.editar")] on POST/PUT/DELETE alongside [Authorize]

### REFACTOR
- [x] 3.5 Ensure [Authorize] remains functional fallback if [HasPermission] removed  *(proven by integration tests: non-admin users get 403 before HasPermission evaluation)*

## Phase 4: Final Verification
- [ ] 4.1 Run full test suite; verify all 36 spec scenarios pass
- [ ] 4.2 Confirm each slice revertible revertible per rollback plan
