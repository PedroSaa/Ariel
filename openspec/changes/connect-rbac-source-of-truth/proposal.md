# Proposal: Connect RBAC Source of Truth

## Intent

Bridge 10 disconnections between the dynamic `Rol`+`Permiso` model and the real auth flow (still on `RolUsuario` enum). **NOT a redesign** — infrastructure works, `Usuario → RolId → Permisos` was never connected.

## Scope

### In Scope
- Seed 8 Rol entities + RolPermiso matching current `PermisosDto` matrix
- Auto-assign RolId on create/update user (enum→Rol lookup)
- Wire real DB permisos into /me, /login, /profile (AuthUserMapper)
- Add `.Include(RolEntity→RolPermisos→Permiso)` in user repo queries
- Expose RolId in admin user contracts (DTO + create/update)
- Activate [HasPermission] on 1 pilot controller with [Authorize] fallback

### Out of Scope
- Big-bang off `[Authorize(Roles=...)]`; Frontend permission UI redesign; Non-admin domains; JWT permission claims

## Capabilities

### New Capabilities
None — bridge-only. All capabilities exist in spec but are disconnected.

### Modified Capabilities
- `user-authentication`: /me, login, refresh now return `permisos: string[]` from DB (not enum switch). Existing fields preserved.
- `admin-user-management`: Create/update auto-assigns RolId. Response adds `rolId: string | null`. `rol` (enum name) preserved.

## Approach

3 progressive slices (independently verifiable):

1. **Seed + RolId** (risk: low): Seed 8 Rol entities + RolPermiso, assign RolId on create/update, include RolEntity in repo queries.
2. **AuthUserMapper** (risk: medium): Wire real DB permisos into login/me/profile. Frontend `normalizePermisos` bridge already exists.
3. **[HasPermission] pilot** (risk: high): Add [HasPermission] to 1-2 admin controllers alongside [Authorize]. Do NOT activate until Slice 1 validated.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `DataSeeder.cs` | Modified | Seed Rol + RolPermiso |
| `AuthUserMapper.cs` | Modified | Accept DB permisos |
| `CrearUsuarioCommand` | Modified | Auto-assign RolId |
| `ActualizarUsuarioCommand` | Modified | Auto-assign RolId |
| `UsuarioRepository.cs` | Modified | Include RolEntity→Permisos |
| `UsuarioAdminDto.cs` | Modified | Add RolId |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Existing users lack RolId after deploy | High | One-time migration SQL |
| [HasPermission] 403s all users | High | Never activate until Slice 1 validated |
| normalizePermisos mismatch | Medium | Cross-audit enum vs seed |

## Rollback Plan

Slice 1: revert seed+repo. Slice 2: revert AuthUserMapper wiring. Slice 3: remove [HasPermission] attribute. Each slice is independently revertible.

## Dependencies

None beyond `redesign-rbac-permissions` (entities, EF, seed, services, attributes).

## Success Criteria

- [ ] Seed creates 8 Rol + correct RolPermiso (verified in integration test)
- [ ] All seed users have RolId; new/updated users auto-receive it
- [ ] /me returns `permisos: string[]` from DB (not enum switch)
- [ ] [HasPermission] pilot allows correct users, rejects others
