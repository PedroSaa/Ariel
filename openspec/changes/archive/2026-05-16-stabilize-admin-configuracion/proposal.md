# Proposal: Stabilize Admin Configuración

## Intent

Remove drift between spec, backend, frontend, and tests for the Admin Configuración module. Current state has a misaligned spec, mismatched frontend DTOs, zero test coverage, and missing seed data — risks regression and confusion for new contributors.

## Scope

### In Scope
- Fix spec: PUT endpoint URL, response DTO shape, seed requirements
- Align frontend `ConfiguracionDto` with backend (add `id`, `actualizadoEn`; make `descripcion` required)
- Add Application handler tests (xUnit + Moq)
- Add Controller integration tests (WebApplicationFactory)
- Add UI component/hook tests (Vitest + Testing Library)
- Add seed data for 4 default entries on startup

### Out of Scope
- New features (delete, bulk edit, filtering/search)
- Other admin modules (usuarios, roles, departamentos)
- Backend architecture changes (repository pattern, EF config)

## Capabilities

### New Capabilities
- None

### Modified Capabilities
- `admin-configuracion`: Spec-level corrections — PUT endpoint uses body not url, frontend DTO shape includes all backend fields, seed data requirements formalized

## Approach

1. **Correct spec**: Update `openspec/specs/admin-configuracion/spec.md` — PUT route to body, DTO shape to include id/actualizadoEn, descripcion as required
2. **Fix frontend DTO**: Add `id: string`, `actualizadoEn: string`; remove `?` from `descripcion` in `adminConfiguracionApi.ts`
3. **Add tests**: Handler tests for Upsert, List, GetByClave; Controller tests via WebApplicationFactory; UI tests for AdminConfiguracionPage
4. **Add seed data**: IConfiguracionRepository + seed in `DocFlow.Infrastructure` for NombreInstitucion, LogoUrl, MaxAdjuntosMB, EmailSoporte

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `openspec/specs/admin-configuracion/spec.md` | Modified | Fix PUT route, DTO shape, seed data spec |
| `ui/src/lib/api/admin/adminConfiguracionApi.ts` | Modified | Align DTO with backend fields |
| `ui/src/pages/admin/AdminConfiguracionPage.tsx` | Minor | Handle new DTO fields (id, actualizadoEn) |
| `api/**/Admin/Configuracion/**` | New tests | Handler + Controller tests |
| `api/**/Infrastructure/**/Seed/` | New | Seed data for 4 default entries |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Frontend DTO changes break UI at runtime | Low | TanStack Query cache invalidates on mutation; `descripcion` consumed via `??` already defensive |
| Seed data duplicates on re-run | Low | Use `EnsureCreated` or idempotent upsert in seed logic |

## Rollback Plan

- `git revert` the change commit (single commit per PR slice)
- Revert `spec.md` to previous revision
- Revert frontend DTO changes
- Seed data removed by reverting `Infrastructure` seed file

## Dependencies

- Existing `UpsertConfiguracionCommand` handler (already working — tests only)

## Success Criteria

- [ ] Spec corrected and reviewed (PUT route, DTO shape, seed)
- [ ] Frontend DTOs match backend shape (no TS strict errors)
- [ ] Handler tests pass (Upsert, List, GetByClave)
- [ ] Controller integration tests pass
- [ ] UI tests render and interact correctly
- [ ] Seed data present on fresh database startup
