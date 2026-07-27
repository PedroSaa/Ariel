# User Authentication Specification

## Purpose

Secure authentication system with JWT access tokens, refresh token rotation, password hashing via ASP.NET Core Identity PasswordHasher, and account management endpoints. Replaces the current plaintext-password AuthController with Clean Architecture CQRS via MediatR.

## Requirements

### Requirement: Auth Clean Architecture Refactor (REQ-01)

The system MUST refactor AuthController to use MediatR commands/queries. Password comparison MUST use `IPasswordHasher<Usuario>`. JWT generation MUST be extracted to `IJwtProvider`.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| MediatR delegation | POST /api/auth/login request | AuthController receives it | Delegates to `IMediator.Send(new LoginCommand(...))` |
| Password hashing | Login attempt with credentials | `LoginCommandHandler` verifies | Uses `IPasswordHasher.VerifyHashedPassword`, never string equality |
| Token provider | Any auth endpoint needs a JWT | Controller calls `IJwtProvider` | Delegates token creation to the injected provider |

### Requirement: Password Hashing (REQ-02)

The system MUST hash passwords using `PasswordHasher<Usuario>` (PBKDF2). Plaintext storage is FORBIDDEN.

- **GIVEN** a new password during user creation  
  **WHEN** `PasswordHasher.HashPassword(usuario, password)` is called  
  **THEN** the result is stored in `Usuario.PasswordHash`
- **GIVEN** a stored hash and login password  
  **WHEN** `VerifyHashedPassword` returns `Success`  
  **THEN** login proceeds; on `Failed`, login is rejected with 401

### Requirement: JwtProvider Service (REQ-03)

The system MUST provide an `IJwtProvider` with `GenerateAccessToken(Usuario)`, `GenerateRefreshToken()`, `ValidateToken(string)`. Access tokens SHALL expire in 8h, refresh tokens SHALL be 256-bit random with 7-day expiry.

- **GIVEN** a valid Usuario  
  **WHEN** `GenerateAccessToken` is called  
  **THEN** returns JWT with claims: `nameidentifier` (Id), `role` (Rol), `exp` = UTC+8h
- **GIVEN** no input  
  **WHEN** `GenerateRefreshToken` is called  
  **THEN** returns 32 bytes from `RandomNumberGenerator`

### Requirement: Login Endpoint (REQ-04)

`POST /api/auth/login` MUST accept `{ email, password }` and return `{ accessToken, refreshToken, user }` on success, or 401 on failure. Inactive accounts SHALL NOT reveal existence.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Valid credentials | Active user with valid email+password | POST /api/auth/login | 200 + `{ accessToken, refreshToken, user: { id, nombre, email, rut, rol, departamentoId } }` |
| Invalid credentials | Wrong email or password | POST /api/auth/login | 401 `{ message: "Email o contraseña incorrectos." }` |
| Inactive user | Deactivated account | Login attempted with valid creds | 401, no account-existence leak |

### Requirement: /me Endpoint (REQ-05)

`GET /api/auth/me` MUST return the authenticated user's profile. Requires valid Bearer token.

- **GIVEN** a valid Bearer token **WHEN** GET /api/auth/me **THEN** 200 + `{ id, nombre, email, rut, rol, departamentoId, activo }`
- **GIVEN** no/invalid token **WHEN** GET /api/auth/me **THEN** 401 Unauthorized

### Requirement: Refresh Token Endpoint (REQ-06)

`POST /api/auth/refresh` MUST accept `{ refreshToken }`, validate it against the stored hashed token, rotate it (invalidate old, issue new), and return a fresh `{ accessToken, refreshToken }`. Tokens are one-time use.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Valid token | Unexpired refresh token stored in `Usuario.RefreshToken` | POST /api/auth/refresh with that token | 200 + new `{ accessToken, refreshToken }`, old token cleared |
| Replay attack | Token already rotated | POST /api/auth/refresh with it | 401, ALL active tokens for that user invalidated |

### Requirement: Logout Endpoint (REQ-07)

`POST /api/auth/logout` MUST invalidate the user's stored refresh token. Requires valid Bearer token.

- **GIVEN** an authenticated session with stored refresh token **WHEN** POST /api/auth/logout **THEN** `Usuario.RefreshToken` and `RefreshTokenExpiry` are cleared, 200 OK

### Requirement: Usuario Entity Extensions (REQ-08)

The system MUST extend Usuario with: `Rut` (string), `RefreshTokenHash` (string?), `RefreshTokenExpiry` (DateTime?), `FailedLoginAttempts` (int, default 0), `LockedUntil` (DateTime?), `LastLogin` (DateTime?).

- **GIVEN** `Usuario.Crear` factory **WHEN** invoked with new `rut` parameter **THEN** `Rut` is set, `FailedLoginAttempts = 0`, all nullable fields null
- **GIVEN** an existing Usuario **WHEN** `SetRefreshToken(token, expiry)` is called **THEN** `RefreshTokenHash` and `RefreshTokenExpiry` are updated
- **GIVEN** `FailedLoginAttempts >= 5` **WHEN** login attempt fails **THEN** `LockedUntil` is set to UTC now + 15 min

### Requirement: IUsuarioRepository (REQ-09)

The system MUST provide `IUsuarioRepository` in `DocFlow.Domain.Interfaces`. It SHALL extend `IRepository<Usuario>` with: `GetByEmailAsync(string)`, `GetByRutAsync(string)`, `GetByIdAsync(Guid)`, `ListAsync()`, `AddAsync(Usuario)`, `UpdateAsync(Usuario)`.

- **GIVEN** user `test@docflow.cl` exists **WHEN** `GetByEmailAsync("test@docflow.cl")` **THEN** returns Usuario or null
- **GIVEN** a new Usuario **WHEN** `AddAsync` + `SaveChangesAsync` **THEN** record is persisted

### Requirement: Seed Data Migration (REQ-10)

The DataSeeder MUST hash all existing passwords via `PasswordHasher` before seeding. The `SetPassword` method signature MAY accept raw password and hash it internally.

- **GIVEN** DataSeeder runs with plaintext `"admin123"` **WHEN** inspecting `Usuario.PasswordHash` after seed **THEN** all 3 users have valid hashed passwords (PBKDF2)
- **GIVEN** a login attempt with `"admin123"` **WHEN** `VerifyHashedPassword` is called **THEN** returns `Success` for all 3 seeded users
