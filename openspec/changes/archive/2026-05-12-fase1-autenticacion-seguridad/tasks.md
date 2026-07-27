# Tasks: Fase 1 — Autenticación y Seguridad (Módulo 14)

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~2500 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR1 → PR2 → PR3 → PR4 |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Backend Auth Foundation | PR1 | Base = feature/tracker branch. Domain entity + repository + hashing + JWT + login/me endpoint + tests |
| 2 | Refresh Tokens | PR2 | Base = PR1 branch. Refresh rotation + logout + interceptor 401 + AuthContext lifecycle. Deploy junto PR3 |
| 3 | Login UI + Profile | PR3 | Base = PR2 branch. LoginPage refactor + ProtectedRoute + ProfilePage + profile endpoints. Deploy junto PR2 |
| 4 | Admin User CRUD | PR4 | Base = PR3 branch. UsuariosController + UsuariosPage + handlers + tests |

---

## PR1: Backend Auth Foundation

- [ ] 1.1 Extend `Domain/Entities/Usuario.cs` — +Rut, RefreshTokenHash, RefreshTokenExpiry, FailedLoginAttempts, LockedUntil, LastLogin; methods SetRefreshToken, IncrementFailedAttempts, SetLastLogin; update Crear()
- [ ] 1.2 Create `Domain/Interfaces/IUsuarioRepository.cs` — GetByIdAsync, GetByEmailAsync, GetByRutAsync, ListAsync, AddAsync, UpdateAsync
- [ ] 1.3 Create `Application/Auth/DTOs/LoginResponseDto.cs` + `UserDto.cs` — response records
- [ ] 1.4 Create `Application/Auth/Commands/LoginCommand.cs` + Validator — IRequest<LoginResponseDto>, FluentValidation email/password not empty
- [ ] 1.5 Create `Application/Auth/Commands/LoginCommandHandler.cs` — inject IUsuarioRepository + IPasswordHasherService + IJwtProvider; handle valid/invalid/inactive/locked
- [ ] 1.6 Create `Application/Auth/Queries/GetCurrentUserQuery.cs` + Handler — reads NameIdentifier claim → GetByIdAsync → UserDto
- [ ] 1.7 Create `Infrastructure/Auth/JwtProvider.cs` — IJwtProvider: GenerateAccessToken 8h+claims, GenerateRefreshToken 32 bytes, ValidateToken
- [ ] 1.8 Create `Infrastructure/Auth/PasswordHasherService.cs` — wraps ASP.NET Identity PasswordHasher<Usuario>; Hash() + Verify() interface
- [ ] 1.9 Create `Infrastructure/Repositories/UsuarioRepository.cs` — EF queries + pagination search
- [ ] 1.10 Modify `Infrastructure/Data/Configurations/UsuarioConfiguration.cs` — +rut(unique), +refresh/hash/expiry/lock columns
- [ ] 1.11 Modify `Infrastructure/DependencyInjection.cs` — register IUsuarioRepository, IJwtProvider, IPasswordHasherService
- [ ] 1.12 Modify `Api/Controllers/AuthController.cs` — replace DbContext with IMediator; Login→LoginCommand, add GET /me; remove inline GenerarToken
- [ ] 1.13 Modify `Infrastructure/Data/DataSeeder.cs` — inject IPasswordHasherService, hash passwords on seed
- [ ] 1.14 Add EF migration `AddUsuarioAuthFields` — `dotnet ef migrations add`

### PR1 Tests

- [ ] 1.15 `api/DocFlow.Domain.Tests/Entities/UsuarioTests.cs` — SetRefreshToken, IncrementFailedAttempts caps, lock activation
- [ ] 1.16 `api/DocFlow.Application.Tests/Auth/LoginCommandHandlerTests.cs` — valid/401 inactive/401 wrong password/401 locked
- [ ] 1.17 `api/DocFlow.Infrastructure.Tests/Auth/JwtProviderTests.cs` — token gen, claims match, expiry, ValidateToken invalid
- [ ] 1.18 `api/DocFlow.Infrastructure.Tests/Auth/PasswordHasherServiceTests.cs` — hash+verify consistency, wrong password fails
- [ ] 1.19 `api/DocFlow.Api.Tests/Integration/AuthFlowTests.cs` — login→/me full integration

---

## PR2: Refresh Tokens

- [ ] 2.1 Create `Application/Auth/Commands/RefreshTokenCommand.cs` + Handler — validate old hash, rotate, detect replay (invalidate all if reused)
- [ ] 2.2 Create `Application/Auth/Commands/LogoutCommand.cs` + Handler — clear RefreshTokenHash + RefreshTokenExpiry
- [ ] 2.3 Modify `Api/Controllers/AuthController.cs` — +POST /refresh, +POST /logout (requires auth)
- [ ] 2.4 Create `ui/src/types/auth.ts` — LoginResponse, RefreshResponse, UserProfile, AuthState types
- [ ] 2.5 Modify `ui/src/lib/api/auth.ts` — +refresh(), +logout(), +getMe()
- [ ] 2.6 Modify `ui/src/contexts/AuthContext.tsx` — +refreshToken state, +isRefreshing, REFRESH_TOKEN/SET_REFRESHING actions, auto-login on mount (token→GET /me)
- [ ] 2.7 Modify `ui/src/lib/http.ts` — 401 interceptor with promise queue: single /refresh call, queue pending requests, resolve/reject all on response

### PR2 Tests

- [ ] 2.8 `api/DocFlow.Application.Tests/Auth/RefreshTokenHandlerTests.cs` — valid refresh, replay rejected, expired rejected, logout clears
- [ ] 2.9 `ui/src/contexts/AuthContext.test.tsx` — reducer LOGIN/LOGOUT/REFRESH_TOKEN/SET_USER state transitions
- [ ] 2.10 `ui/src/lib/http.test.ts` — 401 retry queue, refresh success resumes requests, refresh fail redirects

---

## PR3: Login UI + Route Protection + Profile

- [ ] 3.1 Modify `ui/src/pages/LoginPage.tsx` — AuthLayout wrapper, Button/Input atoms, FormField, RHF+Zod schema, useMutation, remove hardcoded creds
- [ ] 3.2 Modify `ui/src/components/templates/ProtectedRoute.tsx` — +allowedRoles prop, redirect if role missing
- [ ] 3.3 Create `ui/src/pages/ProfilePage.tsx` — AppLayout, info display, edit form (RHF+Zod), password change (confirmPassword refine), TanStack Query mutations
- [ ] 3.4 Modify `ui/src/routes/index.tsx` — +/perfil lazy, +/logout route
- [ ] 3.5 Modify `ui/src/lib/api/auth.ts` — +updateProfile(), +changePassword()
- [ ] 3.6 Create `Application/Auth/Commands/UpdateProfileCommand.cs` + Handler + Validator — partial name/email update
- [ ] 3.7 Create `Application/Auth/Commands/ChangePasswordCommand.cs` + Handler + Validator — verify current, hash new, invalidate refresh tokens (password policy: 8+ chars, upper, lower, digit)
- [ ] 3.8 Modify `Api/Controllers/AuthController.cs` — +PUT /profile, +PUT /profile/password

### PR3 Tests

- [ ] 3.9 `ui/src/pages/LoginPage.test.tsx` — validation states (email format, password required), submit flow with mock mutation
- [ ] 3.10 `ui/src/components/templates/ProtectedRoute.test.tsx` — role-allowed renders outlet, role-missing redirects
- [ ] 3.11 `ui/src/pages/ProfilePage.test.tsx` — form render, update mutation, password validation
- [ ] 3.12 `api/DocFlow.Application.Tests/Auth/UpdateProfileHandlerTests.cs` — update name/email, invalid email rejected
- [ ] 3.13 `api/DocFlow.Application.Tests/Auth/ChangePasswordHandlerTests.cs` — valid change, wrong current rejected, weak password rejected

---

## PR4: Admin User CRUD

- [ ] 4.1 Create `Application/Usuarios/DTOs/` — UsuarioListDto, UsuarioDetailDto, PaginatedResponse<T>
- [ ] 4.2 Create `Application/Usuarios/Commands/CreateUsuarioCommand.cs` + Handler + Validator — email/rut unique, password policy, hash+AddAsync
- [ ] 4.3 Create `Application/Usuarios/Commands/UpdateUsuarioCommand.cs` + Handler + Validator — partial update, uniqueness excluding self
- [ ] 4.4 Create `Application/Usuarios/Commands/ToggleUsuarioActiveCommand.cs` + Handler — toggle Activo, invalidate refresh on deactivate
- [ ] 4.5 Create `Application/Usuarios/Commands/ResetPasswordCommand.cs` + Handler — generate 12-char temp, hash, return
- [ ] 4.6 Create `Application/Usuarios/Queries/ListUsuariosQuery.cs` + Handler — search nombre/email/rut, pagination
- [ ] 4.7 Create `Application/Usuarios/Queries/GetUsuarioQuery.cs` + Handler — get by id with departamento nombre
- [ ] 4.8 Create `Api/Controllers/UsuariosController.cs` — `[Authorize(Roles="Administrador,Operador")]`, full CRUD + activar/desactivar + reset-password
- [ ] 4.9 Create `ui/src/lib/api/usuarios.ts` — listUsuarios, getUsuario, createUsuario, updateUsuario, toggleActive, resetPassword
- [ ] 4.10 Create `ui/src/pages/admin/UsuariosPage.tsx` — AppLayout, SearchBar, DataGrid, Pagination, ModalDialog create/edit, Toggle confirm, TanStack Query
- [ ] 4.11 Modify `ui/src/routes/index.tsx` — +/admin/usuarios lazy with ProtectedRoute allowedRoles=["Administrador","Operador"]

### PR4 Tests

- [ ] 4.12 `api/DocFlow.Application.Tests/Usuarios/CreateUsuarioHandlerTests.cs` — create success, duplicate email 409, duplicate rut 409
- [ ] 4.13 `api/DocFlow.Application.Tests/Usuarios/UpdateUsuarioHandlerTests.cs` — partial update, uniqueness check excludes self
- [ ] 4.14 `api/DocFlow.Application.Tests/Usuarios/ToggleUsuarioActiveHandlerTests.cs` — activate, deactivate, deactivate invalidates refresh
- [ ] 4.15 `api/DocFlow.Application.Tests/Usuarios/ResetPasswordHandlerTests.cs` — password reset returns new hashable password
- [ ] 4.16 `api/DocFlow.Application.Tests/Usuarios/ListUsuariosQueryTests.cs` — pagination, search by nombre/email/rut
- [ ] 4.17 `ui/src/pages/admin/UsuariosPage.test.tsx` — render DataGrid, modal create/edit, toggle confirmation
