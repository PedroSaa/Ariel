# Delta for admin-auditoria

## MODIFIED Requirements

### Requirement: RegistroAuditoria Entity

The system MUST have a `RegistroAuditoria` entity with fields: Id, UsuarioId, Accion, Entidad, EntidadId, Detalle, CreadoEn. `UsuarioId` MUST hold the authenticated admin's identifier from `ICurrentUser.UserId`. Records MUST be write-only (no update, no delete). EF migration is deferred.
(Previously: UsuarioId field existed without source contract; 11 handlers wrote Guid.Empty)

### Requirement: Audit Write via IAuditoriaRepository

Application handlers for write operations (users, departments, config) MUST inject `IAuditoriaRepository` and `ICurrentUser`. After successful persistence, they MUST record a `RegistroAuditoria` entry with `UsuarioId` set to `ICurrentUser.UserId`. If `ICurrentUser.UserId` is null (out-of-HTTP-context), handlers MUST fall back to `Guid.Empty` and log a warning.
(Previously: handlers injected only IAuditoriaRepository; UsuarioId was unspecified)

#### Scenario: Audit on user create
- GIVEN admin creates a user successfully
- WHEN the Application handler completes
- THEN a `RegistroAuditoria` entry is written with Accion="CrearUsuario", Entidad="Usuario", EntidadId={new id}, UsuarioId={authenticated admin ID}

#### Scenario: Audit on department deactivate
- GIVEN admin deactivates a department
- WHEN the Application handler completes
- THEN a `RegistroAuditoria` entry is written with Accion="DesactivarDepartamento", UsuarioId={authenticated admin ID}

#### Scenario: Audit with missing user context
- GIVEN ICurrentUser.UserId returns null
- WHEN the handler records audit
- THEN UsuarioId is written as Guid.Empty
- AND a warning is logged
