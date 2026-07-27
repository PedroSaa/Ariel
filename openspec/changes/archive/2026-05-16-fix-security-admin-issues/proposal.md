# Proposal: Fix Security Admin Issues

## Intent

Fix four specific issues identified during a Security & Admin audit. These are small, well-understood corrections — no new features, no redesigns.

## Scope

### In Scope
- Fix mock drift in `LoginPage.test.tsx` (uses `token` instead of `accessToken`)
- Add missing `AdminAuditoriaControllerTests.cs` following existing admin controller test patterns
- Add missing `AdminAuditoriaPage.test.tsx` following existing admin page test patterns
- Fix spec drift in `admin-configuracion/spec.md` where `descripcion` is specified as required in `UpsertConfiguracionData` but both backend and frontend treat it as optional

### Out of Scope
- Any new admin features or endpoints
- Changes to production behavior of auth, auditoria, or configuracion modules
- Additional test coverage beyond the four listed items

## Capabilities

### New Capabilities
- None.

### Modified Capabilities
- `admin-configuracion`: `descripcion` in `UpsertConfiguracionData` SHALL be optional (`string?`), matching current backend (`UpsertConfiguracionCommand.Descripcion` is `string?`) and frontend implementation.

## Approach

Four independent fixes, each requiring its own file change:

1. **LoginPage.test.tsx** — One-line change: `token` → `accessToken` at line 95.
2. **AdminAuditoriaControllerTests.cs** — New file following `AdminDepartamentosControllerTests.cs` pattern. Mock `IMediator`, test List (200), List with filters, GetById (200), GetById (404), and `[Authorize(Roles = "Administrador")]` attribute.
3. **AdminAuditoriaPage.test.tsx** — New file following `AdminIntegracionesPage.test.tsx` pattern. Mock `getAuditoria` from `adminAuditoriaApi`, render with `QueryClientProvider`, assert table renders data and pagination controls exist.
4. **admin-configuracion spec** — Update `descripcion` from required to optional in `UpsertConfiguracionData` spec scenario. No code change needed — code is correct.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `ui/src/pages/LoginPage.test.tsx` | Modified | Fix mock key name |
| `api/DocFlow.Api.Tests/Controllers/AdminAuditoriaControllerTests.cs` | Created | Controller unit tests |
| `ui/src/pages/admin/AdminAuditoriaPage.test.tsx` | Created | Page component tests |
| `openspec/specs/admin-configuracion/spec.md` | Modified | Align descripcion spec with code |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| None significant | Low | All changes are self-contained, no production behavior affected |

## Rollback Plan

Revert the four file changes individually. Each fix is independent — no cascading impact.

## Dependencies

None.

## Success Criteria

- [ ] `LoginPage.test.tsx` passes with corrected mock key
- [ ] `AdminAuditoriaControllerTests.cs` covers List (200, filtered), GetById (200, 404), and authorize attribute
- [ ] `AdminAuditoriaPage.test.tsx` verifies data rendering and pagination controls
- [ ] `admin-configuracion/spec.md` reflects `descripcion` as optional in `UpsertConfiguracionData`
