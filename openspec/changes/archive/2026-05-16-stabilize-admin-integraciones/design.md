# Design: Stabilize Admin Integraciones

## Technical Approach

Cerrar 6 brechas entre spec, backend y frontend — todas changes localizadas, sin refactor ni nuevas capacidades. El backend existente (3 handlers, controller, entity, repository) ya está correcto. Las changes tocan: tipos TypeScript, UI modal, seed data, y 6 archivos de test nuevos.

```
Frontend Types ──► UI Modal ──► PUT body
     │                            │
     └── fix `baseUrl` required   └── add `activo`
     
Seed Data ──► DataSeeder ──► DB on first GET
     
Tests ──► Handler (4) + Controller (1) + UI (1)
```

## Architecture Decisions

### Decision: Type Change Scope

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Make `baseUrl` required AND `activo` required | Forces all callers to provide both | ❌ Too aggressive — `activo` is optional in form init |
| Make only `baseUrl` required | Matches backend validation exactly | ✅ `baseUrl` is the only field the validator enforces |

**Rationale**: Backend's `ActualizarIntegracionCommandValidator` only validates `BaseUrl` (NotEmpty, MaxLength). `ApiKey` and `Activo` have safe defaults (keep existing, or explicit bool). Mirroring this in frontend types avoids false-positive TS errors.

### Decision: Seed Location

| Option | Tradeoff | Decision |
|--------|----------|----------|
| `DataSeeder.cs` (existing pattern) | Seeds run on app start, `if (!AnyAsync)` guard | ✅ Follows project convention |
| Migration seed | Tied to migration version | ❌ Migration is deferred per spec |

### Decision: Test Auth Strategy

| Option | Tradeoff | Decision |
|--------|----------|----------|
| `TestAuthHandler` (existing pattern) | Mock auth middleware, no real JWT needed | ✅ Used by all other controller tests |
| Real JWT generation | Requires full auth setup | ❌ Overkill for integration tests |

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `ui/src/lib/api/admin/adminIntegracionesApi.ts` | Modify | `ActualizarIntegracionData.baseUrl: string` (required); `activo` stays optional |
| `ui/src/pages/admin/AdminIntegracionesPage.tsx` | Modify | Add checkbox/toggle for `activo` in edit modal; init from `integracion.activo` |
| `api/.../Infrastructure/Data/DataSeeder.cs` | Modify | Add 3 stub integrations guardado por `if (!AnyAsync())` |
| `api/.../Application.Tests/Admin/Integraciones/Queries/List/ListHandlerTests.cs` | Create | 2 tests: returns all, returns empty |
| `api/.../Application.Tests/Admin/Integraciones/Queries/Get/GetHandlerTests.cs` | Create | 2 tests: found, not found |
| `api/.../Application.Tests/Admin/Integraciones/Commands/Update/UpdateHandlerTests.cs` | Create | 3 tests: update all, keep ApiKey, not found |
| `api/.../Application.Tests/Admin/Integraciones/Commands/Update/UpdateValidatorTests.cs` | Create | 2 tests: valid, empty BaseUrl |
| `api/.../Api.Tests/Controllers/AdminIntegracionesControllerTests.cs` | Create | 5 tests: list, get, get-404, put, 403 |
| `ui/src/pages/admin/AdminIntegracionesPage.test.tsx` | Create | 2+ tests: render list, modal + toggle + submit |

## Testing Strategy

| Layer | What | Approach |
|-------|------|----------|
| Unit (Application) | Handler logic (update, list, get), validator rules | xUnit + Moq (`MockBehavior.Strict`), `FluentValidation.TestHelper` |
| Integration (Api) | Controller routing, auth, error mapping | `WebApplicationFactory` + `TestAuthHandler` |
| Component (UI) | Page rendering, modal interaction, mutation | Vitest + Testing Library + mocked TanStack Query |

## Migration / Rollout

No migration required. Seed data has `if (!AnyAsync())` guard — safe to run on existing databases with data. If no data exists, seeds populate on first start.

## Open Questions

None — all decisions are covered by project patterns.
