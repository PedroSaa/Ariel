# Design: Stabilize Admin Respaldos

## Technical Approach

The backend already implements the correct contract — `tamanioBytes`, `ruta` in `RespaldoDto`, and the
`POST /admin/respaldos/trigger` route. The frontend has **drifted**: its TypeScript interface omits the two
new fields and the old `POST /admin/respaldos` URL. This change realigns the frontend with the backend
and adds missing test coverage at all layers.

## Architecture Decisions

### Fix trigger URL in frontend API

**Choice**: Change the URL string in `triggerRespaldo()` from `/admin/respaldos` to `/admin/respaldos/trigger`.
**Alternatives considered**: Keep the old URL and add a server redirect — adds indirection with no benefit.
**Rationale**: The backend already exposes the correct route. The frontend was never updated when
REQ-RES-01 was implemented server-side. One-line change restores contract alignment.

### Add `tamanioBytes` and `ruta` to frontend DTO

**Choice**: Add `tamanioBytes: number` and `ruta: string` to the `RespaldoDto` interface.
**Alternatives considered**: Generate types from OpenAPI — would require adding a Swagger code-gen step;
out of scope for a ~150-line stabilization.
**Rationale**: The page already consumes `RespaldoDto[]`. Adding two scalar fields is the minimal
change to type-sync with the backend `RespaldoDto` record. No new columns in the table unless the
page actually needs them (currently unused, but the data is available).

### Handler tests use Moq + FluentAssertions (existing pattern)

**Choice**: Follow the exact pattern from `AdminConfiguracion` handler tests.
**Rationale**: Consistency. The project's `Application.Tests` uses `MockBehavior.Strict` repositories
and `FluentAssertions` for assertions. New tests should be indistinguishable from existing ones.

### Controller test mocks `IMediator`, not `WebApplicationFactory`

**Choice**: Unit-test the controller in isolation with a mocked mediator.
**Alternatives considered**: Integration test via `WebApplicationFactory` — heavier, slower, and
out of scope for a module with no DB schema changes.
**Rationale**: Matches all existing `Api.Tests/Controllers/*` patterns. The controller is a thin
MediatR proxy; mocking the mediator proves routing + auth + response types.

## Data Flow

```
User clicks "Generar Respaldo"
         │
         ▼
AdminRespaldosPage.tsx
  ── triggerRespaldo() ──► POST /api/admin/respaldos/trigger
                                │
                                ▼
                         AdminRespaldosController.Trigger()
                                │  _mediator.Send(TriggerRespaldoCommand)
                                ▼
                         TriggerRespaldoCommandHandler
                                │  _repo.AddAsync(respaldo)
                                ▼
                         RespaldoDto (id, nombre, fecha, tamanioBytes, estado, ruta)
                                │
                                ▼ (HTTP 201 Created)
                         React Query cache invalidation
                                │
                                ▼ (refetch GET /api/admin/respaldos)
                         Table renders respaldos
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `ui/src/lib/api/admin/adminRespaldosApi.ts` | Modify | Add `tamanioBytes` + `ruta` to DTO; fix trigger URL to `/trigger` |
| `ui/src/pages/admin/AdminRespaldosPage.tsx` | Modify | Add `Tamaño` and `Ruta` columns to the table |
| `api/DocFlow.Application.Tests/Admin/Respaldos/Commands/TriggerRespaldo/TriggerRespaldoCommandHandlerTests.cs` | Create | Handler unit tests |
| `api/DocFlow.Application.Tests/Admin/Respaldos/Queries/ListRespaldos/ListRespaldosQueryHandlerTests.cs` | Create | Handler unit tests |
| `api/DocFlow.Api.Tests/Controllers/AdminRespaldosControllerTests.cs` | Create | Controller unit tests |
| `ui/src/pages/admin/AdminRespaldosPage.test.tsx` | Create | UI page tests |

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Handler (Trigger) | Command creates respaldo with generated name, saves, returns full DTO | Moq repo → call `Handle()` → assert `RespaldoDto` fields |
| Handler (List) | Query returns all respaldos; returns empty list when none exist | Moq repo → call `Handle()` → assert `IReadOnlyList<RespaldoDto>` |
| Controller | Actions return correct status codes; `[Authorize]` attribute present | Mock `IMediator` → call action → assert `201 Created` / `200 OK` |
| UI Page | Data renders in table; trigger button calls API and invalidates cache | Mock API module → render with `QueryClientProvider` → assert rendered fields |

## Migration / Rollout

No migration required. All changes are additive or corrective — no schema, no data, no config.

## Open Questions

None.
