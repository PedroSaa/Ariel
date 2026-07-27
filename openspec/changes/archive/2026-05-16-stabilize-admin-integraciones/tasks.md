# Tasks: Stabilize Admin Integraciones

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~400-480 |
| 400-line budget risk | Medium |
| Chained PRs recommended | Yes |
| Suggested split | PR 1 (Foundation + UI, ~120 lines) → PR 2 (Backend tests, ~340 lines) |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: Medium

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Type fix + seed data + UI modal + UI tests | PR 1 | ~120 lines; base = feature/tracker branch |
| 2 | Handler + validator + controller tests | PR 2 | ~340 lines; base = PR 1 branch |

## Phase 1: Foundation — Types & Seed Data

- [ ] 1.1 Change `ActualizarIntegracionData.baseUrl` from `?string` to `string` in `ui/src/lib/api/admin/adminIntegracionesApi.ts`
- [ ] 1.2 Update `api/.../Infrastructure/Data/DataSeeder.cs` — replace empty ApiKey with realistic keys (`sk_docdigital_test`, `sk_firmagob_test`, `sk_sii_test`) and set `activo=true` for DocDigital, FirmaGob, SII

## Phase 2: UI Modal Enhancement

- [ ] 2.1 Add Toggle form field for `activo` in edit modal on `ui/src/pages/admin/AdminIntegracionesPage.tsx`
- [ ] 2.2 Init `formData.activo` from `integracion.activo` in `openEdit()`; include `formData.activo` in `handleSave()` PUT body

## Phase 3: Backend Tests

- [ ] 3.1 Create `api/DocFlow.Application.Tests/Admin/Integraciones/Queries/ListIntegraciones/ListIntegracionesQueryHandlerTests.cs` — 2 tests: returns all, returns empty
- [ ] 3.2 Create `api/DocFlow.Application.Tests/Admin/Integraciones/Queries/GetIntegracion/GetIntegracionQueryHandlerTests.cs` — 2 tests: found, not found
- [ ] 3.3 Create `api/DocFlow.Application.Tests/Admin/Integraciones/Commands/ActualizarIntegracion/ActualizarIntegracionCommandHandlerTests.cs` — 3 tests: update all fields, keep ApiKey if empty, not found
- [ ] 3.4 Create `api/DocFlow.Application.Tests/Admin/Integraciones/Commands/ActualizarIntegracion/ActualizarIntegracionCommandValidatorTests.cs` — 2 tests: valid command passes, empty BaseUrl fails
- [ ] 3.5 Create `api/DocFlow.Api.Tests/Controllers/AdminIntegracionesControllerTests.cs` — 5 tests: list 200, get 200, get 404, put 200, [Authorize] reflection for 403

## Phase 4: Frontend Tests

- [ ] 4.1 Create `ui/src/pages/admin/AdminIntegracionesPage.test.tsx` — 2+ tests: render integration list, open edit modal + toggle activo + submit mutation
