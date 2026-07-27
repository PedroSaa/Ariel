# Exploration: Fase 1 — Autenticación y Seguridad (Módulo 14)

## Current State

### Backend Auth

**AuthController** (`DocFlow.Api/Controllers/AuthController.cs`):
- Exists with a single `POST /api/auth/login` endpoint
- **VIOLATES** Clean Architecture: directly injects `DocFlowDbContext` instead of using MediatR CQRS
- Password comparison is **plaintext** (`req.Password == usuario.PasswordHash`) — no hashing whatsoever
- JWT generation is a private inline method (`GenerarToken()`), not a reusable provider
- No refresh token, no logout, no `/me` endpoint
- Login response returns `{ token, user: { id, nombre, email, rol, departamentoId } }`

**Program.cs** (`DocFlow.Api/Program.cs`):
- JWT Bearer authentication configured via `Jwt:Secret`, `Jwt:Issuer`, `Jwt:Audience`
- TokenValidationParameters configured (issuer, audience, lifetime, signing key)
- CORS configured for `http://localhost:5173`
- Auto-migrates + seeds DB in development

**JWT Config** (`appsettings.Development.json`):
- Secret: `docflow-dev-secret-key-minimum-32-characters!!`
- Issuer: `DocFlow`, Audience: `DocFlowUI`
- Expiry: 8 hours

**Domain — Usuario entity** (`DocFlow.Domain/Entities/Usuario.cs`):
- Fields: Id, NombreCompleto, Email, Rol (RolUsuario), DepartamentoId, Activo, PasswordHash, CreadoEn, ActualizadoEn
- **Missing**: RUT, RefreshToken, FailedLoginAttempts, LockedUntil, LastLogin, MFA fields (MfaEnabled, MfaSecret)
- Has `SetPassword(string)` method (unused) and `Crear()` factory

**Domain — RolUsuario enum** (`DocFlow.Domain/Enums/RolUsuario.cs`):
- Administrador, Usuario, Operador, MinistroDeFe, Receptor, Firmante — matches spec

**Application layer** (`DocFlow.Application`):
- **No Auth module** exists — only Bandeja and Catalogos modules
- MediatR configured but no auth handlers/commands/queries
- No `IUsuarioRepository` interface

**Infrastructure** (`DocFlow.Infrastructure`):
- **No JwtProvider** (referenced in AGENTS.md but doesn't exist)
- No `IUsuarioRepository` implementation
- Only `BandejaRepository` and `CatalogosRepository`

**EF Core — UsuarioConfiguration**:
- Table `usuarios` in `docflow` schema, snake_case columns
- Unique index on Email
- FK to Departamento with SetNull on delete

**DataSeeder**:
- Seeds 3 users (admin, jperez, mrojas) with plaintext passwords (`"admin123"`)
- Seeds 3 departments
- Seeds ~150 documents

### Frontend Auth

**AuthContext** (`ui/src/contexts/AuthContext.tsx`):
- useReducer with LOGIN/LOGOUT/SET_USER actions
- State: `{ user: User | null, token: string | null, isAuthenticated: boolean }`
- Token stored/read from `localStorage`
- User type: id, rut, nombre, email, rol, departamentoId
- **No refresh token, no auto-login verification on mount, no token validation**

**LoginPage** (`ui/src/pages/LoginPage.tsx`):
- Raw HTML form (not using atoms or AuthLayout)
- Hardcoded test credentials visible in UI
- No Zod validation / React Hook Form
- Simple try/catch error handling

**http.ts** (Axios instance):
- Reads token from localStorage, sets Bearer header
- On 401: removes token + redirects to `/login`
- **No refresh token interceptor, no retry logic after refresh**

**Routes** (`ui/src/routes/index.tsx`):
- ProtectedRoute wraps all authenticated routes
- Only LoginPage and InboxPage registered
- Lazy loading implemented
- **No /perfil, /admin/usuarios, /logout routes**

**ProtectedRoute** (`ui/src/components/templates/ProtectedRoute.tsx`):
- Simple: checks `state.token`, redirects to `/login` if null
- **No role-based access control**

**API methods** (`ui/src/lib/api/auth.ts`):
- Only `login()` function exists
- **No refresh(), logout(), getMe(), updateProfile(), etc.**

**Types** (`ui/src/types/`):
- `bandeja.ts` has `RolUsuario` type
- **No auth-specific types file** (no `UserProfile`, no `LoginRequest`, etc.)

**Fase 0 Dependencies**: All available and verified present
- Atoms: Button, Input, Label, Select, Badge, Spinner, Toggle, Avatar (14 total ✅)
- Molecules: FormField, AlertToast, SearchBar (3 ✅)
- Templates: AuthLayout, AppLayout, ProtectedRoute ✅
- Test infra: Vitest + MSW + test-utils ✅

## Affected Areas

### Backend
- `api/DocFlow.Domain/Entities/Usuario.cs` — needs RUT, RefreshToken, FailedLoginAttempts, LockedUntil, LastLogin, MfaEnabled, MfaSecret
- `api/DocFlow.Domain/Interfaces/IUsuarioRepository.cs` — **NEW**: repository interface
- `api/DocFlow.Application/Auth/` — **NEW**: Commands (Login, Refresh, Logout), Queries (GetMe, GetUsers, GetUser), DTOs, Validators, Handlers
- `api/DocFlow.Application/Usuarios/` — **NEW**: Commands (CreateUser, UpdateUser, ToggleActive, ResetPassword), Queries (ListUsers, GetUser)
- `api/DocFlow.Infrastructure/Auth/JwtProvider.cs` — **NEW**: extract JWT logic from controller
- `api/DocFlow.Infrastructure/Repositories/UsuarioRepository.cs` — **NEW**
- `api/DocFlow.Infrastructure/Data/Configurations/UsuarioConfiguration.cs` — add new columns
- `api/DocFlow.Api/Controllers/AuthController.cs` — refactor to MediatR, add endpoints
- `api/DocFlow.Api/Controllers/UsuariosController.cs` — **NEW**: admin CRUD
- `api/DocFlow.Api/Program.cs` — may need refresh token middleware
- `api/DocFlow.Infrastructure/Data/DataSeeder.cs` — update seed passwords to hashed
- `api/DocFlow.Infrastructure/DependencyInjection.cs` — register new repository + JwtProvider

### Frontend
- `ui/src/types/auth.ts` — **NEW**: auth types
- `ui/src/lib/http.ts` — add refresh token interceptor
- `ui/src/lib/api/auth.ts` — add refresh, logout, getMe, updateProfile, admin user CRUD
- `ui/src/contexts/AuthContext.tsx` — add refresh token, auto-login, token verification
- `ui/src/pages/LoginPage.tsx` — refactor to use atoms + AuthLayout + Zod + React Hook Form
- `ui/src/components/templates/ProtectedRoute.tsx` — add role-based protection
- `ui/src/pages/ProfilePage.tsx` — **NEW**: user profile management
- `ui/src/pages/admin/UsuariosPage.tsx` — **NEW**: admin user CRUD
- `ui/src/routes/index.tsx` — add /perfil, /admin/usuarios, /logout routes

## Approaches

### 1. Backend: Refactor AuthController to Clean Architecture
- Extract JWT logic to `JwtProvider` service
- Add MediatR commands/queries for auth operations
- Add `IUsuarioRepository` with implementations
- Add refresh token with rotation (store hashed refresh tokens in Usuario entity)
- Add password hashing (BCrypt or ASP.NET Core Identity PasswordHasher)
- Add lockout logic (FailedLoginAttempts, LockedUntil)
- **Effort**: High (structural change)
- **Pros**: Clean Architecture compliance, testable, maintainable
- **Cons**: More files, requires migrating existing controller

### 2. Backend: Extend current controller (quicker path)
- Add new endpoints to existing controller
- Add simple password hashing
- Store refresh tokens in a new table or as JSON column
- **Effort**: Medium
- **Pros**: Faster, fewer changes
- **Cons**: Perpetuates anti-pattern, harder to test, not Clean Architecture

### 3. Frontend: Refactor AuthContext with refresh token lifecycle
- Add refresh token storage and auto-refresh via Axios interceptor
- Add token validation on app mount
- Add role-based route protection
- **Effort**: Medium
- **Pros**: Robust auth UX, prevents 401 loops
- **Cons**: Complex interceptor logic

### 4. Frontend: Minimal auth improvements
- Add Zod validation to login, use atoms/layout
- Add role check to ProtectedRoute
- No refresh token (rely on short 401 redirect)
- **Effort**: Low
- **Cons**: Poor UX on token expiry, no offline resilience

## Recommendation

**Approach 1** for backend + **Approach 3** for frontend.

The current AuthController is the ONLY controller that bypasses Clean Architecture — it must be refactored now before more auth logic piles on top. The existing pattern (MediatR → Handler → Repository) is well-established in Bandeja and Catalogos modules. Follow it.

For the frontend, refresh tokens are essential because:
1. The token lasts 8 hours — users will hit 401 mid-session
2. Current 401 handler clears token and redirects to login (destructive)
3. A refresh interceptor with retry is standard Axios pattern

### Specific recommendations per task:

**1.1 (Login funcional con JWT)**: Refactor AuthController to use MediatR. Add `LoginCommand` + `LoginCommandHandler`. Extract `JwtProvider` to Infrastructure. Add password hashing. Add `IUsuarioRepository` with `GetByEmailAsync`.

**1.2 (Refresh token interceptor)**: Add `POST /api/auth/refresh` endpoint. Store refresh tokens in Usuario entity (hashed, with rotation). Frontend: add refresh token to AuthContext + http.ts interceptor that catches 401, calls refresh, retries original request.

**1.3 (Ruteo protegido)**: Add `allowedRoles` prop to ProtectedRoute. Check `state.user.rol` against allowed roles. Already partially done — just needs the role dimension.

**1.4 (Login UI completa)**: Refactor LoginPage to use AuthLayout + atoms (Button, Input) + FormField molecule + Zod schema + React Hook Form. Remove hardcoded credentials.

**1.5 (Perfil de usuario)**: Add `GET /api/auth/me` endpoint. Create ProfilePage with user info display + form to update nombre/email (design decision: should password change be here too?). Add route `/perfil`.

**1.6 (Admin usuarios CRUD)**: Create `UsuariosController` with full CRUD. Create `UsuariosPage` with DataGrid + ModalDialog for create/edit + Toggle for active. Add route `/admin/usuarios`.

### Specs changes to note:
- **Usuario entity must grow**: Add RUT, RefreshToken (hashed), FailedLoginAttempts, LockedUntil, LastLogin, MfaEnabled, MfaSecret
- **Password policy**: The spec says "mínimo 8 caracteres, 1 mayúscula, 1 minúscula, 1 número" — implement in both frontend (Zod) and backend (FluentValidation)
- **Account lockout**: 5 failed attempts → lock for X minutes

## Risks

1. **Password hashing migration**: Existing seed data has plaintext passwords (`"admin123"`). DataSeeder needs update to use hashed passwords. Existing dev databases will have unhashable passwords → requires re-seed or migration script.
2. **Refresh token storage in Usuario entity**: Adding refresh token fields to Usuario means a new EF migration. The token rotation logic (old token invalidated on refresh) must be carefully implemented to avoid race conditions.
3. **Client-side token expiry race**: If multiple 401s fire simultaneously before the first refresh completes, all will fail. The Axios interceptor needs a queue mechanism (promise cache) to batch concurrent 401s into a single refresh.
4. **No existing test coverage**: Neither backend nor frontend has auth-specific tests. Adding them as part of this phase adds effort but is critical for security.
5. **CORS prod readiness**: Current CORS is locked to `localhost:5173`. Production deployment will need dynamic origin configuration.

## PR Strategy Suggestion

Split into **4 PRs** to respect the 400-line review budget:

### PR 1: Backend Auth Foundation
- Refactor AuthController → MediatR (LoginCommand, LoginCommandHandler)
- Add JwtProvider to Infrastructure
- Add IUsuarioRepository + UsuarioRepository
- Add password hashing (BCrypt)
- Add Usuario entity migration (RUT, FailedLoginAttempts, LockedUntil, LastLogin)
- Add `POST /api/auth/me` endpoint
- Update DataSeeder to use hashed passwords
- **Lines**: ~300-400
- **Dependencies**: None (Fase 0 complete)

### PR 2: Refresh Token & Frontend Auth Context
- Backend: Add refresh token fields to Usuario, add `POST /api/auth/refresh` and `POST /api/auth/logout`
- Frontend: Refactor AuthContext to support refresh token lifecycle
- Frontend: Add Axios refresh interceptor with queue
- Frontend: Add auto-login verification on mount
- **Lines**: ~250-350
- **Dependencies**: PR 1

### PR 3: Login UI & Route Protection
- Refactor LoginPage to use atoms + AuthLayout + Zod + React Hook Form
- Add role-based protection to ProtectedRoute
- Add /perfil route + ProfilePage
- Add /logout route
- **Lines**: ~200-300
- **Dependencies**: PR 2 (needs new auth context)

### PR 4: Admin User Management
- Backend: UsuariosController with CRUD + ResetPassword
- Frontend: UsuariosPage with DataGrid + create/edit modal
- Backend: Add IUsuarioRepository methods (ListAsync, CreateAsync, UpdateAsync, etc.)
- **Lines**: ~300-400
- **Dependencies**: PR 3 (needs ProtectedRoute with role check)

## Ready for Proposal

**Yes** — proceed to sdd-propose with the 4-PR strategy and Clean Architecture refactoring approach.

Key decisions for the orchestrator to confirm:
1. Password hashing algorithm: BCrypt vs ASP.NET Core Identity PasswordHasher
2. Refresh token storage: in Usuario entity (simple) vs dedicated RefreshToken table (auditable)
3. MFA: include in this phase or defer? Spec says DEBERÍA for MFA
4. ClaveÚnica (OIDC): include or defer? Spec says DEBE — may warrant a separate PR
