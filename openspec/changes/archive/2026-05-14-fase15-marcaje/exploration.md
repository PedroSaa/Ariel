## Exploration: marcaje

### Current State
There is no real `Marcaje`, `ControlHorario`, `rrhh/marcajes`, `/api/marcajes`, or `/api/control-horario` implementation in the codebase today. What exists is documentation and planning only: `api/AGENTS.md`, `api/ERD.md`, `specs.md`, `ui/specs.md`, and the existing OpenSpec change artifacts.

The RRHH patterns requested for reuse (`Permiso`, `HorasExtra`, `Licencia`, `Liquidacion`) also do not exist as code yet, so they cannot be copied directly. The closest real backend pattern is `FirmaTicket`: domain entity + CQRS handlers + repository + thin controller + paged DTOs.

On the UI, `ui/src/components/templates/AppLayout.tsx` already shows `/rrhh` and `/marcajes` navigation entries, but `ui/src/routes/index.tsx` defines neither route. So there are placeholder links, not working pages.

For authorization, JWT roles come from `RolUsuario.ToString()` in `api/DocFlow.Api/Controllers/AuthController.cs`. The enum only has `Administrador`, `Usuario`, `Operador`, `MinistroDeFe`, `Receptor`, and `Firmante`; there is no `RRHH` or `Jefatura`. Also, existing code already shows role-string drift: `FirmasController` uses `MinistroFe`, while the enum/auth token value is `MinistroDeFe`.

For team scope, the only existing relation is `Usuario.DepartamentoId`. There is no jefe-equipo model, so “jefatura can view team summary” can only be approximated in MVP through department-based filtering unless a new hierarchy model is introduced.

### Affected Areas
- `api/DocFlow.Api/Controllers/AuthController.cs` — source of JWT role claims and current-user ID pattern.
- `api/DocFlow.Domain/Enums/RolUsuario.cs` — missing `RRHH`/`Jefatura` roles.
- `api/DocFlow.Domain/Entities/Usuario.cs` — `DepartamentoId` is the only current team linkage.
- `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` — no `Marcajes`/`ControlHorario` sets exist.
- `api/DocFlow.Infrastructure/DependencyInjection.cs` — no RRHH/marcaje repositories or services are registered.
- `api/DocFlow.Api/Controllers/FirmasController.cs` — best reusable thin-controller + `[Authorize(Roles=...)]` pattern.
- `api/DocFlow.Application/Firmas/Queries/GetHistorialFirmas/GetHistorialFirmasQuery.cs` — reusable paged query/handler pattern.
- `api/DocFlow.Application/Firmas/DTOs/FirmasDtos.cs` — existing `PagedResult<T>` to reuse.
- `api/DocFlow.Infrastructure/Repositories/FirmaTicketRepository.cs` — reusable filtered/paged repository pattern.
- `ui/src/components/templates/AppLayout.tsx` — existing placeholder nav entries for RRHH/marcajes.
- `ui/src/routes/index.tsx` — missing RRHH/marcajes route definitions.
- `ui/src/components/molecules/UserSearchSelect.tsx` and `api/DocFlow.Api/Controllers/CatalogosController.cs` — existing user selector/catalog path for employee filters.

### Approaches
1. **Standalone marcajes MVP** — implement only `/api/marcajes` and UI pages for self-registration, today history, personal history, and a department-based team summary.
   - Pros: Fits the requested MVP, matches existing CQRS/controller/repository patterns, avoids premature hour-calculation complexity.
   - Cons: “Jefatura” remains a business rule gap because the project has no real jefatura role or team hierarchy yet.
   - Effort: Medium

2. **Full control-horario model** — align with `specs.md`/`ERD.md` and introduce richer concepts now (`/api/control-horario`, methods, GPS/geofence, dashboard, exports, broader `TipoMarcaje`).
   - Pros: Closer to the long-term product documents and avoids later reshaping of the domain.
   - Cons: Clearly exceeds the requested MVP and depends on missing RBAC/team design decisions.
   - Effort: High

### Recommendation
Use approach 1. Create `Marcaje` as a small standalone module with `Entrada`/`Salida`, server-side timestamp, optional ubicación, self queries, and a jefatura summary limited by `DepartamentoId`. Keep `ControlHorario` out of scope for now and treat the richer ERD/spec model as future expansion, not current contract.

### Risks
- `RRHH` and `Jefatura` do not exist in `RolUsuario`, so proposal/apply must define whether MVP uses new real roles or temporary string-claim guards.
- Existing role naming already drifts (`MinistroFe` vs `MinistroDeFe`), so copying string-based authorization blindly is risky.
- Product docs describe a richer marcaje domain (`Pausa`, `Ausencia`, `HoraExtra`, GPS/geocerca, export, dashboard), which can conflict with a narrow MVP unless the proposal explicitly narrows scope.
- `/rrhh` and `/marcajes` are visible in navigation today but have no routes/pages, so partial delivery can leave broken UX if routing is not completed together.

### Ready for Proposal
Yes — if the proposal explicitly decides RBAC for `Jefatura/RRHH` and states that team summary is department-based in MVP.
