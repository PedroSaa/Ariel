# Apply Progress: RRHH delivery foundation (fase13-rrhh)

## Current Slice

PR1 — shell + RBAC foundation

## Completed

- [x] 1.1 Modify `api/DocFlow.Domain/Enums/RolUsuario.cs` and auth seed/config to add `RRHH` and `Jefatura`.
- [x] 1.2 Update `ui/src/components/templates/ProtectedRoute.tsx` and sidebar/nav visibility so non-RRHH users cannot see `/rrhh`.
- [x] 1.3 Create `ui/src/pages/rrhh/*` shell pages and wire `/rrhh` in `ui/src/routes/index.tsx`.
- [x] 1.4 Add tests for `/rrhh` allow/deny behavior and empty dashboard frame rendering.

## Notes

- RRHH and Jefatura are now seeded as demo users and allowed through the shell gate.
- Marcajes/control horario stays out of this slice on purpose.

## Status

Ready for the next chained slice.
