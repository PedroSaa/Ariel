# Delta for Domain Entities Phase 0

## MODIFIED Requirements

### Requirement: Usuario Entity Extensions

The Usuario entity MUST be extended with authentication security fields: `Rut` (string), `RefreshTokenHash` (string?), `RefreshTokenExpiry` (DateTime?), `FailedLoginAttempts` (int), `LockedUntil` (DateTime?), `LastLogin` (DateTime?). The `Crear()` factory signature SHALL accept a `rut` parameter. A new `SetRefreshToken(string hash, DateTime expiry)` method SHALL update the token fields.
(Previously: Usuario had only basic fields: Id, NombreCompleto, Email, Rol, DepartamentoId, Activo, PasswordHash, CreadoEn, ActualizadoEn)

#### Scenario: Create user with RUT
- GIVEN the `Usuario.Crear` factory method
- WHEN invoked with valid nombre, email, rol, and rut
- THEN Rut is set, FailedLoginAttempts=0, RefreshTokenHash/LockedUntil/LastLogin are null

#### Scenario: Store and rotate refresh token
- GIVEN an existing Usuario with a stored RefreshTokenHash
- WHEN `SetRefreshToken(newHash, newExpiry)` is called
- THEN RefreshTokenHash = newHash, RefreshTokenExpiry = newExpiry

#### Scenario: Track failed login attempts
- GIVEN a Usuario with FailedLoginAttempts=3
- WHEN `IncrementFailedAttempts()` is called
- THEN FailedLoginAttempts=4
- WHEN FailedLoginAttempts reaches 5 and `IncrementFailedAttempts()` is called
- THEN LockedUntil is set to UTC now + 15 minutes, FailedLoginAttempts reset to 0

#### Scenario: Record last login
- GIVEN an authenticated session
- WHEN login succeeds
- THEN `SetLastLogin(DateTime.UtcNow)` updates LastLogin

### Requirement: IUsuarioRepository (New)

The system MUST provide `IUsuarioRepository` in `DocFlow.Domain.Interfaces`. It SHALL include: `GetByIdAsync(Guid)`, `GetByEmailAsync(string)`, `GetByRutAsync(string)`, `ListAsync()`, `AddAsync(Usuario)`, `UpdateAsync(Usuario)`.
(Previously: No IUsuarioRepository existed — auth operations used DbContext directly)

#### Scenario: Find by email
- GIVEN a Usuario with Email "test@docflow.cl"
- WHEN `GetByEmailAsync("test@docflow.cl")` is called
- THEN the matching Usuario is returned, or null if not found
