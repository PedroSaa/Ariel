# Design: Expand HasPermission to Admin Surface

## Technical Approach

Add `[HasPermission("admin.*")]` at action level in 7 controllers; preserve class-level `[Authorize(Roles="Administrador")]` + `[RequireMfa]`. ASP.NET evaluates all `[Authorize]`-derived attributes — both role gate AND permission gate MUST pass. Zero touch to JWT, handler, or policy registration.

3 delivery waves matching risk tiers; each independently revertible.

## Architecture Decisions

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Single vs granular per-action permission | Granular enables per-action policy; single simpler | **Granular only where spec requires.** Waves 1-2: 1 perm/controller. Wave 3: 5 distinct perms for RolesController. |
| Reflection vs integration tests | Reflection catches attribute presence at build-time; integration proves runtime policy | **Both.** 34 reflection facts verify `[HasPermission]` is on every action. Existing integration tests prove allow-path. |
| Delete role action scope | In = full boundary; out = follow-up | **In scope.** Wave 3, `admin.roles.eliminar` — spec already defines it. |

## Permission Mapping per Wave

### Wave 1 — Low Risk (Departamentos, Auditoría, Configuración)
| Controller | Actions | Permission |
|------------|---------|------------|
| AdminDepartamentosController | GET /, GET {id}, POST, PUT {id}, activate, deactivate, DELETE (7) | `admin.departamentos` |
| AdminAuditoriaController | GET /, GET {id}, GET /exportar (3) | `admin.auditoria.ver` |
| AdminConfiguracionController | GET /, GET {clave}, PUT / (3) | `admin.configuracion` |

### Wave 2 — Medium Risk (Integraciones, Respaldos)
| Controller | Actions | Permission |
|------------|---------|------------|
| AdminIntegracionesController | GET /, GET {id}, PUT {servicio} (3) | `admin.integraciones` |
| AdminRespaldosController | List, Post, Trigger, Download, Restore, RestoreLogs, GetConfig (×2), UpdateConfig (×2) (10) | `admin.respaldos` |

### Wave 3 — Higher Risk (Roles, Permisos)
| Controller | Action | Permission |
|------------|--------|------------|
| RolesController | GET /, GET {id} | `admin.roles.ver` |
|  | POST / | `admin.roles.crear` |
|  | PUT {id} | `admin.roles.editar` |
|  | DELETE {id} | `admin.roles.eliminar` |
|  | GET {id}/permisos, PUT {id}/permisos | `admin.roles.permisos` |
| PermisosController | GET / | `admin.roles.ver` |

**Total: 34 decorations across 7 controllers.** 7 distinct permission strings already seeded.

## Coexistence with Existing Auth

```
[Authorize(Roles="Administrador")]  ← class: role gate
[RequireMfa]                         ← class: MFA check
[HasPermission("admin.*")]           ← action: permission gate (AND)
```

`HasPermissionAttribute` derives from `AuthorizeAttribute` → ASP.NET stacks all three. No conflicts.

## Auth Pipeline

```
Request → [Authorize(Roles)] → role check       → 403 if fail
        → [RequireMfa]       → mfa claim check  → 403 if fail
        → [HasPermission]    → Policy → Handler → DB permission check → 403 if fail
        → controller action
```

## File Changes

| File | Change |
|------|--------|
| Controllers/AdminDepartamentosController.cs | +7 HasPermission decorations |
| Controllers/AdminAuditoriaController.cs | +3 HasPermission |
| Controllers/AdminConfiguracionController.cs | +3 HasPermission |
| Controllers/AdminIntegracionesController.cs | +3 HasPermission |
| Controllers/AdminRespaldosController.cs | +10 HasPermission |
| Controllers/RolesController.cs | +5 granular HasPermission on 7 actions |
| Controllers/PermisosController.cs | +1 HasPermission |

## Testing Strategy

| Layer | What | How |
|-------|------|-----|
| Reflection | Each action has correct `[HasPermission]` arg | 34 new facts, pattern from pilot test. Build-time catch. |
| Reflection | `[Authorize(Roles)]` + `[RequireMfa]` preserved | 7 existing tests — assert unchanged. |
| Integration | Allow-path | Existing suite covers it. No additions needed. |
| Integration | Deny-path (admin without perm → 403) | Wave 3 only, WebApplicationFactory with custom claims — spec flagged as ADDED. |

## Rollback Boundaries

| Slice | Touches | Revert removes |
|-------|---------|----------------|
| Wave 1 | Departamentos + Auditoría + Configuración | 13 HasPermission lines, others untouched |
| Wave 2 | Integraciones + Respaldos | 13 HasPermission lines |
| Wave 3 | Roles + Permisos | 8 HasPermission lines |

## Open Questions

- [ ] AdminRespaldosController aliases (GET /configuracion → /config) — both receive `admin.respaldos`. Confirm intent.
