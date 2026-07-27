# Proposal: fase15-marcaje

## Intent

Deliver an MVP for standalone `marcajes`, NOT full `control-horario`, so employees can register attendance and authorized staff can review it without taking on hour-calculation complexity.

## Scope

### In Scope
- `Marcaje` module with `Entrada`/`Salida`, server-side timestamp, optional location, and employee ownership.
- `POST /api/marcajes`, `GET /api/marcajes/hoy`, and paged `GET /api/marcajes/historial` for the authenticated employee.
- Department-based team summary for MVP, because `Usuario.DepartamentoId` is the only real team relation today.
- Minimal RRHH/jefatura review flow for employee/day lookup if RBAC is available in time.
- UI routes/pages to make existing `/marcajes` navigation functional.

### Out of Scope
- Full `control-horario` domain.
- Export, reporting, hour calculations, auto overtime approval, geofencing, rich attendance dashboard.
- Shift planning, pause/absence flows, and broader attendance analytics.

## Capabilities

### New Capabilities
- `marcajes`: Self-service attendance registration and department-scoped team review MVP.

### Modified Capabilities
- `ui-layout-system`: Navigation placeholders for `/marcajes` must resolve to working routes/pages.

## Approach

Implement `marcajes` as an isolated backend/frontend slice following existing `FirmaTicket` patterns: domain entity + repository, MediatR command/query handlers, thin REST controller, EF persistence, and React pages/hooks. Team visibility in MVP is filtered by department, not by hierarchy. If real `RRHH` and `Jefatura` roles are not introduced now, the review endpoints remain a dependency and SHALL be delivered in a follow-up RBAC change before broader rollout.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `api/DocFlow.Domain` | New | `Marcaje`, enum/value rules, repository contract |
| `api/DocFlow.Application` | New | Register/query use cases and paged DTOs |
| `api/DocFlow.Infrastructure` | New | DbSet, mappings, repository, DI |
| `api/DocFlow.Api` | Modified | `/api/marcajes` endpoints and RBAC wiring |
| `ui/src/routes` + layout/pages | Modified | Working `/marcajes` routes and MVP screens |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Missing real `RRHH`/`Jefatura` roles | High | Treat as explicit dependency or add roles first |
| Role-string drift in auth | High | Normalize claims from `RolUsuario` before new authorization |
| MVP scope creep toward `control-horario` | Medium | Keep proposal/specs restricted to standalone `marcajes` |

## Rollback Plan

Disable `marcajes` routes/endpoints, revert schema additions, and keep navigation hidden until RBAC and routes are stable.

## Dependencies

- Decision to add real `RRHH` and `Jefatura` roles now, or accept them as a prerequisite follow-up.
- Existing JWT/auth flow must expose consistent role claims.
- Department data in `Usuario.DepartamentoId` must be usable for MVP filtering.

## Success Criteria

- [ ] Employees can register `Entrada`/`Salida` and see today/history views.
- [ ] MVP team summary is department-based and does not assume hierarchy.
- [ ] Proposal/specs clearly defer `control-horario` and all advanced attendance features.
- [ ] Review access is either backed by real `RRHH`/`Jefatura` roles or blocked behind the documented dependency.
