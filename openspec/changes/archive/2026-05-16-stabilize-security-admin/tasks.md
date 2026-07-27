# Tasks: Stabilize Security and Administration

## Review Workload Forecast

| Field | Value |
|---|---|
| Estimated changed lines | 650-900 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR 1 auth backend → PR 2 auth/profile UI → PR 3 admin UI + route cleanup |
| Delivery strategy | auto-chain |
| Chain strategy | pending |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: pending
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|---|---|---|---|
| 1 | Canonical auth contract in API/Application | PR 1 | Include backend tests; standalone contract slice |
| 2 | Refresh flow + `/perfil` consolidation in UI | PR 2 | Depends on PR 1 contract |
| 3 | Admin usuarios client parity and UI tests | PR 3 | Depends on PR 1; keep `admin-departamentos` out |

## Phase 1: Backend auth contract

- [x] 1.1 RED: Add failing tests in `api/DocFlow.Application.Tests/Auth/LoginCommandHandlerTests.cs` and `RefreshTokenCommandHandlerTests.cs` for `{ accessToken, refreshToken, user }`, safe `401`, and canonical `user` fields.
- [x] 1.2 GREEN: Update `api/DocFlow.Application/Auth/DTOs/LoginResultDto.cs`, `UsuarioDto.cs`, `Commands/Login/LoginCommand.cs`, `Commands/RefreshToken/RefreshTokenCommand.cs`, `Queries/GetCurrentUser/GetCurrentUserQuery.cs`, and `Queries/GetProfile/GetProfileQueryHandler.cs` to emit one auth/profile shape.
- [x] 1.3 REFACTOR: Extract shared auth-user mapping in `api/DocFlow.Application/Auth/*` so login, refresh, `/me`, and `/profile` stop duplicating DTO assembly.
- [x] 1.4 RED: Add failing controller tests in `api/DocFlow.Api.Tests/Controllers/AuthControllerTests.cs` for login, refresh, logout, `/me`, and `PUT /api/auth/profile` contract parity.
- [x] 1.5 GREEN: Update `api/DocFlow.Api/Controllers/AuthController.cs` plus `Commands/UpdateProfile/*` and `Commands/ChangePassword/*` so profile update returns `UsuarioDto` and password change invalidates refresh sessions.

## Phase 2: Frontend auth and profile flow

- [x] 2.1 RED: Add failing tests in `ui/src/contexts/AuthContext.test.tsx` and `ui/src/lib/http.test.ts` for token rotation, 401 refresh replay, and logout on failed refresh.
- [x] 2.2 GREEN: Update `ui/src/types/auth.ts`, `ui/src/contexts/AuthContext.tsx`, `ui/src/lib/http.ts`, and `ui/src/lib/api/auth.ts` to store `accessToken` + `refreshToken`, consume canonical `user`, and centralize refresh retry.
- [x] 2.3 RED: Extend `ui/src/pages/ProfilePage.test.tsx` for `/perfil` canonical data, profile update session sync, and post-password-change logout/refresh invalidation behavior.
- [x] 2.4 GREEN: Update `ui/src/pages/ProfilePage.tsx`, `ui/src/pages/LoginPage.tsx`, and `ui/src/lib/validations/auth.ts` to use the canonical contract without page-local auth drift.

## Phase 3: Admin usuarios alignment

- [x] 3.1 RED: Add failing tests in `api/DocFlow.Api.Tests/Controllers/AdminUsuariosControllerTests.cs` and `ui/src/pages/admin/AdminUsuariosPage.test.tsx` for `PUT` activar/desactivar, paging `{ items, total, page, totalPaginas }`, and `Administrador`-only access.
- [x] 3.2 GREEN: Update `ui/src/lib/api/admin/adminUsuariosApi.ts` and `ui/src/pages/admin/AdminUsuariosPage.tsx` to match backend verbs, params, DTO names, and nullable `departamentoId`; if department data blocks forms, record it as dependency instead of adding `admin-departamentos`.
- [x] 3.3 REFACTOR: Normalize admin query keys and form payload builders in `ui/src/pages/admin/AdminUsuariosPage.tsx` so create/edit/reset flows share one canonical DTO adapter.

## Phase 4: Route cleanup and verification

- [x] 4.1 RED: Add routing coverage in `ui/src/routes/index.auth.test.tsx` proving only `/perfil` is reachable and duplicate profile surface is not active.
- [x] 4.2 GREEN: Update `ui/src/routes/index.tsx`, delete `ui/src/pages/PerfilPage.tsx`, and fix imports/tests to keep `ProfilePage.tsx` as the sole profile surface.
- [x] 4.3 Verify: run `dotnet test api/DocFlow.sln`, `npm --prefix ui exec vitest run`, and `npm --prefix ui exec tsc -b` before `sdd-apply` closes the change slice.
