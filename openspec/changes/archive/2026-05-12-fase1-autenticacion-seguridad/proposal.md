# Proposal: Fase 1 — Autenticación y Seguridad (Módulo 14)

## Intent

El sistema actual tiene un AuthController que viola Clean Architecture (inyecta DbContext directo, plaintext passwords, JWT inline). No hay refresh tokens, logout, /me, ni gestión de usuarios. Sin esta fase, la plataforma no tiene autenticación segura ni control de acceso mínimos para operar.

## Scope

### In Scope
- Login funcional con JWT (Clean Architecture: MediatR + JwtProvider + BCrypt)
- Refresh token automático con rotación (backend + Axios interceptor con cola)
- Ruteo protegido con control de roles (ProtectedRoute + lazy loading)
- Login UI completa (AuthLayout + atoms + Zod + React Hook Form)
- Perfil de usuario autenticado (ProfilePage + GET /me + updateProfile)
- CRUD de usuarios para Administrador (UsuariosController + UsuariosPage)

### Out of Scope
- MFA/TOTP (spec says DEBERÍA — se aplaza)
- ClaveÚnica OIDC (spec says DEBE — fase posterior)
- Bloqueo de cuentas por intentos fallidos (postergado)
- Auditoría de accesos (postergado)
- Gestión de roles y permisos RBAC (postergado)

## Capabilities

### New Capabilities
- `user-authentication`: Login con JWT, refresh token con rotación, logout, /me endpoint
- `user-profile`: Consulta y actualización de perfil del usuario autenticado
- `admin-user-management`: CRUD de usuarios del sistema (solo Administrador)

### Modified Capabilities
- `domain-entities-phase0`: Usuario entity se extiende con RUT, RefreshToken, FailedLoginAttempts, LockedUntil, LastLogin. Se agrega IUsuarioRepository.

## Approach

4 PRs secuenciales respetando el budget de 400 líneas:

### PR1: Backend Auth Foundation (~350 lines)
- Refactor AuthController → `LoginCommand` + `LoginCommandHandler` (MediatR)
- `JwtProvider` en Infrastructure (extraído del controller)
- `IUsuarioRepository` + `UsuarioRepository` (sigue patrón `IBandejaRepository`)
- Password hashing con `IPasswordHasher<Usuario>` (ASP.NET Core Identity)
- `GET /api/auth/me` endpoint
- Migración Usuario: RUT, FailedLoginAttempts, LockedUntil, LastLogin
- DataSeeder con passwords hasheados

### PR2: Refresh Token + Auth Context (~300 lines)
- Backend: refresh token fields en Usuario + `POST /api/auth/refresh` + `POST /api/auth/logout`
- Frontend: AuthContext con refresh token lifecycle + auto-login en mount
- `http.ts`: interceptor 401 → refresh queue (promise cache) → retry
- `api/auth.ts`: refresh(), logout(), getMe()

### PR3: Login UI + Route Protection + Profile (~250 lines)
- LoginPage refactor: AuthLayout + atoms + FormField + Zod + React Hook Form
- ProtectedRoute: prop `allowedRoles` + redirect a 403 si no tiene rol
- ProfilePage: info del usuario + form editar nombre/email
- Rutas: `/perfil`, `/logout`

### PR4: Admin User CRUD (~350 lines)
- Backend: `UsuariosController` con CRUD + ResetPassword
- Backend: `IUsuarioRepository` nuevos métodos (ListAsync, CreateAsync, etc.)
- Frontend: `UsuariosPage` con DataGrid + ModalDialog create/edit + Toggle active
- Ruta: `/admin/usuarios`

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `api/DocFlow.Domain/Entities/Usuario.cs` | Modified | +RUT, RefreshToken, FailedLoginAttempts, LockedUntil, LastLogin |
| `api/DocFlow.Domain/Interfaces/IUsuarioRepository.cs` | New | Repository interface |
| `api/DocFlow.Application/Auth/` | New | Commands, Queries, DTOs, Validators |
| `api/DocFlow.Application/Usuarios/` | New | Admin CRUD commands/queries |
| `api/DocFlow.Infrastructure/Auth/JwtProvider.cs` | New | JWT service |
| `api/DocFlow.Infrastructure/Repositories/UsuarioRepository.cs` | New | Repository impl |
| `api/DocFlow.Api/Controllers/AuthController.cs` | Modified | Refactor to MediatR |
| `api/DocFlow.Api/Controllers/UsuariosController.cs` | New | Admin CRUD |
| `ui/src/contexts/AuthContext.tsx` | Modified | +refresh token, auto-login |
| `ui/src/lib/http.ts` | Modified | +refresh interceptor |
| `ui/src/lib/api/auth.ts` | Modified | +refresh, logout, getMe, etc. |
| `ui/src/pages/LoginPage.tsx` | Modified | Full refactor |
| `ui/src/components/templates/ProtectedRoute.tsx` | Modified | +role-based |
| `ui/src/pages/ProfilePage.tsx` | New | Self-profile |
| `ui/src/pages/admin/UsuariosPage.tsx` | New | Admin CRUD |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Plaintext passwords in dev DB → re-seed needed | High | Re-seed on first migration; script included |
| Race condition on refresh (multiple 401s) | Med | Promise cache in Axios interceptor batches concurrent refreshes |
| Missing test coverage | High | Write tests per PR; backend (xUnit+Moq), frontend (Vitest+MSW) |

## Rollback Plan

Por PR:
- **PR1**: Revert DB migration; restaurar AuthController original; desregistrar JwtProvider/IUsuarioRepository
- **PR2**: Revert migration (refresh token cols); restaurar http.ts y AuthContext originales
- **PR3**: Revert LoginPage, ProtectedRoute, ProfilePage; restaurar routes
- **PR4**: Revert UsuariosController y UsuariosPage; desregistrar admin routes

Cada PR es independiente — si uno falla, los anteriores permanecen operativos.

## Dependencies

- Fase 0 completa (atoms, layouts, test infra, entities base)
- ASP.NET Core Identity (`Microsoft.AspNetCore.Identity` para password hashing)
- No hay dependencias externas de auth (ClaveÚnica/MFA se postergan)

## Success Criteria

- [ ] Login con credenciales válidas → JWT + refresh token + redirect a inbox
- [ ] Login con credenciales inválidas → error sin leak de información
- [ ] Token expirado → refresh automático silencioso (sin redirect)
- [ ] Refresh token inválido/expirado → redirect a login + toast
- [ ] Usuario sin rol admin en /admin/usuarios → 403 / redirect
- [ ] /me retorna usuario actual correctamente
- [ ] ProfilePage permite actualizar nombre y email
- [ ] Admin puede crear/editar/activar/desactivar usuarios
- [ ] Todos los tests auth pasan (backend + frontend)
