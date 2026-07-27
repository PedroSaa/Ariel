# Design: Connect RBAC Source of Truth

## Technical Approach

Bridge the dynamic `Rol → RolPermiso → Permiso` model into the real auth flow via 3 progressive, independently revertible slices. All infrastructure already exists (entities, relationships, `[HasPermission]`, `PermissionService`) — it simply was never wired. The key insight: `Usuario.RolId` column and `RolEntity` navigation already exist in both the entity and EF configuration; only queries and handlers ignore them.

---

## Architecture Decisions

### Decision: Seed-as-idempotent-upsert (not migration)

| Option | Tradeoff | Decision |
|--------|----------|----------|
| SQL migration script | Fragile across DB providers; env-dependent | ❌ |
| DataSeeder guard (`if (!await db.Set<Rol>().AnyAsync())`) | Simple, idempotent, testable | ✅ |

**Rationale**: Existing seed pattern already uses this guard (`CatalogoPermisos`, integrations). Consistent, avoids merge conflicts per env.

### Decision: Enum-name→Rol lookup by `RolEntity.Nombre`

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Match by ordinal value | Brittle if enum order changes | ❌ |
| Match by `ToString()` == `Nombre` case-insensitive | Resilient, explicit mapping | ✅ |

**Rationale**: `RolUsuario.ToString()` matches `Rol.Nombre` exactly (e.g. `RolUsuario.Operador` → `"Operador"`). Case-insensitive for safety.

### Decision: `[HasPermission]` pilot on `AdminUsuariosController` only

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Multiple controllers | Wider blast radius, harder revert | ❌ |
| Single controller + explicit `.AllowAny()` default | Isolated, trivially revertible | ✅ |

**Rationale**: `AdminUsuariosController` has the clearest permission boundary (`admin.usuarios.*`). Pilot adds `[HasPermission]` **alongside** existing `[Authorize(Roles="Administrador")]` — both must pass. Reverting means removing the attribute only.

### Decision: Inline migration for existing users (Slice 0, in DataSeeder)

Existing seed users created via `Usuario.Crear(...)` with `rolId: null`. After seeding 8 Rol entities, run inline update: `db.Usuarios.ToListAsync()` → match by `u.Rol.ToString()` → `rolRepo.GetByNombreAsync(name)` → assign `RolId`. Guard: skip if already set.

### Decision: No frontend changes for Slice 1-2

Frontend `User.permisos: string[]` already normalizes both `PermisosDto` (object) and `string[]` via `normalizePermisos()` at every ingestion point (login, refresh, `/me`, localStorage restore). Backend still returns `PermisosDto` (object) in Slice 1-2; the `dbPermisos` param in `AuthUserMapper.ToDto` derives the same object shape from DB names. The bridge works unchanged.

---

## Data Flow

```
Slice 1 (Seed + RolId)
  DataSeeder
    ├── Seed 8 Rol entities (idempotent if-guard)
    ├── Seed RolPermiso per role (matching enum matrix)
    └── Assign RolId on each seed Usuario

  CrearUsuarioCommandHandler ──→ IRolRepository.GetByNombreAsync ──→ set Usuario.RolId
  ActualizarUsuarioCommandHandler                                   set Usuario.RolId

Slice 2 (AuthUserMapper)
  UsuarioRepository queries
    ──→ .Include(u => u.RolEntity)
         .ThenInclude(r => r.RolPermisos)
         .ThenInclude(rp => rp.Permiso)

  AuthUserMapper.ToDto(usuario, dbPermisos: <from nav>)
    ├── if dbPermisos has items → derive PermisosDto from permission names
    └── else (RolId null) → fallback to enum switch

  Affects: login, /me, /refresh, /profile (all use AuthUserMapper)

Slice 3 (HasPermission Pilot)
  AdminUsuariosController
    [Authorize(Roles="Administrador")]   ← stays (first gate)
    [RequireMfa]                          ← stays
    [HasPermission("admin.usuarios.ver")] ← added ASIDE (second gate)
    [HasPermission("admin.usuarios.editar")]

  PermissionAuthorizationHandler ──→ IPermissionService.UserHasPermissionAsync
    ──→ RolRepository.GetByIdWithPermisosAsync
    ──→ checks RolPermisos.Permiso.Nombre
```

---

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `DataSeeder.cs` | Modify | Seed 8 Rol + RolPermiso entities; assign RolId on seed users |
| `CrearUsuarioCommand.cs` | Modify | Inject `IRolRepository`; auto-assign RolId after create |
| `ActualizarUsuarioCommand.cs` | Modify | Inject `IRolRepository`; re-assign RolId when rol changes |
| `UsuarioAdminDto.cs` | Modify | Add `string? RolId` property |
| `ListUsuariosQuery.cs` | Modify | Map `u.RolId.ToString()` in the DTO |
| `GetUsuarioQuery.cs` | Modify | Map `u.RolId.ToString()` in the DTO |
| `UsuarioRepository.cs` | Modify | Add `.Include(u => u.RolEntity).ThenInclude(...RolPermisos.Permiso)` to all queries |
| `UsuarioAdminRepository.cs` | Modify | Add `.Include(u => u.RolEntity)` to queries |
| `AuthUserMapper.cs` | Modify | Pass `usuario.RolEntity?.RolPermisos?.Select(rp => rp.Permiso).ToList()` as `dbPermisos` |
| `AdminUsuariosController.cs` | Modify | Add `[HasPermission("admin.usuarios.ver")]` / `[HasPermission("admin.usuarios.editar")]` alongside existing `[Authorize]` |
| `IUsuarioAdminRepository.cs` | Modify | (optional) add `rolRepository` dependency or expose Rol lookup |

**Total: 11 files modified, 0 created, 0 deleted.**

---

## Interfaces / Contracts

### `UsuarioAdminDto` (modified)
```csharp
public record UsuarioAdminDto(
    Guid Id, string NombreCompleto, string Email, string Rol,
    Guid? DepartamentoId, string? DepartamentoNombre,
    bool Activo, DateTime CreadoEn,
    string? Rut = null,
    string? RolId = null     // ← ADDED
);
```

### `CrearUsuarioCommand` (modified — no signature change, internal behavior)
```csharp
// Handler adds IRolRepository dependency; command shape unchanged.
```

### `ActualizarUsuarioCommand` (modified — no signature change)
```csharp
// Handler adds IRolRepository dependency; command shape unchanged.
```

---

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Unit | CrearUsuarioHandler auto-assigns RolId | Mock IRolRepository.GetByNombreAsync; verify Usuario.RolId set |
| Unit | ActualizarUsuarioHandler re-assigns RolId | Mock same; verify RolId updated after rol change |
| Unit | AuthUserMapper with dbPermisos | Pass known permission list; verify PermisosDto fields |
| Unit | AuthUserMapper with null RolId | Pass null dbPermisos; verify enum fallback produces same values |
| Integration | Seed creates 8 Rol + correct RolPermiso | Verify count and specific permissions per role |
| Integration | Seed users have RolId after DataSeeder | Verify all 5 seed users have non-null RolId |
| Integration | Login returns permisos from DB | Full auth flow with WebApplicationFactory |
| Integration | /me returns permisos with real data | Authenticated request to GET /api/auth/me |
| Integration | Admin list returns rolId | Authorized request to GET /api/admin/usuarios |
| Integration | [HasPermission] rejects unauthorized user | Create user without admin.usuarios.ver; expect 403 |
| E2E | normalizePermisos bridge (frontend) | Verify login response produces correct string[] |

---

## Migration / Rollout

### Slice 0 (Deploy-ready, runs with Slice 1)
- DataSeeder: seed Rol + RolPermiso + assign RolId on seed users
- **Rollback**: delete seeded Rol entities (no cascade to users since RolId was set)
- Guard: seed only if `!await db.Set<Rol>().AnyAsync()`

### Slice 1 (Seed + RolId)
- CrearUsuarioHandler + ActualizarUsuarioHandler auto-assign RolId
- UsuarioAdminDto adds RolId field
- **Rollback**: revert commands to original (no RolId lookup), revert DTO

### Slice 2 (AuthUserMapper)
- UsuarioRepository includes RolEntity nav in all queries
- AuthUserMapper passes DB permisos when available
- **Rollback**: remove `.Include()` from UsuarioRepository; AuthUserMapper already handles null

### Slice 3 (HasPermission Pilot)
- Add `[HasPermission]` to AdminUsuariosController
- Do NOT activate until Slice 1 validated (i.e., all users have RolId, seed verified)
- **Rollback**: remove `[HasPermission]` attributes — `[Authorize]` remains functional
- **Gating mechanism**: simple bool config or comment toggle; if concerns exist, use `IConfiguration` key like `"FeatureFlags:HasPermissionPilot": false`

### One-time migration (existing non-seed users)
- SQL script or inline migration in Program.cs after seed:
  ```sql
  UPDATE usuarios u
  SET rol_id = r.id
  FROM roles r
  WHERE u.rol_id IS NULL
    AND r.nombre = u.rol;
  ```
- Guard: skip if user already has RolId
- Safe to run multiple times

---

## Open Questions

- [ ] Should Slice 3 gating use an `IConfiguration` feature flag or simple code comment? (Recommend: `"FeatureFlags:HasPermissionPilot": false` in `appsettings.json` — cleaner, env-aware)
- [ ] The `PermissionService` in-memory cache (`Dictionary<Guid, HashSet<string>>`) is per-request-instance (scoped). If the `PermissionAuthorizationHandler` creates a new scope, each request gets a fresh cache — acceptable for now but worth noting for future perf.
- [ ] `Firmante` and `MinistroDeFe` both map to `documentos.firmar` + `bandeja.ver`. Confirm seed matches expected permissions for each.
