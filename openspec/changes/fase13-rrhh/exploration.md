# Exploration: fase13-rrhh

### Current State
- The specs already define RRHH end-to-end in `specs.md`, `api/specs.md`, and `ui/specs.md`:
  - permisos / vacaciones
  - horas extras
  - licencias
  - liquidaciones
  - marcajes
  - control horario
  - dashboard RRHH
- In code, RRHH is mostly **not implemented yet**.
  - Frontend: only the sidebar link exists in `ui/src/components/templates/AppLayout.tsx`; no `RRHHPage` or RRHH route is wired in `ui/src/routes/index.tsx`.
  - Backend: there is no `RRHH` folder under `api/DocFlow.Application`, no RRHH entities in `api/DocFlow.Domain`, and no RRHH DbSets/configurations in `api/DocFlow.Infrastructure`.
- Existing shared primitives that RRHH can reuse:
  - `Usuario` + `Departamento` already exist and are seeded in `api/DocFlow.Infrastructure/Data/DataSeeder.cs`.
  - Auth/RBAC exists, but `RolUsuario` has no `RRHH` or `Jefatura` role yet.
  - Notifications currently exist only for OIRS (`IOirsNotificationDispatcher` + stub); there is no RRHH notification dispatcher.
- Public portal interaction is **not** defined for RRHH in the specs, so baseline should treat RRHH as intranet/admin-only unless a later spec adds citizen-facing flows.

### Affected Areas
- `specs.md`, `api/specs.md`, `ui/specs.md` — source specs for RRHH and marcaje behavior.
- `ui/src/components/templates/AppLayout.tsx` — RRHH menu entry already present, but it points to an unimplemented area.
- `ui/src/routes/index.tsx` — missing `/rrhh` and `/marcajes` routes.
- `ui/src/pages/*` — no RRHH pages yet.
- `api/DocFlow.Domain/Entities/Usuario.cs` — current identity model is user-centric, not employee-centric.
- `api/DocFlow.Domain/Enums/RolUsuario.cs` — missing RRHH/Jefatura roles.
- `api/DocFlow.Infrastructure/Data/DataSeeder.cs` — seeds a RRHH department, which can anchor the first slice.
- `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` — no RRHH DbSets yet.
- `api/DocFlow.Infrastructure/DependencyInjection.cs` — no RRHH service registrations.

### Approaches
1. **Workflows-first baseline** — implement RRHH in vertical slices that map to the spec but stay small enough for `auto-chain`.
   - Pros: reviewable slices, easier to ship value early, avoids a giant first PR.
   - Cons: requires careful contract decisions up front.
   - Effort: High

2. **Data-model-first baseline** — first add all RRHH entities, enums, repositories, DbSets, and then wire UI/API flows.
   - Pros: strong foundation and fewer later schema surprises.
   - Cons: large blast radius, weak user-visible value until later slices.
   - Effort: High

### Recommendation
Use the **workflows-first baseline** and split delivery into `auto-chain` slices:
1. **Foundation slice**: add RRHH routes/pages/shell, extend roles, decide employee identity reuse (`Usuario` vs new `Funcionario` profile), add RRHH menu guards and basic dashboard frame.
2. **Permisos + horas extras slice**: same approval/history pattern, shared validators, shared RRHH list/detail/new screens.
3. **Licencias + liquidaciones slice**: document-heavy flows; keep liquidaciones MVP to upload/register + history, defer mass signing automation if it grows too large.
4. **Marcajes + control horario slice**: time punches, today/history, desktop control, and dashboard KPIs as read models.

MVP should include: **permisos, horas extras, licencias, marcajes/control horario basics, and a thin dashboard**. Defer: **advanced liquidaciones automation, richer analytics/dashboard widgets, public portal exposure, biometric/geofence extras, and deep notification fan-out**.

### Risks
- `RolUsuario` does not yet model RRHH/Jefatura, so permission work needs an auth/RBAC extension.
- The codebase has no employee master beyond `Usuario`, so RRHH may need a new employee profile or a deliberate reuse decision.
- RRHH notifications are not wired; only OIRS has a dispatcher pattern today.
- `ui/routes/index.tsx` currently has no RRHH route, so the nav item is dead until routing lands.

### Ready for Proposal
Yes — baseline is clear enough for proposal. The next step should turn this into a scoped RRHH change proposal with the first slice defined around identity/roles + permisos/horas extras.
