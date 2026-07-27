# Exploration: Admin Departamentos — Stabilization

## Current State

The Admin Departamentos module provides CRUD for departments with activar/desactivar toggle, restricted to Administrador role. The backend follows Clean Architecture (Controller → MediatR → Handler → Repository), but the frontend has a **critical HTTP verb drift** on activar/desactivar and other inconsistencies.

## Drift Analysis

### DRIFT #1 — CRITICAL: HTTP Verb for activar/desactivar

| Layer | Endpoint | Verb |
|-------|----------|:----:|
| Backend (`AdminDepartamentosController.cs`) | `/{id}/activar` | **PUT** |
| Backend (`AdminDepartamentosController.cs`) | `/{id}/desactivar` | **PUT** |
| Frontend (`adminDepartamentosApi.ts`) | `/{id}/activar` | **POST** ❌ |
| Frontend (`adminDepartamentosApi.ts`) | `/{id}/desactivar` | **POST** ❌ |
| Opensec spec | `/{id}/activar` | **PUT** ✅ |
| Other frontend modules (adminUsuarios, proveedores) | activar/desactivar | **PUT** ✅ |

The frontend sends POST but the backend expects PUT. This will result in **405 Method Not Allowed** errors at runtime.

### DRIFT #2 — MEDIUM: ActualizarDepartamentoData fields are optional

| Field | Backend (`ActualizarDepartamentoRequest`) | Frontend (`ActualizarDepartamentoData`) |
|-------|:---:|:---:|
| `nombre` | **Required** (`string`) | **Optional** (`string?`) ❌ |
| `codigo` | **Required** (`string`) | **Optional** (`string?`) ❌ |

If the frontend sends a partial object (e.g., only `nombre`), the backend FluentValidation will reject it because `codigo` will be null/empty → 400 error.

### DRIFT #3 — LOW: Missing `creadoEn` field on frontend DTO

Backend `DepartamentoAdminDto` includes `CreadoEn (DateTime)` but the frontend's `DepartamentoAdminDto` type omits it. The field IS being sent by the backend but the frontend ignores it (not a breaking change, but type inconsistency).

### DRIFT #4 — LOW: Missing `?activo=` filter in page UI

Backend supports `GET /api/admin/departamentos?activo=true|false` but the page component calls `getDepartamentos()` without any filter parameter, and there's no UI control to toggle active/inactive/all.

### DRIFT #5 — MEDIUM: Frontend form does not use React Hook Form + Zod

Project convention mandates React Hook Form + Zod for all forms. The departamentos page uses raw `useState` with uncontrolled inputs and no client-side validation.

### DRIFT #6 — LOW: No AutoMapper usage

Project convention uses AutoMapper profiles per feature. The departamentos module does manual mapping in every handler. Consistent behavior but deviates from the established pattern.

### DRIFT #7 — LOW: Unused `getDepartamento` endpoint

Backend has `GET /{id}` but the frontend never calls it. The `CreatedAtAction` in the controller references it (route exists via `nameof(GetById)`) but it's never invoked from the UI.

## Test Coverage

| Test Area | Exists? | Files |
|-----------|:-------:|-------|
| **Application Layer** | ❌ | Zero test files for any departamento handler/validator |
| **API Layer** | ❌ | Zero controller tests (compare: `AdminUsuariosControllerTests.cs` exists) |
| **UI Layer** | ❌ | Zero page/component tests (compare: `AdminUsuariosPage.test.tsx` exists) |

## Backend Contract

| Method | Route | Request | Response | Validator? | Test? |
|--------|-------|---------|----------|:----------:|:-----:|
| GET | `/api/admin/departamentos?activo` | Query: `activo` (bool?) | `200` + `DepartamentoAdminDto[]` | N/A | ❌ |
| GET | `/api/admin/departamentos/{id}` | Route: `id` (Guid) | `200` + `DepartamentoAdminDto` / `404` | N/A | ❌ |
| POST | `/api/admin/departamentos` | Body: `{ nombre, codigo }` | `201` + `DepartamentoAdminDto` / `400` / `409` | ✅ | ❌ |
| PUT | `/api/admin/departamentos/{id}` | Route+Body: `{ nombre, codigo }` | `200` / `400` / `404` / `409` | ✅ | ❌ |
| PUT | `/api/admin/departamentos/{id}/activar` | Route: `id` (Guid) | `200` / `404` | ❌ | ❌ |
| PUT | `/api/admin/departamentos/{id}/desactivar` | Route: `id` (Guid) | `200` / `404` | ❌ | ❌ |

## Frontend Contract

| Function | HTTP Verb | URL | Request | Response | Query Key |
|----------|:---------:|-----|---------|----------|:---------:|
| `getDepartamentos` | GET | `/admin/departamentos` | `activo?` (bool?) | `DepartamentoAdminDto[]` | `['admin-departamentos']` |
| `getDepartamento` | GET | `/admin/departamentos/{id}` | `id` (string) | `DepartamentoAdminDto` | — |
| `crearDepartamento` | POST | `/admin/departamentos` | `{ nombre, codigo }` | `DepartamentoAdminDto` | invalidated |
| `actualizarDepartamento` | PUT | `/admin/departamentos/{id}` | `{ nombre?, codigo? }` ❌ | `DepartamentoAdminDto` | invalidated |
| `activarDepartamento` | **POST** ❌ | `/admin/departamentos/{id}/activar` | `id` (string) | `void` | invalidated |
| `desactivarDepartamento` | **POST** ❌ | `/admin/departamentos/{id}/desactivar` | `id` (string) | `void` | invalidated |

## Affected Files

### Backend — to add/update tests
- `api/DocFlow.Application.Tests/Admin/Departamentos/Queries/ListDepartamentos/ListDepartamentosQueryHandlerTests.cs` — missing
- `api/DocFlow.Application.Tests/Admin/Departamentos/Queries/GetDepartamento/GetDepartamentoQueryHandlerTests.cs` — missing
- `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/CrearDepartamento/CrearDepartamentoCommandHandlerTests.cs` — missing
- `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/CrearDepartamento/CrearDepartamentoCommandValidatorTests.cs` — missing
- `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/ActualizarDepartamento/ActualizarDepartamentoCommandHandlerTests.cs` — missing
- `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/ActualizarDepartamento/ActualizarDepartamentoCommandValidatorTests.cs` — missing
- `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/ActivarDepartamento/ActivarDepartamentoCommandHandlerTests.cs` — missing
- `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/DesactivarDepartamento/DesactivarDepartamentoCommandHandlerTests.cs` — missing
- `api/DocFlow.Api.Tests/Controllers/AdminDepartamentosControllerTests.cs` — missing

### Frontend — to fix
- `ui/src/lib/api/admin/adminDepartamentosApi.ts` — fix verb drift (POST→PUT), fix optional fields, add `creadoEn`
- `ui/src/pages/admin/AdminDepartamentosPage.tsx` — add `activo` filter, refactor form to RHF+Zod
- `ui/src/pages/admin/AdminDepartamentosPage.test.tsx` — missing

### Specs — minor update
- `openspec/specs/admin-departamentos/spec.md` — backend matches spec, no change needed on contract

## Risk Assessment

| Risk | Severity | Impact |
|------|:--------:|--------|
| activar/desactivar returns 405 at runtime | **High** | Feature broken — admin cannot toggle departments |
| actualizar with partial body fails with 400 | **Medium** | Undefined behavior if frontend sends partial data |
| Missing tests for all 6 handlers + 1 controller | **Medium** | No regression safety net |
| No UI form validation | **Low** | Backend catches invalid data, but UX is poor |
| React Hook Form not used (convention drift) | **Low** | Inconsistency with project standards |

**Estimated affected files:** 14 (9 new test files + 2 frontend fixes + 1 UI test + 1 route file + 1 spec)

## Recommendation — Stabilization Order

1. **Fix the verb drift** — Change `http.post` → `http.put` in `adminDepartamentosApi.ts` for `activarDepartamento` and `desactivarDepartamento` (2 lines, zero risk)
2. **Fix the update request type** — Change `ActualizarDepartamentoData` fields from optional to required. Update the `actualizarMut` call site to use the correct type. (low risk, follows existing pattern)
3. **Add `creadoEn` to frontend type** — Add field to `DepartamentoAdminDto` interface for type completeness
4. **Add Application layer tests** — 8 test files following the proven pattern from existing handler tests
5. **Add API controller tests** — 1 test file following `AdminUsuariosControllerTests.cs` pattern
6. **Add UI page tests** — 1 test file following `AdminUsuariosPage.test.tsx` pattern
7. **Refactor page to use React Hook Form + Zod** — Conform to project standards
8. **Add `?activo=` filter UI** — Minor enhancement

Ready for Proposal: **Yes**
