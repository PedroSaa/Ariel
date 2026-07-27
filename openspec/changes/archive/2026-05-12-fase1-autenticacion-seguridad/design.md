# Design: Fase 1 — Autenticación y Seguridad

## Technical Approach

4 PRs secuenciales que transforman el AuthController actual (plaintext passwords, DbContext directo, JWT inline) a Clean Architecture con CQRS/MediatR. Backend sigue el patrón Bandeja: `Command/Handler/Validator` en Application, `I{Feature}Repository` en Domain, `Repository` en Infrastructure, DI registration. Frontend extiende AuthContext existente con refresh token lifecycle + interceptor 401, y refactoriza LoginPage usando AuthLayout + atoms + RHF + Zod.

## Architecture Decisions

| Decisión | Choice | Alternativas | Rationale |
|----------|--------|--------------|-----------|
| Password hashing | `IPasswordHasher<Usuario>` (ASP.NET Identity) | BCrypt, SCrypt | Built-in, PBKDF2 production-tested, 0 nuevas dependencies |
| JWT | `JwtBearer` + `SymmetricSecurityKey` | IdentityServer, custom | Ya configurado en Program.cs — solo extraer a IJwtProvider |
| Refresh storage | Usuario entity (hashed) | Tabla separada `RefreshTokens` | 1:1 con usuario, rotation simple via UpdateAsync, evita nueva entity + migration |
| Auth state | Context + useReducer | Zustand, Redux | Ya implantado en Fase 0, consistente con AGENTS.md |
| Form validation | React Hook Form + Zod | Yup, Formik | Patrón Fase 0 existente (FormField molecule) |
| Repository pattern | Interface en Domain, impl en Infrastructure | DbContext directo | Sigue patrón `IBandejaRepository` / `BandejaRepository` ya establecido |

## Data Flow

```
Login → AuthController.Login → IMediator.Send(LoginCommand) → LoginHandler
  → IUsuarioRepository.GetByEmailAsync → IPasswordHasher.VerifyHashedPassword
  → IJwtProvider.GenerateAccessToken + GenerateRefreshToken
  → LoginResponse { accessToken, refreshToken, user }

Refresh → AuthController.Refresh → RefreshHandler
  → IUsuarioRepository.GetByEmailAsync → validate hash → rotate → new pair

401 retry → Axios interceptor → /api/auth/refresh → promise queue
  → single refresh call → resolve all queued requests → never redirect

Admin CRUD → UsuariosController [Authorize] → List/Create/Update/Toggle commands
  → IUsuarioRepository → paginated response / created user
```

## PR File Changes

### PR1: Backend Auth Foundation (17 files)

| File | Action | Summary |
|------|--------|---------|
| `Domain/Entities/Usuario.cs` | Modify | +Rut, RefreshTokenHash, RefreshTokenExpiry, FailedLoginAttempts, LockedUntil, LastLogin + methods SetRefreshToken, IncrementFailedAttempts, SetLastLogin. Update `Crear()` with rut param |
| `Domain/Interfaces/IUsuarioRepository.cs` | Create | GetByIdAsync, GetByEmailAsync, GetByRutAsync, ListAsync(search,pagination), AddAsync, UpdateAsync |
| `Application/Auth/Commands/LoginCommand.cs` | Create | `LoginCommand(string Email, string Password) : IRequest<LoginResponseDto>` + FluentValidation (email not empty, password not empty) |
| `Application/Auth/Commands/LoginCommandHandler.cs` | Create | Inject IUsuarioRepository + IPasswordHasher<Usuario> + IJwtProvider. Handle: GetByEmail → VerifyHashedPassword → GenerateAccessToken+RefreshToken → save refresh → return LoginResponseDto |
| `Application/Auth/Queries/GetCurrentUserQuery.cs` | Create | `GetCurrentUserQuery : IRequest<UserDto>`. Handler: reads NameIdentifier claim → GetByIdAsync → map to UserDto |
| `Application/Auth/DTOs/LoginResponseDto.cs` | Create | `record LoginResponseDto(string AccessToken, string RefreshToken, UserDto User)` |
| `Application/Auth/DTOs/UserDto.cs` | Create | `record UserDto(Guid Id, string Nombre, string Email, string Rut, string Rol, Guid? DepartamentoId, bool Activo)` |
| `Infrastructure/Auth/JwtProvider.cs` | Create | `IJwtProvider { GenerateAccessToken(Usuario) → string, GenerateRefreshToken() → string, ValidateToken(string) → ClaimsPrincipal? }`. Access: 8h con claims nameidentifier+role. Refresh: 32 bytes RNGCryptoServiceProvider, 7d expiry |
| `Infrastructure/Auth/PasswordHasherService.cs` | Create | `IPasswordHasherService { Hash(string) → string, Verify(string, string) → bool }`. Wraps `IPasswordHasher<Usuario>` para testabilidad (interface propia evita mockear sealed Identity types) |
| `Infrastructure/Repositories/UsuarioRepository.cs` | Create | EF Core queries: FindByEmail/FindByRut con tracking, ListAsync con skip/take/search, AddAsync/UpdateAsync con SaveChanges |
| `Infrastructure/Data/Configurations/UsuarioConfiguration.cs` | Modify | +rut (varchar(12) unique), refresh_token_hash (varchar(256)), refresh_token_expiry (timestamptz), failed_login_attempts (int default 0), locked_until (timestamptz nullable), last_login (timestamptz nullable) |
| `Infrastructure/DependencyInjection.cs` | Modify | +Scoped IUsuarioRepository → UsuarioRepository, IJwtProvider → JwtProvider, IPasswordHasherService → PasswordHasherService |
| `Api/Controllers/AuthController.cs` | Modify | Replace DbContext con IMediator + IUsuarioRepository. Login → Send(LoginCommand). Add GET /me → Send(GetCurrentUserQuery). Remove inline GenerarToken() |
| `Infrastructure/Data/DataSeeder.cs` | Modify | Inject IPasswordHasherService, hash "admin123" antes de Usuario.Crear. Remove plaintext comment |
| Migration | Add | New columns on usuarios table (auto via EF Migration) |

### PR2: Refresh Tokens (7 files)

| File | Action | Summary |
|------|--------|---------|
| `Application/Auth/Commands/RefreshTokenCommand.cs` | Create | Validate hash rotation: old hash matches → generate new pair → store new hash → return. Replay (old token reused) → invalidate ALL user tokens |
| `Application/Auth/Commands/LogoutCommand.cs` | Create | Clears RefreshTokenHash + RefreshTokenExpiry on user record |
| `Api/Controllers/AuthController.cs` | Modify | +POST /refresh (RefreshTokenCommand), +POST /logout (LogoutCommand, requiere auth) |
| `ui/src/contexts/AuthContext.tsx` | Modify | +refreshToken, +isRefreshing state. Auto-login on mount: if token exists → GET /me → SET_USER or LOGOUT. New action types: REFRESH_TOKEN, SET_REFRESHING |
| `ui/src/lib/http.ts` | Modify | 401 interceptor con promise queue: lock flag + pending queue. 1st 401 → call /refresh → resolve all. If refresh fails → LOGOUT + redirect |
| `ui/src/lib/api/auth.ts` | Modify | +refresh(), +logout(), +getMe() |
| `ui/src/types/auth.ts` | Create | LoginResponse, RefreshResponse, UserProfile, AuthState |

### PR3: Login UI + Route Protection + Profile (10 files)

| File | Action | Summary |
|------|--------|---------|
| `ui/src/pages/LoginPage.tsx` | Modify | AuthLayout wrapper + Button/Input atoms + FormField molecule + Zod schema (email valid, password min 8) + RHF useForm + useMutation(TanStack Query). Remove hardcoded creds + test user box |
| `ui/src/components/templates/ProtectedRoute.tsx` | Modify | +allowedRoles?: string[]. If allowedRoles && !allowedRoles.includes(state.user.rol) → Navigate to "/" or 403 page |
| `ui/src/pages/ProfilePage.tsx` | Create | AppLayout > sección info (nombre, email, rut, rol Badge, departamento) + sección editar (RHF+Zod, FormField pattern) + sección cambiar password (currentPassword, newPassword, confirmPassword con Zod refine). TanStack Query mutations |
| `ui/src/routes/index.tsx` | Modify | +/perfil (ProfilePage lazy), ruta /logout (AuthContext.logout + Navigate /login) |
| `Application/Auth/Commands/UpdateProfileCommand.cs` | Create | `UpdateProfileCommand(Guid UsuarioId, string? NombreCompleto, string? Email)` + Validator + Handler → UpdateAsync |
| `Application/Auth/Commands/ChangePasswordCommand.cs` | Create | `ChangePasswordCommand(Guid UsuarioId, string CurrentPassword, string NewPassword)` + Validator (8+, upper, lower, digit) + Handler (verify current, hash new, invalidate refresh tokens) |
| `Api/Controllers/AuthController.cs` | Modify | +PUT /profile (UpdateProfileCommand), +PUT /profile/password (ChangePasswordCommand) |
| `ui/src/lib/api/auth.ts` | Modify | +updateProfile(), +changePassword() |

### PR4: Admin User CRUD (14 files)

| File | Action | Summary |
|------|--------|---------|
| `Application/Usuarios/Commands/CreateUsuarioCommand.cs` | Create | `CreateUsuarioCommand(Nombre, Email, Rut, Rol, DepartamentoId?, Password)` + Validator (email unique, rut unique, password policy). Handler: hash password → AddAsync |
| `Application/Usuarios/Commands/UpdateUsuarioCommand.cs` | Create | Partial update (nombre, email, rol, departamento). Validator check email/rut uniqueness excluding self |
| `Application/Usuarios/Commands/ToggleUsuarioActiveCommand.cs` | Create | Toggle Activo flag. Si desactiva → invalidate refresh tokens |
| `Application/Usuarios/Commands/ResetPasswordCommand.cs` | Create | Generate temp password (12 chars alfanumérico), hash, update, return temp |
| `Application/Usuarios/Queries/ListUsuariosQuery.cs` | Create | `ListUsuariosQuery(string? Search, int Page, int PageSize) : IRequest<PaginatedResult<UsuarioListDto>>`. Search filtra nombre/email/rut |
| `Application/Usuarios/Queries/GetUsuarioQuery.cs` | Create | GetById → UsuarioDetailDto (incluye departamento nombre) |
| `Application/Usuarios/DTOs/` | Create | UsuarioListDto, UsuarioDetailDto, PaginatedResponse<T> (Items, Total, Page, PageSize) |
| `Api/Controllers/UsuariosController.cs` | Create | `[Authorize(Roles="Administrador,Operador")] [Route("api/admin/usuarios")]`. Endpoints: GET / (list paginated), GET /{id}, POST / (create 201), PUT /{id}, PUT /{id}/activar, PUT /{id}/desactivar, POST /{id}/reset-password. Duplicate email → 409 Conflict |
| `ui/src/pages/admin/UsuariosPage.tsx` | Create | AppLayout > SearchBar + DataGrid (columns: Nombre, Email, RUT, Rol Badge, Departamento, Activo Toggle, Acciones) + Pagination + ModalDialog create/edit (FormField pattern) + confirm dialog for toggle. TanStack Query useQuery + useMutation |
| `ui/src/routes/index.tsx` | Modify | +/admin/usuarios (lazy, ProtectedRoute con allowedRoles=["Administrador","Operador"]) |
| `ui/src/lib/api/usuarios.ts` | Create | listUsuarios(params), getUsuario(id), createUsuario(data), updateUsuario(id, data), toggleActive(id), resetPassword(id) |

## Interfaces / Contracts

### IJwtProvider
```csharp
public interface IJwtProvider
{
    string GenerateAccessToken(Usuario usuario);
    string GenerateRefreshToken();
    ClaimsPrincipal? ValidateToken(string token);
}
```

### IUsuarioRepository
```csharp
public interface IUsuarioRepository
{
    Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Usuario?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<Usuario?> GetByRutAsync(string rut, CancellationToken ct = default);
    Task<(IReadOnlyList<Usuario> Items, int Total)> ListAsync(string? search, int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(Usuario usuario, CancellationToken ct = default);
    Task UpdateAsync(Usuario usuario, CancellationToken ct = default);
}
```

### AuthContext Contract (frontend)
```typescript
interface AuthState {
  user: User | null;
  token: string | null;
  refreshToken: string | null;
  isAuthenticated: boolean;
  isRefreshing: boolean;
}
type AuthAction =
  | { type: 'LOGIN'; payload: { user: User; token: string; refreshToken: string } }
  | { type: 'LOGOUT' }
  | { type: 'SET_USER'; payload: User }
  | { type: 'REFRESH_TOKEN'; payload: { token: string; refreshToken: string } }
  | { type: 'SET_REFRESHING'; payload: boolean };
```

## Testing Strategy

| Layer | Coverage | Approach |
|-------|----------|----------|
| Domain | Usuario entity methods | xUnit: SetRefreshToken updates hash/expiry, IncrementFailedAttempts caps at 5, locking logic. Patrón `ExpedienteTests` |
| Application | LoginHandler (valid/invalid/inactive/locked), RefreshHandler (valid/replay/expired), ProfileHandler, CRUD handlers | xUnit + Moq IUsuarioRepository + IPasswordHasherService + IJwtProvider. Patrón handlers existentes |
| Infrastructure | JwtProvider (token gen/validation), PasswordHasherService (hash/verify consistency) | xUnit + test vectors. JwtProvider: verify claim types, expiry window |
| Frontend Unit | AuthContext reducer (LOGIN/LOGOUT/REFRESH_TOKEN/SET_USER), ProtectedRoute (role check), LoginPage validation states | Vitest + Testing Library + renderHook |
| Integration | AuthController full flow: login → /me → refresh → logout → replay refresh rejected | WebApplicationFactory con test DB |

## Migration / Rollout

- **EF Migration**: `dotnet ef migrations add AddUsuarioAuthFields` — add new columns (all nullable except rut which gets unique index). Auto-applied on dev startup via `Program.cs` + `MigrateAsync()`
- **Seed update**: `DataSeeder` ya corre en dev, passwords serán hasheadas automáticamente. Para dev DBs existentes: drop + recreate o manual re-seed
- **No rollback complexity**: cada PR es autónomo y reversible. Si PR2 falla, PR1 sigue funcionando (sin refresh tokens, login + /me operan)
- **Frontend deploy**: PR2 y PR3 deben deployarse juntos (nuevo AuthContext + interceptor + login page refactor, ambos requeridos)

## Open Questions

- [ ] MFA/TOTP y ClaveÚnica se postergan explícitamente (spec). Confirmar que no se requieren placeholders en entity ahora
- [ ] Lockout logic (5 failed attempts → locked 15 min) incluida en entity pero desactivada en PR1 — activar en PR2?
