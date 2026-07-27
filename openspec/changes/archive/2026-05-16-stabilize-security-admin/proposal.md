# Proposal: Stabilize Security and Administration

## Intent

Stabilize the EXISTING Seguridad y Administración surface without redesigning it. Remove contract drift between frontend and backend for auth, profile, and admin endpoints so login, session continuity, profile management, and admin maintenance behave consistently.

## Scope

### In Scope
- Normalize `login`, `refresh`, `logout`, `me`, and `profile` contracts around one request/response shape.
- Implement real frontend refresh-token usage in auth state and HTTP retry flow.
- Align admin routes, verbs, query params, and payloads with the active backend controllers.
- Align shared user/admin DTO naming where frontend and backend disagree today.
- Consolidate one `/perfil` page and one profile data flow.
- Keep role-based access consistent at `Administrador` level only.

### Out of Scope
- Granular permissions, permission catalog, or permission UI.
- Security module redesign, MFA, ClaveÚnica, or changes outside Seguridad y Administración.
- Email, RRHH, Firma Electrónica, DocDigital, Expedientes, Archivadores, or any other business module.

## Capabilities

### New Capabilities
- None.

### Modified Capabilities
- `user-authentication`: align token contract, refresh rotation usage, and logout/profile session handling.
- `user-profile`: define a single profile surface and consistent update/password behavior.
- `admin-user-management`: align admin user DTOs, verbs, and RBAC expectations with the API.

## Approach

Treat the backend API as the primary contract unless drift blocks basic consistency. First lock the auth/admin contract, then update frontend API clients, auth context, and interceptor behavior to consume it, and finally remove duplicate profile/client paths. Preserve thin controllers, MediatR handlers, TanStack Query for server state, and basic role checks only.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `api/DocFlow.Api/Controllers/AuthController.cs` | Modified | Confirm canonical auth/profile endpoints and payloads |
| `api/DocFlow.Api/Controllers/Admin*.cs` | Modified | Normalize admin route/verb/payload contract where needed |
| `ui/src/lib/http.ts` | Modified | Add real refresh-token retry/logout behavior |
| `ui/src/contexts/AuthContext.tsx`, `ui/src/lib/api/auth.ts` | Modified | Store/use `accessToken`, `refreshToken`, and canonical user DTO |
| `ui/src/lib/api/admin/*.ts`, `ui/src/pages/PerfilPage.tsx`, `ui/src/pages/ProfilePage.tsx`, `ui/src/routes/index.tsx` | Modified/Removed | Align admin clients and collapse profile to one page |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Session regressions during token refresh | Med | Keep contract explicit and verify login/refresh/logout sequence end-to-end |
| Hidden OpenSpec-to-code drift | Med | Spec only active controllers/clients confirmed in code |
| Scope creep into granular permissions | High | Reject permission-catalog work in this change |

## Rollback Plan

Revert frontend auth/admin client changes first, disable automatic refresh, and restore the prior single-token client behavior if session stability degrades. Keep backend changes isolated to contract-alignment deltas so endpoints can be reverted without touching unrelated modules or database redesign.

## Dependencies

- Existing active auth handlers and admin controllers remain the source of truth.
- Follow current split architecture and Clean Architecture boundaries.

## Success Criteria

- [ ] Login, refresh, logout, and profile flows use one consistent contract across UI and API.
- [ ] Frontend retries expired sessions via refresh token instead of forcing immediate logout.
- [ ] Admin clients use backend-aligned routes, verbs, params, and DTO names.
- [ ] Only one profile page/surface remains active.
- [ ] RBAC remains basic and consistent, with no granular-permission design introduced.
