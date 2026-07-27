# Proposal: RRHH delivery foundation (fase13-rrhh)

## Intent

Ship RRHH as the next intranet/back-office delivery with a usable shell and core workflow entry points, while keeping advanced payroll/reporting/public-portal work out of the MVP.

## Scope

### In Scope
- RRHH shell: `/rrhh` entry, navigation, empty states, shared dashboard frame.
- Core workflows: permisos/ausencias, horas extras, licencias, liquidaciones foundations.
- RBAC expansion for RRHH/Jefatura access and route/API guards.
- Control horario/marcajes only if it fits the first chain; otherwise it follows the foundation.

### Out of Scope
- Advanced payroll integrations, exports, and reporting.
- Notifications beyond essential seams.
- Employee master-data admin.
- Public-portal exposure, biometric/geofence extras.

## Capabilities

### New Capabilities
- `rrhh-shell`: RRHH app shell, routes, and dashboard frame.
- `rrhh-workflows-core`: permisos, ausencias, horas extras, licencias, liquidaciones list/detail/create/approve foundations.
- `rrhh-rbac-extension`: RRHH/Jefatura role expansion and authorization guards.
- `rrhh-time-attendance`: marcajes/control horario basics, if admitted by chain budget.

### Modified Capabilities
- None.

## Approach

Use `delivery_strategy=auto-chain` with four reviewable slices:
1. Shell + RBAC + shared RRHH layout.
2. Permisos + horas extras.
3. Licencias + liquidaciones.
4. Marcajes + control horario, only after the foundation if slice 1 is already full.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `ui/src/routes/index.tsx` | Modified | Add RRHH route tree. |
| `ui/src/components/templates/AppLayout.tsx` | Modified | Wire RRHH navigation/visibility. |
| `ui/src/pages/rrhh/*` | New | Shell and workflow pages. |
| `api/DocFlow.Domain/Enums/RolUsuario.cs` | Modified | Add RRHH/Jefatura roles. |
| `api/DocFlow.Application/RRHH/*` | New | Use cases and workflow orchestration. |
| `api/DocFlow.Infrastructure/Data/*` | Modified | Seed/DbContext support for RRHH. |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| RBAC expansion widens the auth surface | Medium | Keep role checks centralized and slice 1 small. |
| RRHH may need employee data beyond `Usuario` | Medium | Reuse existing `Usuario`/`Departamento` first; defer master-data admin. |
| Time-attendance exceeds budget | Medium | Keep marcajes/control horario as a later chain unless it stays tiny. |

## Rollback Plan

Remove RRHH routes/pages, revert RRHH role/seed changes, and roll back any RRHH migrations or endpoint registrations.

## Dependencies

- Existing auth/RBAC and `Usuario`/`Departamento` seed data.
- The RRHH behavior already defined in `specs.md`, `api/specs.md`, and `ui/specs.md`.

## Success Criteria

- [ ] `/rrhh` is reachable only by authorized RRHH roles.
- [ ] Permisos, horas extras, licencias, and liquidaciones have working MVP entry points.
- [ ] Chain 1 stays reviewable; marcajes/control horario only joins if it does not blow the budget.
- [ ] No advanced payroll/export/reporting/portal scope leaks into MVP.
