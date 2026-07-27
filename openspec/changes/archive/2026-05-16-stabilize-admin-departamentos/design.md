# Design: Stabilize Admin Departamentos

## Technical Approach

Backend is the contract owner — 6 of 7 identified drifts are frontend-only plus one backend addition. Fix in 3 slices: (1) correct HTTP verbs and types in the API layer + add new DELETE endpoint, (2) add regression safety nets at Application, API, and UI layers, (3) conform the page to project conventions (RHF+Zod, activo filter). **No DB or config changes. One new backend endpoint: DELETE.**

## DELETE Endpoint — New Backend Addition

One exception to "no backend changes": the missing DELETE endpoint for departamentos. This is a genuine gap — the module has activate/deactivate but no way to remove a department that was created by mistake.

### Business Rule
"Un departamento con usuarios asignados no se puede eliminar." The backend DTO already exposes `TotalUsuarios` — the handler validates this before deleting.

### Implementation

**Backend** — Application layer:
- New `EliminarDepartamentoCommand(Guid Id)` + Handler
- Handler checks `repo.GetByIdAsync(id)` → throws `KeyNotFoundException` if missing
- Handler checks `departamento.Usuarios.Any()` or `TotalUsuarios > 0` → throws `InvalidOperationException` with message
- New `EliminarDepartamentoCommandValidator` (empty, just validates `Id` is not empty)

**Backend** — Controller:
- `DELETE /api/admin/departamentos/{id}` → `204 No Content` on success, `404` on missing, `409` on has-users

**Frontend** — API:
- `eliminarDepartamento(id: string): Promise<void>` → `http.delete(...)`

**Frontend** — Page:
- Delete button per row (shows confirmation dialog)
- On 409 error: show toast with server message

## Architecture Decisions

### Decision: Backend contract is immutable
| Option | Tradeoff | Decision |
|--------|----------|----------|
| Fix backend to match frontend | Rewrites proven code; breaks other consumers | ❌ Rejected |
| Fix frontend to match backend | 7 localized changes, zero regression risk | ✅ **Chosen** |

### Decision: Test pattern per layer
| Layer | Pattern Reference | Tooling |
|-------|------------------|---------|
| Application handlers | `ActivarProveedorHandlerTests` | Moq + FluentAssertions |
| Application validators | `CrearProveedorValidatorTests` | FluentValidation.TestHelper |
| API controller | `AdminUsuariosControllerTests` | Moq + FluentAssertions |
| UI page | `AdminUsuariosPage.test.tsx` | Vitest + Testing Library + spies |

### Decision: RHF+Zod before activo filter
The form refactor touches the modal logic. Adding the filter is trivial afterward. **Order**: API fixes → tests → form refactor → filter.

## Slice 1 — Fix Broken Behavior

### File: `ui/src/lib/api/admin/adminDepartamentosApi.ts`

| What | Old | New |
|------|-----|-----|
| `activarDepartamento` verb | `http.post(...)` | `http.put(...)` |
| `desactivarDepartamento` verb | `http.post(...)` | `http.put(...)` |
| `ActualizarDepartamentoData.nombre` | `string?` | `string` |
| `ActualizarDepartamentoData.codigo` | `string?` | `string` |
| `DepartamentoAdminDto` | missing `creadoEn` | add `creadoEn: string` |

**Critical fix** (2 char changes: `post`→`put` on lines 44, 48):
```typescript
// Before
await http.post(`/admin/departamentos/${id}/activar`);
// After
await http.put(`/admin/departamentos/${id}/activar`);
```

**No regression risk**: backend doesn't change. Other pages using this module's types get stricter contracts.

### File: `ui/src/pages/admin/AdminDepartamentosPage.tsx`

**Impact from API changes**:
- Remove `Partial<>` wrapper on `actualizarMut` mutationFn's body (now uses `ActualizarDepartamentoData` directly, not `Partial<CrearDepartamentoData>`)
- The `handleSubmit` already casts `formData as CrearDepartamentoData` — type-safe via RHF+Zod after Slice 3

## Slice 2 — Test Coverage

### Application Handler Tests (8 files, `api/DocFlow.Application.Tests/Admin/Departamentos/`)

Each handler test file follows the pattern: mock repository + instantiate handler + arrange/act/assert with FluentAssertions.

| Handler | Test File | Key Scenarios |
|---------|-----------|---------------|
| `ListDepartamentosQueryHandler` | `.../Queries/ListDepartamentos/ListDepartamentosQueryHandlerTests` | Returns filtered list by activo; returns all when activo=null |
| `GetDepartamentoQueryHandler` | `.../Queries/GetDepartamento/GetDepartamentoQueryHandlerTests` | Returns dto; throws KeyNotFoundException |
| `CrearDepartamentoCommandHandler` | `.../Commands/CrearDepartamento/CrearDepartamentoCommandHandlerTests` | Creates and returns dto; throws on duplicate codigo |
| `CrearDepartamentoCommandValidator` | `.../Commands/CrearDepartamento/CrearDepartamentoCommandValidatorTests` | Rejects empty nombre/codigo; accepts valid; rejects over max length |
| `ActualizarDepartamentoCommandHandler` | `.../Commands/ActualizarDepartamento/ActualizarDepartamentoCommandHandlerTests` | Updates; throws 404 on missing; throws 409 on codigo conflict |
| `ActualizarDepartamentoCommandValidator` | `.../Commands/ActualizarDepartamento/ActualizarDepartamentoCommandValidatorTests` | Rejects empty; accepts valid; rejects over max length |
| `ActivarDepartamentoCommandHandler` | `.../Commands/ActivarDepartamento/ActivarDepartamentoCommandHandlerTests` | Activates and persists; throws 404 on missing |
| `DesactivarDepartamentoCommandHandler` | `.../Commands/DesactivarDepartamento/DesactivarDepartamentoCommandHandlerTests` | Deactivates and persists; throws 404 on missing |

**Handler test structure** (ref: `ActivarProveedorHandlerTests`):
```csharp
// Arrange
_repoMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
    .ReturnsAsync(entity);
// Act
await _handler.Handle(cmd, CancellationToken.None);
// Assert
entity.Activo.Should().Be(expected);
_repoMock.Verify(r => r.UpdateAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
```

**Validator test structure** (ref: `CrearProveedorValidatorTests`):
```csharp
var result = _validator.TestValidate(cmd);
result.ShouldNotHaveAnyValidationErrors();
result.ShouldHaveValidationErrorFor(x => x.Nombre);
```

### API Controller Tests (1 file: `api/DocFlow.Api.Tests/Controllers/AdminDepartamentosControllerTests.cs`)

| Scenario | Setup | Assertion |
|----------|-------|-----------|
| List returns 200 | Mediator returns list | `OkObjectResult` with dto list |
| Activar returns 200 | Mediator completes | `OkResult` |
| Activar returns 404 | Mediator throws KeyNotFoundException | `NotFoundObjectResult` |
| Desactivar returns 200 | Mediator completes | `OkResult` |
| Desactivar returns 404 | Mediator throws KeyNotFoundException | `NotFoundObjectResult` |
| Controller has `[Authorize]` | Inspect type attributes | Roles = "Administrador" |

### UI Page Tests (1 file: `ui/src/pages/admin/AdminDepartamentosPage.test.tsx`)

Tests follow `AdminUsuariosPage.test.tsx` pattern:
- **Mock**: `vi.mock()` the entire `adminDepartamentosApi` module
- **Render**: wrap with `QueryClientProvider` (retry: false)
- **Fixture**: 2 departments (one active, one inactive) returning plain `DepartamentoAdminDto[]`
- **Scenarios**:
  - Page renders department names from API data
  - `activarDepartamento` calls `http.put` (spy-based — same spy pattern as usuarios test)
  - `desactivarDepartamento` calls `http.put` (spy-based)

## Slice 3 — Convention Alignment

### RHF+Zod Form Refactor

**Component tree** (unchanged structure, new form internals):
```
AdminDepartamentosPage
  ├── Header ("Departamentos" + "+ Crear Departamento" button)
  ├── ActivoFilter (new — selects null | true | false)
  ├── Table (departments list, as-is)
  └── Modal (replace useState with RHF+Zod)
       ├── RHF <form>
       │   ├── FormField (nombre)
       │   ├── FormField (codigo)
       │   └── Buttons (Cancelar / Guardar)
       └── (no structural change to modal backdrop)
```

**Zod schema**:
```typescript
const departamentoSchema = z.object({
  nombre: z.string().min(1, 'El nombre es obligatorio').max(200),
  codigo: z.string().min(1, 'El código es obligatorio').max(20),
});
type DepartamentoFormData = z.infer<typeof departamentoSchema>;
```

**Usage**: `useForm<DepartamentoFormData>({ resolver: zodResolver(departamentoSchema) })`. On edit mode, `reset(departamento)` pre-fills. `handleSubmit(onValidSubmit)` replaces the raw `handleSubmit` function.

### Activo Filter

**UI**: `<select>` dropdown with 3 options: `Todos` (null), `Activos` (true), `Inactivos` (false). Placed above the table, after the header row.

**State**: `const [activoFilter, setActivoFilter] = useState<boolean | undefined>(undefined)`.

**Query integration**: Update `queryKey` to `['admin-departamentos', activoFilter]` and call `getDepartamentos(activoFilter)`.

### DELETE Flow
```
User clicks "Eliminar" button
  → Confirmation dialog "¿Eliminar departamento {nombre}?"
  → If confirmed: eliminarDepartamento(id)
    → http.delete('/admin/departamentos/{id}')
    → Backend validates:
        → 404 if not found
        → 409 if TotalUsuarios > 0: "No se puede eliminar un departamento con usuarios asignados"
        → 204 if success
    → queryClient.invalidateQueries → list refresh
```

## Data Flow

### activar/desactivar — Before vs After

```
BEFORE (broken → 405):
  Page button click
    → activarDepartamento(id)
      → http.post('/admin/departamentos/{id}/activar')  ← WRONG VERB
        → Backend expects PUT → 405 Method Not Allowed

AFTER (fixed):
  Page button click
    → activarDepartamento(id)
      → http.put('/admin/departamentos/{id}/activar')   ← CORRECT
        → Backend Activar action → 200 OK
        → queryClient.invalidateQueries → list refresh
```

### Form Submission — Before vs After

```
BEFORE (raw useState):
  Button click → handleSubmit()
    → formData as CrearDepartamentoData  ← runtime cast, no validation
    → crearMut.mutate(data) → POST /admin/departamentos
    → backend 400 if empty fields (no client-side guard)

AFTER (RHF+Zod):
  Button click → handleSubmit(onValid)   ← RHF handler
    → Zod validates schema first         ← client-side guard
    → if invalid: show error messages on FormField
    → if valid: crearMut.mutate(data) → POST /admin/departamentos
```

## File Inventory

| File | Status | Slice | Purpose |
|------|--------|-------|---------|
| `ui/src/lib/api/admin/adminDepartamentosApi.ts` | Modified | 1 | Fix verb drift (POST→PUT), required fields, add `creadoEn` |
| `api/DocFlow.Application.Tests/Admin/Departamentos/Queries/ListDepartamentos/ListDepartamentosQueryHandlerTests.cs` | Created | 2 | Test List handler |
| `api/DocFlow.Application.Tests/Admin/Departamentos/Queries/GetDepartamento/GetDepartamentoQueryHandlerTests.cs` | Created | 2 | Test GetById handler |
| `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/CrearDepartamento/CrearDepartamentoCommandHandlerTests.cs` | Created | 2 | Test Create handler |
| `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/CrearDepartamento/CrearDepartamentoCommandValidatorTests.cs` | Created | 2 | Test Create validator |
| `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/ActualizarDepartamento/ActualizarDepartamentoCommandHandlerTests.cs` | Created | 2 | Test Update handler |
| `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/ActualizarDepartamento/ActualizarDepartamentoCommandValidatorTests.cs` | Created | 2 | Test Update validator |
| `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/ActivarDepartamento/ActivarDepartamentoCommandHandlerTests.cs` | Created | 2 | Test Activar handler |
| `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/DesactivarDepartamento/DesactivarDepartamentoCommandHandlerTests.cs` | Created | 2 | Test Desactivar handler |
| `api/DocFlow.Api.Tests/Controllers/AdminDepartamentosControllerTests.cs` | Created | 2 | Controller integration tests |
| `ui/src/pages/admin/AdminDepartamentosPage.test.tsx` | Created | 2 | UI page tests |
| `ui/src/pages/admin/AdminDepartamentosPage.tsx` | Modified | 1, 3 | RHF+Zod form refactor + activo filter |
| `api/DocFlow.Application/Admin/Departamentos/Commands/EliminarDepartamento/EliminarDepartamentoCommand.cs` | Created | 1 | DELETE command record |
| `api/DocFlow.Application/Admin/Departamentos/Commands/EliminarDepartamento/EliminarDepartamentoCommandHandler.cs` | Created | 1 | DELETE handler with business rule validation |
| `api/DocFlow.Application/Admin/Departamentos/Commands/EliminarDepartamento/EliminarDepartamentoCommandValidator.cs` | Created | 1 | DELETE command validator |
| `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/EliminarDepartamento/EliminarDepartamentoCommandHandlerTests.cs` | Created | 2 | DELETE handler tests |
| `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/EliminarDepartamento/EliminarDepartamentoCommandValidatorTests.cs` | Created | 2 | DELETE validator tests |

**Total**: 18 files (3 modified, 15 created)

## Testing Strategy

| Layer | Files | Coverage |
|-------|-------|----------|
| Application handlers | 8 tests | All 8 handlers (+3 validators), happy path + error paths |
| Application validators | 3 tests | Empty, max-length, valid inputs |
| API controllers | 1 test | 6 scenarios: 200/404 for activar/desactivar, 204/404/409 for delete, list, auth attribute |
| UI page | 1 test | Rendering, verb correctness via spies, delete flow |

## Migration / Rollout

No migration required. All changes are code-only: 12 localized files, no config, no DB, no data. Revert via `git revert`.

## Open Questions

None.
