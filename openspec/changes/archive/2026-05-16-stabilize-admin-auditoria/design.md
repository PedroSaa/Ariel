# Design: Stabilize Admin Auditoría

## Technical Approach

Align UI types with the backend's canonical `PagedResult<T>` shape (`total`/`page`/`totalPaginas`), add the missing `detalle` field, extract the shared paging type to `types/api.ts`, and add handler unit tests on both sides. This is a pure fix + coverage change — no endpoint behavior alterations.

## Architecture Decisions

| Decision | Options | Choice | Rationale |
|----------|---------|--------|-----------|
| Where to put shared `PagedResult<T>` (UI) | (a) `types/api.ts` (b) standalone `types/pagination.ts` (c) inline each module | **`types/api.ts`** | Follows existing convention — `types/api.ts` exists as the global API types module. Avoids fragmenting type definitions across single-purpose files. |
| Where to put shared `PagedResult<T>` (Backend) | (a) `Application.Common` (b) `Application.Admin.Common` | **`Application.Common`** | Proposal established this destination. Paging is cross-cutting, not admin-only (future modules will reuse). |
| Handler test framework | (a) xUnit + Moq (b) xUnit + NSubstitute (c) xUnit + FakeItEasy | **xUnit + Moq** | Matches existing test convention in `DocFlow.Application.Tests`. Every existing handler test uses `Mock<T>(MockBehavior.Strict)` + FluentAssertions. |
| Where to match handler tests | (a) `Admin/Auditoria/Queries/` (b) `Admin/Auditoria/` | **`Admin/Auditoria/Queries/`** | Follows existing convention in `Admin/Departamentos/Queries/`. Each query gets its own subfolder with a `{QueryName}HandlerTests.cs`. |

## Data Flow

```
Frontend changes (no data flow change — type-level only):

  Backend JSON ──→ Axios response ──→ PagedResult<RegistroAuditoriaDto>
       │                                    │
       │  {total, page, totalPaginas}       │  import from types/api.ts
       │  + detalle on items[]              │  fields: total, page, totalPaginas
       └────────────────────────────────────┘

AdminAuditoriaPage.tsx:
  data.totalCount  →  data.total
  page * 20 >= data.totalCount  →  page >= data.totalPaginas
```

## File Changes

### UI (frontend)

| File | Action | Description |
|------|--------|-------------|
| `ui/src/types/api.ts` | **Create** | Export shared `PagedResult<T> { items, total, page, totalPaginas }` |
| `ui/src/lib/api/admin/adminAuditoriaApi.ts` | Modify | Remove inline `PagedResult<T>`, import from `types/api.ts`. Fix fields: `totalCount→total`, `pageNumber→page`, `pageSize→totalPaginas`. Add `detalle?: string` to `RegistroAuditoriaDto`. |
| `ui/src/lib/api/admin/adminUsuariosApi.ts` | Modify | Remove inline `PagedResult<T>`, import from `types/api.ts`. Drop JSdoc about "canonical paging contract" — now redundant. |
| `ui/src/pages/admin/AdminAuditoriaPage.tsx` | Modify | `data.totalCount` → `data.total`. Next-button guard: `page * 20 >= data.totalCount` → `page >= data.totalPaginas`. |

### Backend (API)

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Application/Common/PagedResult.cs` | **Create** | Shared `PagedResult<T>` record (mirror of current Admin.Usuarios.DTOs version). |
| `api/DocFlow.Application/Admin/Usuarios/DTOs/PagedResult.cs` | Delete | Replaced by Application.Common version. |
| `api/DocFlow.Application/Admin/Usuarios/Queries/ListUsuarios/ListUsuariosQuery.cs` | Modify | Update `using` — `Admin.Usuarios.DTOs` → `Application.Common`. |
| `api/DocFlow.Application/Admin/Usuarios/Queries/GetUsuario/GetUsuarioQuery.cs` | Modify | Same import update. |
| `api/DocFlow.Application/Admin/Usuarios/Commands/CrearUsuario/CrearUsuarioCommand.cs` | Modify | Same import update. |
| `api/DocFlow.Application/Admin/Auditoria/Queries/ListAuditoria/ListAuditoriaQuery.cs` | Modify | Import `PagedResult` from `Application.Common`. |
| `api/DocFlow.Api/Controllers/AdminUsuariosController.cs` | Modify | Update import. |
| `api/DocFlow.Api/Controllers/AdminAuditoriaController.cs` | Modify | Update import. |
| `api/DocFlow.Api.Tests/Controllers/AdminUsuariosControllerTests.cs` | Modify | Update import. |

### Tests

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Application.Tests/Admin/Auditoria/Queries/ListAuditoria/ListAuditoriaQueryHandlerTests.cs` | **Create** | xUnit + Moq tests: list with filters, empty list. |
| `api/DocFlow.Application.Tests/Admin/Auditoria/Queries/GetAuditoria/GetAuditoriaQueryHandlerTests.cs` | **Create** | xUnit + Moq tests: existing id → DTO, missing id → null. |

## Interfaces / Contracts

### Shared PagedResult (TypeScript)

```typescript
// ui/src/types/api.ts
export interface PagedResult<T> {
  items: T[];
  total: number;
  page: number;
  totalPaginas: number;
}
```

### Updated RegistroAuditoriaDto

```typescript
// ui/src/lib/api/admin/adminAuditoriaApi.ts
export interface RegistroAuditoriaDto {
  id: string;
  usuarioId: string;
  accion: string;
  entidad: string;
  entidadId: string;
  detalle?: string;        // ← ADDED
  creadoEn: string;
}
```

### Shared PagedResult (C#)

```csharp
// api/DocFlow.Application/Common/PagedResult.cs
namespace DocFlow.Application.Common;

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Total,
    int Page,
    int TotalPaginas
);
```

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Backend Handler | `ListAuditoriaQueryHandler.Handle()` | Mock `IAuditoriaRepository.GetPaginatedAsync()`. Verify: filter params passed correctly; PagedResult with `total=0` when empty; pagination math correct. |
| Backend Handler | `GetAuditoriaQueryHandler.Handle()` | Mock `IAuditoriaRepository.GetByIdAsync()`. Verify: found returns DTO with all fields; not found returns `null`. |
| UI Integration | Pagination field alignment | Existing test pattern (`AdminUsuariosPage.test.tsx`) — render page with mocked API, assert `data.total` / `data.totalPaginas` used correctly. (Note: UI test updates are **not** in scope per proposal.) |

Handler tests follow the established pattern from `Admin/Departamentos/Queries/`: `MockBehavior.Strict`, `FluentAssertions`, constructor DI injection.

## Migration / Rollout

No migration required. Backend API is already returning canonical field names. The UI has been broken — this change fixes it. Deploy frontend + backend together to avoid a mismatch window.

## Open Questions

None. All decisions are resolved in the proposal and specs.
