# Design: Stabilize Security and Administration

## Technical Approach

Decision first: keep the backend as contract owner and remove frontend drift by converging both sides on one auth session shape, one admin-user DTO surface, and one `/perfil` page. Review in this order: (1) auth contract, (2) frontend refresh flow, (3) admin-user clients, (4) profile consolidation. Out of scope: MFA, ClaveÚnica, permisos granulares, `admin-departamentos` as capability, and every non Security/Admin module.

Auth will standardize on `{ accessToken, refreshToken, user }`, where `user` is also the `/api/auth/me` and profile shape. Backend changes stay inside `Application/Auth` DTOs/handlers plus thin controller return contracts. Frontend then consumes that canonical shape in `AuthContext`, `http.ts`, and API clients. Admin alignment will adapt the UI client to the ACTIVE API (`PUT` activar/desactivar, existing query params, backend paging names) instead of broadening the controller contract.

## Architecture Decisions

### Decision: Canonical auth contract

| Option | Tradeoff | Decision |
|---|---|---|
| Adapt backend to current UI `token/user` | Preserves broken client assumptions | Rejected |
| Canonicalize on backend-owned `{ accessToken, refreshToken, user }` | Requires coordinated DTO/client update | Chosen |

Rationale: `LoginResultDto` already models access + refresh tokens; drift is naming and missing user fields, not architecture.

### Decision: Refresh handling lives in shared HTTP/Auth state

| Option | Tradeoff | Decision |
|---|---|---|
| Per-page refresh logic | Duplicate, fragile | Rejected |
| Central interceptor + auth state rotation | Slightly more coordination in context | Chosen |

Rationale: `ui/src/lib/http.ts` is already the shared Axios boundary and `AuthContext` already owns client auth state.

### Decision: Align admin UI to current API, not vice versa

| Option | Tradeoff | Decision |
|---|---|---|
| Add search/rut/new paging names to backend now | Scope creep and wider API churn | Rejected |
| Use existing `/api/admin/usuarios` contract and rename UI DTO fields | UI refactor only | Chosen |

Rationale: `AdminUsuariosController` and `Application/Admin/Usuarios` are coherent today; the drift is mainly in the frontend client.

### Decision: Keep `/perfil` route, remove duplicate page surface

| Option | Tradeoff | Decision |
|---|---|---|
| Keep both `PerfilPage` and `ProfilePage` | Ongoing divergence | Rejected |
| Route `/perfil` to one canonical component and delete the duplicate | Small test/import updates | Chosen |

Rationale: current duplication already caused incompatible auth assumptions (`state.refreshToken` exists only in one page).

## Data Flow

`LoginPage` → `auth.login()` → `POST /api/auth/login` → `AuthController` → MediatR handler → `LoginResultDto`
`401` response → `http.ts` refresh branch → `POST /api/auth/refresh` → rotate tokens/user → replay original request
`/perfil` → TanStack mutation/query + `AuthContext` sync → `/api/auth/me|profile`
`AdminUsuariosPage` → `adminUsuariosApi.ts` → `/api/admin/usuarios` + canonical backend verbs/query params

## File Changes

| File | Action | Description |
|---|---|---|
| `api/DocFlow.Application/Auth/DTOs/LoginResultDto.cs` | Modify | Rename serialized user member to `User`; keep token pair canonical. |
| `api/DocFlow.Application/Auth/DTOs/UsuarioDto.cs` | Modify | Add `Rut` and `Activo`; keep one auth/profile user shape. |
| `api/DocFlow.Application/Auth/Commands/Login/LoginCommand.cs` | Modify | Map canonical user shape. |
| `api/DocFlow.Application/Auth/Commands/RefreshToken/RefreshTokenCommand.cs` | Modify | Return canonical user shape after rotation. |
| `api/DocFlow.Api/Controllers/AuthController.cs` | Modify | Return canonical profile payloads; `PUT /profile` returns updated user. |
| `api/DocFlow.Application/Auth/Commands/UpdateProfile/*` | Modify | Return `UsuarioDto` and update without reflection hacks where possible. |
| `api/DocFlow.Application/Auth/Commands/ChangePassword/*` | Modify | Clear refresh token on password change. |
| `ui/src/types/auth.ts`, `ui/src/contexts/AuthContext.tsx` | Modify | Store `accessToken`, `refreshToken`, canonical user, and refresh-safe logout/login actions. |
| `ui/src/lib/http.ts`, `ui/src/lib/api/auth.ts`, `ui/src/pages/LoginPage.tsx` | Modify | Use canonical auth contract and retry-on-refresh flow. |
| `ui/src/lib/api/admin/adminUsuariosApi.ts`, `ui/src/pages/admin/AdminUsuariosPage.tsx` | Modify | Align verbs, params, paging fields, and DTO names with backend. |
| `ui/src/pages/ProfilePage.tsx`, `ui/src/routes/index.tsx` | Modify | Make `ProfilePage` the only `/perfil` surface. |
| `ui/src/pages/PerfilPage.tsx` | Delete | Remove duplicate profile implementation. |

## Interfaces / Contracts

```ts
type AuthSession = {
  accessToken: string;
  refreshToken: string;
  user: { id: string; nombre: string; email: string; rut: string; rol: string; departamentoId?: string; activo: boolean };
};
```

Admin list remains `GET /api/admin/usuarios?page&pageSize&rol&departamentoId&activo` returning `{ items, total, page, totalPaginas }` and item fields `{ id, nombreCompleto, email, rol, departamentoId, departamentoNombre, activo, creadoEn }`.

## Testing Strategy

| Layer | What to Test | Approach |
|---|---|---|
| Unit | Auth/profile DTO mapping and password-change token invalidation | Application handler tests |
| Integration | `login → me`, `refresh`, `logout`, `profile update`, admin verbs/query params | API tests with `WebApplicationFactory` |
| UI | Login storage, refresh retry, single `/perfil` flow, admin user CRUD wiring | Vitest + Testing Library with mocked API/interceptor behavior |

## Migration / Rollout

No DB migration required. Roll out backend contract updates first, then frontend auth/admin client alignment in the same slice to avoid temporary contract mismatch.

## Open Questions

- [ ] Should `UsuarioDto.Rut` come from an existing field/value object already mapped in infrastructure, or remain empty until the domain exposes it consistently?
- [ ] `admin-departamentos` is NOT in scope, but do we need a lightweight department selector dependency for admin user forms, or is `departamentoId = null` acceptable for this stabilization pass?
