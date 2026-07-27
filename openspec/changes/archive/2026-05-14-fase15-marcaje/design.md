# Design: fase15-marcaje

## Technical Approach

Ship `marcajes` as a small attendance slice, not `control-horario`: one immutable record per mark, self-service endpoints first, and department-scoped review only where auth truly supports it. Follow existing `Firmas` patterns: Domain entity + repository, MediatR handlers, thin controller, EF configuration, React page/hooks split.

## Architecture Decisions

| Decision | Choice | Alternatives considered | Rationale |
|---|---|---|---|
| `Marcaje` shape | `Id`, `EmpleadoId`, `Tipo`, `FechaHora`, `FechaLocal`, `DepartamentoId`, `Ubicacion?`, `CreadoEn`, `RegistradoPor` | Fewer fields, or deriving department on read | Matches spec, keeps audit/context, and avoids future joins for department summary. |
| `FechaHora` ownership | Server-side only, stored UTC; `FechaLocal` also computed server-side from app timezone | Client timestamp, or derive local day at query time | MVP-safe against clock tampering and easier cross-DB day filtering. |
| `TipoMarcaje` enum | `Entrada = 0`, `Salida = 1` in domain, persisted as string | Flags or extra values (`Pausa`, `Colacion`) | Spec allows only two values; anything else is scope creep. |
| Duplicate consecutive rule | Enforced in Application handler using last mark lookup | Entity rule or DB unique constraint | Needs repository state; entity should stay creation-focused. |
| Review capability | `Admin` always supported; `RRHH`/`Jefatura` only if claims/roles exist consistently | Pretend capability exists in UI/API | Safer rollout; avoids broken authorization promises. |

## Data Flow

```text
UI /marcajes -> POST /api/marcajes -> RegistrarMarcajeCommand
                   -> validate active employee + department + last mark
                   -> Marcaje.Registrar(...serverTime...)
                   -> IMarcajeRepository.AddAsync

UI /marcajes + /marcajes/hoy -> GET hoy/historial -> query handlers -> repository -> DTOs
UI /marcajes/equipo (optional) -> GET equipo/resumen -> role gate + department filter
```

## File Changes

| File | Action | Description |
|---|---|---|
| `api/DocFlow.Domain/Entities/Marcaje.cs` | Create | Immutable attendance entity with factory `Registrar`. |
| `api/DocFlow.Domain/Enums/TipoMarcaje.cs` | Create | Two-value enum only. |
| `api/DocFlow.Domain/Interfaces/IMarcajeRepository.cs` | Create | Registration/history/summary contracts. |
| `api/DocFlow.Application/Marcajes/**` | Create | Commands, queries, DTOs, validators. |
| `api/DocFlow.Infrastructure/Data/Configurations/MarcajeConfiguration.cs` | Create | EF mapping and indexes. |
| `api/DocFlow.Infrastructure/Repositories/MarcajeRepository.cs` | Create | EF implementation for self-service and team summary reads. |
| `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` | Modify | Add `DbSet<Marcaje>`. |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modify | Register `IMarcajeRepository`. |
| `api/DocFlow.Api/Controllers/MarcajesController.cs` | Create | Thin REST endpoints and auth gating. |
| `ui/src/types/marcajes.ts` | Create | DTO and request types. |
| `ui/src/lib/api/marcajes.ts` / `ui/src/hooks/useMarcajes.ts` | Create | Typed API calls and TanStack Query hooks. |
| `ui/src/pages/marcajes/*` | Create | Self-service, today, and optional team summary pages/views. |
| `ui/src/routes/index.tsx` / `ui/src/components/templates/ProtectedRoute.tsx` | Modify | Add routes and role-aware gating. |

## Interfaces / Contracts

```csharp
public class Marcaje {
    public Guid Id { get; }
    public Guid EmpleadoId { get; }
    public TipoMarcaje Tipo { get; }
    public DateTime FechaHora { get; }      // UTC, server generated
    public DateOnly FechaLocal { get; }     // server generated local day
    public Guid DepartamentoId { get; }
    public string? Ubicacion { get; }
    public DateTime CreadoEn { get; }
    public Guid RegistradoPor { get; }
}

public interface IMarcajeRepository {
    Task AddAsync(Marcaje marcaje, CancellationToken ct = default);
    Task<Marcaje?> GetUltimoPorEmpleadoAsync(Guid empleadoId, CancellationToken ct = default);
    Task<IReadOnlyList<Marcaje>> GetHoyPorEmpleadoAsync(Guid empleadoId, DateOnly fechaLocal, CancellationToken ct = default);
    Task<(IReadOnlyList<Marcaje> Items, int Total)> GetHistorialPorEmpleadoAsync(Guid empleadoId, int pagina, int tamanoPagina, CancellationToken ct = default);
    Task<(IReadOnlyList<ResumenDepartamentoMarcaje> Items, int Total)> GetResumenDepartamentoAsync(Guid departamentoId, DateOnly fechaLocal, int pagina, int tamanoPagina, CancellationToken ct = default);
}
```

Controller shape:
- `POST /api/marcajes`
- `GET /api/marcajes/hoy`
- `GET /api/marcajes/historial?pageNumber=&pageSize=`
- `GET /api/marcajes/equipo/resumen?fecha=` optional, role-gated
- `GET /api/marcajes/equipo/empleados/{empleadoId}?fecha=` optional follow-up if review detail is enabled

UI split:
- `/marcajes`: landing/self-service with register actions and history shortcut
- `/marcajes/hoy`: focused today list
- `/marcajes/equipo`: optional privileged summary route

## EF Mapping

Table `docflow.marcajes`, snake_case columns. Persist `Tipo` as string (`entrada`/`salida` casing normalized by converter or enum name), `FechaLocal` as `date`, `FechaHora`/`CreadoEn` as UTC timestamps, FK to `usuarios(id)`, and indexes on `(empleado_id, fecha_local)`, `(departamento_id, fecha_local)`, and `(empleado_id, fecha_hora desc)`.

## Testing Strategy

| Layer | What to Test | Approach |
|---|---|---|
| Unit | Entity creation, validator rules, duplicate-consecutive rejection | xUnit + Moq on command/query handlers |
| Integration | EF filters for today/history/department summary | repository tests against test DB provider |
| API | 201/200/403/422 mapping and route auth | controller/WebApplicationFactory tests |
| UI | loading/empty/forbidden states and role-gated nav | Vitest + Testing Library |

## Migration / Rollout

Add one `marcajes` table; no data migration required. Hide `/marcajes/equipo` unless backend auth confirms review capability.

## Open Questions

- [ ] Confirm application timezone source for `FechaLocal` (recommended: single configured zone such as `America/Santiago`).
- [ ] Normalize role claims before rollout: the repo already shows drift risk (`RolUsuario.MinistroDeFe` vs controller/UI string `MinistroFe`). Treat this as a general auth warning for new `RRHH`/`Jefatura` gates too.
