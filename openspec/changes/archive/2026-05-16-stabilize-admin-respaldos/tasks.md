# Tasks: Stabilize Admin Respaldos

## Task 1 — Fix frontend API DTO + URL

**File**: `ui/src/lib/api/admin/adminRespaldosApi.ts`
**Scope**: Frontend API client

**Changes**:
1. Add `tamanioBytes: number` and `ruta: string` to the `RespaldoDto` interface.
2. Change `triggerRespaldo()` POST URL from `'/admin/respaldos'` to `'/admin/respaldos/trigger'`.

**Lines**: ~5 modified
**Verification**: TypeScript compiles; `RespaldoDto` now matches the backend record shape.

---

## Task 2 — Add Tamaño and Ruta columns to page table

**File**: `ui/src/pages/admin/AdminRespaldosPage.tsx`
**Scope**: Frontend page

**Changes**:
1. Add `<th>Tamaño</th>` and `<th>Ruta</th>` table headers.
2. Add `<td>` cells rendering `r.tamanioBytes` (formatted as KB/MB) and `r.ruta`.
3. Update empty-state `colSpan` from 3 to 5.

**Lines**: ~12 modified
**Verification**: Page renders the two new columns; `colSpan` stays in sync.

---

## Task 3 — TriggerRespaldoCommandHandler unit tests

**File**: `api/DocFlow.Application.Tests/Admin/Respaldos/Commands/TriggerRespaldo/TriggerRespaldoCommandHandlerTests.cs` (NEW)
**Scope**: Backend Application tests

**Test scenarios**:
1. `Should_Create_Respaldo_With_Generated_Name` — verifies `Nombre` starts with "Respaldo-"
2. `Should_Save_Respaldo_And_Return_Dto_With_All_Fields` — verifies `TamanioBytes`, `Ruta`, `Estado` in DTO

**Pattern**: `Mock<IRespaldoRepository>(Strict)` → new handler → `Handle()` → FluentAssertions.

**Lines**: ~40

---

## Task 4 — ListRespaldosQueryHandler unit tests

**File**: `api/DocFlow.Application.Tests/Admin/Respaldos/Queries/ListRespaldos/ListRespaldosQueryHandlerTests.cs` (NEW)
**Scope**: Backend Application tests

**Test scenarios**:
1. `Should_Return_All_Respaldos_As_Dtos` — seeds 2 entities, asserts 2 DTOs with all fields
2. `Should_Return_Empty_List_When_No_Respaldos` — empty repo → empty result

**Pattern**: `Mock<IRespaldoRepository>(Strict)` → new handler → `Handle()` → FluentAssertions.

**Lines**: ~40

---

## Task 5 — AdminRespaldosController unit tests

**File**: `api/DocFlow.Api.Tests/Controllers/AdminRespaldosControllerTests.cs` (NEW)
**Scope**: Backend API tests

**Test scenarios**:
1. `Trigger_Should_Return_201_Created_With_RespaldoDto`
2. `List_Should_Return_200_Ok_With_RespaldoList`
3. `Controller_Should_Have_AuthorizeAttribute_With_AdministradorRole`

**Pattern**: `Mock<IMediator>` → new controller → FluentAssertions on `IActionResult`.
Includes `[Authorize(Roles = "Administrador")]` attribute reflection check.

**Lines**: ~50

---

## Task 6 — AdminRespaldosPage UI tests

**File**: `ui/src/pages/admin/AdminRespaldosPage.test.tsx` (NEW)
**Scope**: Frontend page test

**Test scenarios**:
1. `renders the backup list from API data` — verifies nombre, estado, fecha, y las nuevas columnas
2. `triggers a backup when button is clicked` — mock `triggerRespaldo`, click button, verify API called

**Pattern**: `vi.mock('../../lib/api/admin/adminRespaldosApi')` → `QueryClientProvider` wrapper →
`render`, `screen.findByText`, `userEvent.click`.

**Lines**: ~60

---

## Review Workload Forecast

**Decision needed before apply**: No
**Chained PRs recommended**: No
**400-line budget risk**: Low

**Estimated total**: ~155 lines (5 modified + ~190 new = well under 400-line threshold).
Single PR is appropriate for this scope.
