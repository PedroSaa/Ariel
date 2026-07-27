# Tasks: RRHH delivery foundation (fase13-rrhh)

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | 1,200-1,900 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR1 Shell+RBAC → PR2 Permisos+Horas extras → PR3 Licencias+Liquidaciones → PR4 Marcajes only if budget remains |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | RRHH shell, guards, role scope | PR 1 | Base = tracker branch; theme: `feat(rrhh-shell)` |
| 2 | Permisos + horas extras | PR 2 | Base = PR1 branch; theme: `feat(rrhh-workflows-core-1)` |
| 3 | Licencias + liquidaciones | PR 3 | Base = PR2 branch; theme: `feat(rrhh-workflows-core-2)` |
| 4 | Marcajes/control horario | PR 4 | Base = PR3 branch; theme: `feat(rrhh-time-attendance)`; defer if it expands scope |

## Phase 1: Foundation / RBAC

- [x] 1.1 Modify `api/DocFlow.Domain/Enums/RolUsuario.cs` and auth seed/config to add `RRHH` and `Jefatura`.
- [x] 1.2 Update `ui/src/components/templates/ProtectedRoute.tsx` and sidebar/nav visibility so non-RRHH users cannot see `/rrhh`.
- [x] 1.3 Create `ui/src/pages/rrhh/*` shell pages and wire `/rrhh` in `ui/src/routes/index.tsx`.
- [x] 1.4 Add tests for `/rrhh` allow/deny behavior and empty dashboard frame rendering.

## Phase 2: Permisos + Horas Extras

- [x] 2.1 Create `api/DocFlow.Domain/Entities/RRHH/Permiso*.cs` and `HorasExtra*.cs` with draft/pending/approved/rejected/cancelled transitions.
- [x] 2.2 Add `api/DocFlow.Application/RRHH/(Permisos|HorasExtras)/**` CQRS commands/queries, DTOs, and validators.
- [x] 2.3 Add EF mappings in `api/DocFlow.Infrastructure/Data/Configurations/RRHH/*.cs`, DbSets in `DocFlowDbContext.cs`, and DI registrations.
- [x] 2.4 Expose `api/DocFlow.Api/Controllers/RRHHController.cs` endpoints and UI pages/hooks under `ui/src/pages/rrhh/(permisos|horas-extras)`.
- [x] 2.5 Add handler/controller tests for state transitions, department-scoped authorization, and empty lists.

## Phase 3: Licencias + Liquidaciones

- [ ] 3.1 Create `Licencia*` and `Liquidacion*` domain entities/contracts with the same lifecycle and audit trail.
- [ ] 3.2 Add CQRS + validators for licencias list/detail/create/approve/reject and liquidaciones list/detail/register/release.
- [ ] 3.3 Extend API/UI routes and pages for `ui/src/pages/rrhh/(licencias|liquidaciones)` with detail views and deferred payroll actions hidden.
- [ ] 3.4 Add integration tests proving liquidaciones stay foundational and reporting/export scope is absent.

## Phase 4: Deferred Time Attendance

- [ ] 4.1 Only if PR1-3 stay under budget: add `Marcaje*` domain/application/API/UI under `api/DocFlow.*` and `ui/src/pages/rrhh/marcajes`.
- [ ] 4.2 Otherwise keep `rrhh-time-attendance` reserved for the next change and do not expose an MVP entry point.
- [ ] 4.3 Add a test proving no marcaje surface appears in the MVP when deferred.
