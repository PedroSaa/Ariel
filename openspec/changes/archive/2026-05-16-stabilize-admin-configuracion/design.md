# Design: Stabilize Admin Configuración

## Technical Approach

Bottom-up correction across 4 layers: **spec → seed data → backend tests → frontend**.

No backend logic changes are needed — the API, Application handlers, Domain entities, and Infrastructure repository already match the desired behavior. The drift is limited to the spec document, frontend DTO types, test coverage, and seed data.

Order of execution:

1. **Correct spec** — apply delta to `openspec/specs/admin-configuracion/spec.md`
2. **Fix frontend DTO** — align `ConfiguracionDto` and `UpsertConfiguracionData` with backend shape
3. **Add seed data** — 4 default entries in `DataSeeder.cs` (idempotent)
4. **Add Application handler tests** — List, GetByClave, Upsert + Validator
5. **Add Controller integration tests** — thin-controller pattern (Moq IMediator)
6. **Add UI page tests** — Vitest + Testing Library

## Architecture Decisions

### Decision: Controller test scope

| Option | Tradeoff | Decision |
|--------|----------|----------|
| WebApplicationFactory (full integration) | Catches auth/di/routing issues but requires db setup and is slower | Rejected — existing admin controller tests use Moq |
| Moq `IMediator` (unit-level) | Follows existing convention; no auth verification but faster | **Accepted** — `AdminConfiguracionController` delegates to `ISender`; auth behavior is verified via reflection check on `[Authorize]` attribute |

### Decision: Seed data strategy

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Add to `DataSeeder.SeedAsync()` | Consistent with existing seed pattern; automatically runs on startup | **Accepted** — follows the existing guard-based idempotency (`if (!await db.ConfiguracionesSistema.AnyAsync())`) |
| Separate seed file | Cleaner isolation | Rejected — inconsistent with existing monolithic `DataSeeder.cs` |

### Decision: Frontend DTO change

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Add `id` + `actualizadoEn`, make `descripcion` required | TS strict compliance; matches backend contract | **Accepted** — the page uses `item.clave` as key but backend returns `Id`; `actualizadoEn` is useful for staleness display |
| Keep optional `descripcion` | Avoids minor page refactor | Rejected — spec defines `descripcion` as required, backend DTO declares it non-nullable |

### Decision: Spec delta application

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Replace entire spec with delta | One shot, clean slate | **Accepted** — the delta spec is comprehensive; no reason to keep the outdated version |
| Keep original + delta overlay | Audit trail of changes | Rejected — the delta is already archived in `openspec/changes/`; main spec should reflect truth |

## Data Flow

```
                   ┌──────────────────────────────┐
                   │   AdminConfiguracionPage.tsx  │
                   │   (React + TanStack Query)    │
                   └──────────┬───────────────────┘
                              │ GET/PUT /api/admin/configuracion
                              ▼
                   ┌──────────────────────────────┐
                   │   AdminConfiguracionController│
                   │   [Authorize(Roles="Admin")]  │
                   └──────┬───────────────────────┘
                          │ ISender.Send()
                          ▼
              ┌───────────────────────────┐
              │   MediatR → Handler       │
              │   (List/GetByClave/Upsert) │
              └──────────┬────────────────┘
                         │ Repository Interface
                         ▼
              ┌───────────────────────────┐
              │   ConfiguracionRepository │
              │   (EF Core → PostgreSQL)  │
              └───────────────────────────┘

Seed flow (startup):
  DataSeeder.SeedAsync()
    → if ConfiguracionesSistema empty
      → AddRange(NombreInstitucion, LogoUrl, MaxAdjuntosMB, EmailSoporte)
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `openspec/specs/admin-configuracion/spec.md` | Modify | Replace with delta spec (PUT route, DTO shape, seed data) |
| `ui/src/lib/api/admin/adminConfiguracionApi.ts` | Modify | Add `id`, `actualizadoEn` to `ConfiguracionDto`; make `descripcion` required in both DTO and UpsertData |
| `ui/src/pages/admin/AdminConfiguracionPage.tsx` | Modify | `table key` uses `id` instead of `clave`; add `actualizadoEn` to row display; pass required `descripcion` |
| `api/.../Infrastructure/Data/DataSeeder.cs` | Modify | Add ConfiguracionSistema seed block (4 entries, idempotent) |
| `api/.../Application.Tests/Admin/Configuracion/Queries/ListConfiguracion/ListConfiguracionQueryHandlerTests.cs` | Create | Handler test — returns entries |
| `api/.../Application.Tests/Admin/Configuracion/Queries/GetConfiguracion/GetConfiguracionQueryHandlerTests.cs` | Create | Handler test — returns entry / throws on missing |
| `api/.../Application.Tests/Admin/Configuracion/Commands/UpsertConfiguracion/UpsertConfiguracionCommandHandlerTests.cs` | Create | Handler test — creates new / updates existing |
| `api/.../Application.Tests/Admin/Configuracion/Commands/UpsertConfiguracion/UpsertConfiguracionCommandValidatorTests.cs` | Create | Validator test — rejects empty clave/valor |
| `api/.../Api.Tests/Controllers/AdminConfiguracionControllerTests.cs` | Create | Controller test — List, GetByClave (200/404), Upsert (200/400), [Authorize] attribute |
| `ui/src/pages/admin/AdminConfiguracionPage.test.tsx` | Create | UI test — renders entries, upsert flow, DTO alignment |
| `ui/src/pages/admin/__snapshots__/` | Create | Vitest snapshots (if snapshot testing used) |

## Interfaces / Contracts

### Frontend DTO (post-fix)

```typescript
// adminConfiguracionApi.ts
export interface ConfiguracionDto {
  id: string;
  clave: string;
  valor: string;
  descripcion: string;        // required (was optional)
  actualizadoEn: string;       // new
}

export interface UpsertConfiguracionData {
  clave: string;
  valor: string;
  descripcion: string;        // required (was optional)
}
```

### Seed data contract

```csharp
// DataSeeder.cs — seed values
("NombreInstitucion", "",        "Nombre de la institución")
("LogoUrl",           "",        "URL del logo institucional")
("MaxAdjuntosMB",     "10",      "Tamaño máximo de adjuntos en MB")
("EmailSoporte",      "",        "Correo de soporte técnico")
```

### Controller test pattern (follows `AdminDepartamentosControllerTests`)

```csharp
// Arrange
_mediatorMock
    .Setup(x => x.Send(It.IsAny<ListConfiguracionQuery>(), It.IsAny<CancellationToken>()))
    .ReturnsAsync(configDtos);

// Act
var result = await _controller.List(CancellationToken.None);

// Assert
var ok = result.Should().BeOfType<OkObjectResult>().Subject;
```

## Testing Strategy

| Layer | What to Cover | Approach |
|-------|---------------|----------|
| Handler (Application) | `ListConfiguracionQueryHandler` returns entries; `GetConfiguracionQueryHandler` returns entry / throws 404; `UpsertConfiguracionCommandHandler` creates new / updates existing | xUnit + Moq (`MockBehavior.Strict`), `FluentAssertions` — follows `ActivarDepartamentoCommandHandlerTests` pattern |
| Validator (Application) | `UpsertConfiguracionCommandValidator` — rejects empty Clave, empty Valor | `FluentValidation.TestHelper` — follows `CrearDepartamentoCommandValidatorTests` pattern |
| Controller (Api) | List returns 200; GetByClave returns 200 / 404; Upsert returns 200; `[Authorize]` attribute check for Administrador | Moq `IMediator`, direct controller instantiation — follows `AdminDepartamentosControllerTests` pattern |
| UI (Frontend) | Page renders entries from mock API; upsert mutation calls API with correct payload | Vitest + Testing Library, TanStack `QueryClientProvider` wrapper, API module mock — follows `AdminDepartamentosPage.test.tsx` pattern |

### Test file mapping (6 new files)

| Test File | Scenarios | Lines (est.) |
|-----------|-----------|-------------|
| `ListConfiguracionQueryHandlerTests.cs` | 1 — returns 3 entries | ~35 |
| `GetConfiguracionQueryHandlerTests.cs` | 2 — finds entry / throws on missing | ~55 |
| `UpsertConfiguracionCommandHandlerTests.cs` | 2 — creates new / updates existing | ~70 |
| `UpsertConfiguracionCommandValidatorTests.cs` | 2 — rejects empty clave / empty valor | ~35 |
| `AdminConfiguracionControllerTests.cs` | 6 — List, GetByClave×2, Upsert×2, Authorize attr | ~130 |
| `AdminConfiguracionPage.test.tsx` | 2 — renders entries / upsert payload | ~80 |

## Migration / Rollout

No migration required. Seed data is idempotent (checks `AnyAsync`). The frontend DTO changes are backwards-incompatible at compile time (TypeScript), but at runtime the backend already returns `id` and `actualizadoEn` — the current code simply ignores them. After this change, the frontend consumes them correctly.

**Rollback**: `git revert` the change commit. The delta spec is archived in `openspec/changes/`.

## Open Questions

None. All decisions are resolved by existing codebase conventions.

## Workload Estimate

| Layer | Files Modified | Files Created | Lines (est.) | Risk |
|-------|---------------|---------------|-------------|------|
| Spec | 1 | 0 | ~55 replacement | Low — delta already written |
| Frontend DTO | 1 | 0 | ~10 | Low — additive fields |
| Frontend Page | 1 | 0 | ~5 | Low — `key` change only |
| Seed data | 1 | 0 | ~25 | Low — follows existing pattern |
| Handler tests | 0 | 4 | ~195 | Low — established pattern |
| Controller tests | 0 | 1 | ~130 | Low — established pattern |
| UI tests | 0 | 1 | ~80 | Low — established pattern |
| **Total** | **4** | **6** | **~500** | **Low** |
