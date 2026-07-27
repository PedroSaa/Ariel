# Delta for Admin Auditoría

Delta over `openspec/specs/admin-auditoria/spec.md` — pure fix + coverage, no endpoint behavior change.

## ADDED Requirements

### Requirement: Frontend PagedResult field alignment

The UI `PagedResult<T>` in `adminAuditoriaApi.ts` MUST use `total`, `page`, `totalPaginas` to match the canonical backend shape. The pagination UI in `AdminAuditoriaPage.tsx` MUST consume the correct fields.

#### Scenario: Pagination displays correct record count

- GIVEN the backend returns `{ items, total: 50, page: 1, totalPaginas: 3 }`
- WHEN `getAuditoria()` resolves
- THEN the page shows "50 registros" (using `data.total`)
- AND the "Siguiente" button is enabled because `page (1) < totalPaginas (3)`

#### Scenario: Last page disables next button

- GIVEN the backend returns `{ items, total: 5, page: 3, totalPaginas: 3 }`
- WHEN the page renders
- THEN the "Siguiente" button is disabled (page >= totalPaginas)

### Requirement: Frontend RegistroAuditoriaDto includes detalle

The frontend `RegistroAuditoriaDto` MUST include `detalle?: string`.

#### Scenario: List items carry detalle from API

- GIVEN the JSON response body includes `"detalle"` in each audit entry
- WHEN `getAuditoria()` maps the response to `RegistroAuditoriaDto`
- THEN each item in `items` has a `detalle` field of type `string | undefined`

#### Scenario: Detail endpoint returns detalle

- GIVEN `getRegistroAuditoria(id)` resolves with a response containing `"detalle"`
- THEN the returned DTO exposes `detalle?: string`

### Requirement: Handler unit tests

`ListAuditoriaQueryHandler` and `GetAuditoriaQueryHandler` MUST have unit tests under `Application.Tests/Admin/Auditoria/` using xUnit + Moq.

#### Scenario: List with filters returns filtered results

- GIVEN `ListAuditoriaQuery` with `usuarioId` and `entidad` filters
- WHEN `ListAuditoriaQueryHandler.Handle()` executes
- THEN it queries `IAuditoriaRepository` with matching predicates
- AND returns a `PagedResult<RegistroAuditoriaDto>` with matching items

#### Scenario: List with no matches returns empty page

- GIVEN `ListAuditoriaQuery` matching zero records
- WHEN the handler executes
- THEN it returns `PagedResult` with an empty `items` array and `total = 0`

#### Scenario: Get by existing id returns entity

- GIVEN `GetAuditoriaQuery` with `Id = 10` for an existing record
- WHEN `GetAuditoriaQueryHandler.Handle()` executes
- THEN it returns the matching `RegistroAuditoriaDto` with all fields populated

#### Scenario: Get by non-existing id returns null

- GIVEN `GetAuditoriaQuery` with an `Id` that does not exist in the repository
- WHEN `GetAuditoriaQueryHandler.Handle()` executes
- THEN it returns `null`

### Requirement: Shared PagedResult type

`PagedResult<T>` SHOULD be extracted to `ui/src/types/api.ts` and imported by all admin API modules.

#### Scenario: adminAuditoriaApi imports shared type

- GIVEN `ui/src/types/api.ts` exports `PagedResult<T>`
- WHEN `adminAuditoriaApi.ts` is updated
- THEN `PagedResult` is imported from `../../types/api` instead of defined inline

#### Scenario: adminUsuariosApi reuses shared type

- GIVEN the shared `PagedResult<T>` exists in `ui/src/types/api.ts`
- WHEN `adminUsuariosApi.ts` is updated
- THEN it imports `PagedResult` from `../../types/api`
- AND the inline `PagedResult<T>` definition is removed
