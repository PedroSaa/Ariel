# Design: RRHH delivery foundation (fase13-rrhh)

## Technical Approach

Use a **workflows-first, vertical-slice** implementation. RRHH will reuse the existing `Usuario` + `Departamento` model for identity and scope, and each workflow will live as its own RRHH aggregate/module: permisos, horas extras, licencias, liquidaciones, and marcajes. The first slice ships the shell, RBAC expansion, and thin dashboard; the rest follow as reviewable chains.

**Anti-scope:** no employee master-data admin, no payroll/export/reporting engine, no portal exposure, no biometric/geofence, and no deep notification fan-out.

## Architecture Decisions

| Decision | Choice | Alternatives considered | Rationale |
|---|---|---|---|
| Employee identity | Reuse `Usuario`/`Departamento` | Add new `Funcionario` profile | Keeps the first release small and avoids duplicating auth/catalog data. |
| RBAC | Add `RRHH` + `Jefatura` to `RolUsuario`, guard with shared role checks | Full policy engine from day 1 | Current code already uses role claims; string-based role expansion is the lowest-risk path. Department scoping stays in handlers. |
| Workflow boundaries | Separate aggregates per process | One monolithic `RrhhSolicitud` | Each workflow has different lifecycle/validation; separate roots keep CQRS handlers and migrations reviewable. |
| Notifications | Add seam only (`IRrhhNotificationDispatcher`) | Build full async notification fan-out | Specs keep notifications out of MVP; a seam lets approvals emit events later without coupling now. |

## Data Flow

UI shell/page → API controller → MediatR command/query → aggregate/repository → EF Core mapping → DB

    RRHH page ──→ RRHHController ──→ Command/Query Handler ──→ Repository ──→ Tables
         │                                                              │
         └────────────── dashboard/list/read DTOs ◄─────────────────────┘

### API surface (MVP)
- `GET /api/rrhh/dashboard`
- `GET|POST /api/rrhh/permisos`
- `GET /api/rrhh/permisos/{id}` / `POST /{id}/aprobar` / `POST /{id}/rechazar`
- Same shape for `horas-extras`, `licencias`, `liquidaciones`
- `GET /api/marcajes/*` only if the first chain admits it

### Frontend shell/routes (MVP)
- `/rrhh` dashboard shell with cards/shortcuts.
- Child routes: `/rrhh/permisos`, `/rrhh/horas-extras`, `/rrhh/licencias`, `/rrhh/liquidaciones`.
- `/rrhh/marcajes` only if chain budget allows.
- `ProtectedRoute` must reject non-authorized roles before rendering the shell.

## File Changes

| File | Action | Description |
|---|---|---|
| `api/DocFlow.Domain/Enums/RolUsuario.cs` | Modify | Add `RRHH` and `Jefatura`. |
| `api/DocFlow.Application/RRHH/**` | Create | CQRS commands/queries, DTOs, validators, shared workflow services. |
| `api/DocFlow.Domain/Entities/RRHH/**` | Create | Separate aggregates for permisos, horas extras, licencias, liquidaciones, marcajes. |
| `api/DocFlow.Domain/Interfaces/IRrhh*Repository.cs` | Create | Per-aggregate repository contracts plus dashboard read contract. |
| `api/DocFlow.Infrastructure/Data/Configurations/RRHH/*.cs` | Create | EF Core mappings, owned history collections, indexes, snake_case tables. |
| `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` | Modify | Add RRHH DbSets. |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modify | Register RRHH repositories and dispatcher stub. |
| `api/DocFlow.Api/Controllers/RRHHController.cs` | Create | Thin REST surface over MediatR. |
| `api/DocFlow.Api/Controllers/MarcajesController.cs` | Create | Optional time-attendance surface. |
| `ui/src/routes/index.tsx` | Modify | Wire `/rrhh/*` routes. |
| `ui/src/components/templates/ProtectedRoute.tsx` | Modify | Add role-aware access gate. |
| `ui/src/pages/rrhh/*` | Create | Shell and workflow pages. |

## Interfaces / Contracts

- Commands/queries follow existing CQRS style: one file per operation, validator beside handler, DTOs flat.
- Expected RRHH operations:
  - `Crear/Listar/Obtener/Aprobar/RechazarPermiso`
  - `Crear/Listar/Obtener/Aprobar/RechazarHorasExtra`
  - `Crear/Listar/Obtener/Aprobar/RechazarLicencia`
  - `Registrar/Listar/Obtener/LiberarLiquidacion`
  - `Registrar/ConsultarMarcaje`, `ListarMarcajesHoy`, `ListarHistorialMarcajes`
- Dashboard read model should be a separate query contract so counters do not pollute write handlers.

## Testing Strategy

| Layer | What to test | Approach |
|---|---|---|
| Unit | state transitions, role/dept authorization, validators | xUnit + Moq over handlers and aggregates |
| Integration | controller → MediatR → EF mappings | WebApplicationFactory + real DbContext |
| E2E | shell navigation, route gating, basic CRUD flows | UI tests over `/rrhh/*` pages |

## Migration / Rollout

Add one migration for RRHH tables and role seed updates. No data backfill beyond existing users/departments. Ship in chained PRs; if `marcajes` exceeds budget, keep it out of the first delivery.

## Open Questions

- [ ] Does `marcajes` enter the first chain, or stay as the final RRHH slice?
- [ ] Should liquidaciones MVP include PDF generation, or only registry/list/detail/approval?
