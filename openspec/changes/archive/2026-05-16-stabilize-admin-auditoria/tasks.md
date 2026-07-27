# Tasks: Stabilize Admin Auditoría

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~180–250 |
| 400-line budget risk | Low |
| Chained PRs recommended | No (under budget) |
| Suggested split | PR 1 (fix) → PR 2 (tests) |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

Decision needed before apply: No
Chained PRs recommended: No
Chain strategy: feature-branch-chain
400-line budget risk: Low

### Suggested Work Units

| Unit | Goal | Likely PR | Base Branch |
|------|------|-----------|-------------|
| 1 | Backend shared type + import updates + frontend fixes | PR 1 | feature/tracker |
| 2 | Handler unit tests (xUnit+Moq) | PR 2 | PR 1 branch |

## Phase 1: Foundation

- [x] 1.1 Create `api/DocFlow.Application/Common/PagedResult<T>` record (mirror of existing Usuarios DTOs version)
- [x] 1.2 Create `ui/src/types/api.ts` — export shared `PagedResult<T> { items, total, page, totalPaginas }`

## Phase 2: Backend Import Updates

- [x] 2.1 Update `using` in `ListUsuariosQuery.cs` → `DocFlow.Application.Common` (kept existing `Admin.Usuarios.DTOs` for `UsuarioAdminDto`). **Note**: `GetUsuarioQuery.cs` and `CrearUsuarioCommand.cs` don't use `PagedResult` — their import is unchanged (still `Admin.Usuarios.DTOs` for `UsuarioAdminDto`).
- [x] 2.2 Update `using` in `ListAuditoriaQuery.cs` → `DocFlow.Application.Common`
- [x] 2.3 Update `using` in `AdminUsuariosController.cs` + `AdminAuditoriaController.cs` → `DocFlow.Application.Common`
- [x] 2.4 Update `using` in `AdminUsuariosControllerTests.cs` → `DocFlow.Application.Common`
- [x] 2.5 Delete `Admin/Usuarios/DTOs/PagedResult.cs` — replaced by shared type

## Phase 3: Frontend Fixes

- [x] 3.1 `adminAuditoriaApi.ts`: remove inline PagedResult, import from `types/api.ts`, fix fields (`totalCount→total`, `pageNumber→page`, `pageSize→totalPaginas`), add `detalle?: string` to `RegistroAuditoriaDto`
- [x] 3.2 `adminUsuariosApi.ts`: remove inline PagedResult, import from `types/api.ts`, drop canonical-paging JSDoc
- [x] 3.3 `AdminAuditoriaPage.tsx`: `data.totalCount` → `data.total`, next guard `page * 20 >= data.totalCount` → `page >= data.totalPaginas`

## Phase 4: Handler Tests

- [x] 4.1 Create `ListAuditoriaQueryHandlerTests.cs` (xUnit+Moq, strict): list with filters returns filtered, empty list returns `total=0`
- [x] 4.2 Create `GetAuditoriaQueryHandlerTests.cs` (xUnit+Moq, strict): existing id returns DTO, missing id throws `KeyNotFoundException`
