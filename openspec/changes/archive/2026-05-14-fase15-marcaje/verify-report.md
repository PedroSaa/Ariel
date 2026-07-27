## Verify Report: fase15-marcaje

### CRITICAL
- None.

### WARNING
- Review scope is still intentionally narrower than the broad spec wording: `api/DocFlow.Api/Controllers/MarcajesController.cs`, `ui/src/hooks/useMarcajes.ts`, `ui/src/routes/index.tsx`, and `ui/src/pages/marcajes/MarcajesEquipoPage.tsx` keep the review flow `Administrador`-only. That is SAFE for rollout, but `RRHH`/`Jefatura` remain out of scope until auth normalization exists.
- `openspec/changes/fase15-marcaje/migration-note.md` is still pending; this slice is verified without generating the real `marcajes` migration yet.
- The backend verify run still emits pre-existing warnings (`NU1603`, `CS8602`, `CS1998`). They did not fail runtime verification, but they are still maintenance debt.

### SUGGESTION
- Normalize role claims if the product really wants `RRHH`/`Jefatura` review later; right now the code is correct because it does NOT pretend unsupported RBAC exists.
- Generate and validate the deferred `marcajes` migration before broader rollout against PostgreSQL/SQL Server environments.
- Clean the unrelated package/compiler warnings so future verify runs stay signal-heavy.

### PASSED
- Relational repository verification is now GREEN. `dotnet test "DocFlow.sln" --filter "FullyQualifiedName~Marcaje"` passed `31/31` marcaje tests overall, including infrastructure `4/4`; that covers `GetResumenDepartamentoAsync_Should_Execute_With_Relational_Sqlite_Translation`, proving the sqlite-safe department summary query runs successfully on relational SQLite.
- The SQLite foreign-key regressions are gone. `api/DocFlow.Infrastructure.Tests/Repositories/MarcajeRepositoryTests.cs` passed the employee/date filter, department/date filter, paging, and relational translation tests under in-memory SQLite.
- Admin-only review flow is verified through runtime evidence plus source inspection: backend controller tests passed `8/8` with `GetResumenEquipo_Should_Require_Administrador_Role`, frontend tests passed `9/9` via `npx vitest run "src/pages/marcajes/__tests__/MarcajesPage.test.tsx"`, and the runtime-backed path is wired across `api/DocFlow.Api/Controllers/MarcajesController.cs`, `ui/src/lib/api/marcajes.ts`, `ui/src/hooks/useMarcajes.ts`, `ui/src/routes/index.tsx`, and `ui/src/pages/marcajes/MarcajesEquipoPage.tsx`.
- Self-service marcaje behavior remains healthy: backend domain tests passed `11/11`, application tests passed `8/8`, API tests passed `8/8`, and frontend marcajes tests cover loading, empty, today list, forbidden, admin entry visibility, and loaded admin summary states.
- No critical runtime failures remain in the verify focus area. Current execution evidence shows green backend marcaje coverage and green frontend marcajes coverage.

### Verdict
PASS WITH WARNINGS — final verify passes for `fase15-marcaje`: the sqlite-safe department summary query is proven under relational SQLite, the admin-only review flow is working end-to-end for the shipped scope, and no critical runtime failures remain.
