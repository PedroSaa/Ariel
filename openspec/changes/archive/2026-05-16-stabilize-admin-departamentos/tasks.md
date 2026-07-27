# Tasks: Stabilize Admin Departamentos

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~1050 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR 1 → PR 2 → PR 3 (feature-branch-chain) |
| Delivery strategy | auto-chain |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Base Branch |
|------|------|-----------|-------------|
| 1 | Fix broken API verbs/types + New DELETE endpoint + Controller & UI tests | PR 1 | feature/tracker branch |
| 2 | Application layer handler & validator tests + DELETE handler tests (~10 files) | PR 2 | PR 1 branch |
| 3 | RHF+Zod form refactor + activo filter UI | PR 3 | PR 2 branch |

---

## Phase 1: Fix Broken Behavior + New DELETE Endpoint + API/UI Tests (PR 1 — ~450 lines)

### Backend: New DELETE Endpoint
- [ ] **T-001a**: Create `EliminarDepartamentoCommand.cs` — record with `Guid Id`
- [ ] **T-001b**: Create `EliminarDepartamentoCommandHandler.cs` — validate exists → validate no users → delete via repo
- [ ] **T-001c**: Create `EliminarDepartamentoCommandValidator.cs` — validate Id not empty
- [ ] **T-001d**: Add `DELETE /api/admin/departamentos/{id}` to controller — return 204/404/409

### Frontend: Fix Drifts + Delete API
- [ ] **T-002a**: `adminDepartamentosApi.ts` — change `http.post`→`http.put` for activar/desactivar; make `ActualizarDepartamentoData.nombre`/`codigo` required (`string` not `string?`); add `creadoEn: string` to `DepartamentoAdminDto`; add `eliminarDepartamento(id)` with `http.delete`
- [ ] **T-002b**: `AdminDepartamentosPage.tsx` — add delete button per row with confirmation dialog and 409 error handling

### Tests
- [ ] **T-003**: Create `api/DocFlow.Api.Tests/Controllers/AdminDepartamentosControllerTests.cs` — 9 test scenarios (200/404 for activar/desactivar, 204/404/409 for delete, list returns 200, controller has `[Authorize(Roles="Administrador")]`)
- [ ] **T-004**: Create `ui/src/pages/admin/AdminDepartamentosPage.test.tsx` — render fixture data, spy-based verb tests for activar/desactivar PUT, delete button renders

## Phase 2: Application Layer Tests (PR 2 — ~480 lines)

- [ ] **T-004**: Create `ListDepartamentosQueryHandlerTests.cs` — returns filtered list by activo, returns all when activo=null
- [ ] **T-005**: Create `GetDepartamentoQueryHandlerTests.cs` — returns dto, throws KeyNotFoundException
- [ ] **T-006**: Create `CrearDepartamentoCommandHandlerTests.cs` — creates and returns dto, throws on duplicate codigo
- [ ] **T-007**: Create `CrearDepartamentoCommandValidatorTests.cs` — rejects empty nombre/codigo, accepts valid, rejects over max length
- [ ] **T-008**: Create `ActualizarDepartamentoCommandHandlerTests.cs` — updates fields, throws 404 on missing, throws 409 on codigo conflict
- [ ] **T-009**: Create `ActualizarDepartamentoCommandValidatorTests.cs` — rejects empty, accepts valid, rejects over max length
- [ ] **T-010**: Create `ActivarDepartamentoCommandHandlerTests.cs` — activates and persists, throws 404 on missing
- [ ] **T-011**: Create `DesactivarDepartamentoCommandHandlerTests.cs` — deactivates and persists, throws 404 on missing
- [ ] **T-012**: Create `EliminarDepartamentoCommandHandlerTests.cs` — deletes when no users, throws 409 when has users, throws 404 on missing
- [ ] **T-013**: Create `EliminarDepartamentoCommandValidatorTests.cs` — rejects empty Id, accepts valid Id

## Phase 3: Convention Alignment (PR 3 — ~170 lines)

- [ ] **T-014**: `AdminDepartamentosPage.tsx` — refactor create/edit modal form to RHF+Zod: Zod schema for nombre/codigo, `useForm<DepartamentoFormData>` with zodResolver, `reset()` on edit, RHF `handleSubmit(onValid)` replacing raw submit
- [ ] **T-015**: `AdminDepartamentosPage.tsx` — add `<select>` activo filter (Todos/Activos/Inactivos), update `queryKey` to `['admin-departamentos', activoFilter]`, pass filter to `getDepartamentos(activoFilter)`
