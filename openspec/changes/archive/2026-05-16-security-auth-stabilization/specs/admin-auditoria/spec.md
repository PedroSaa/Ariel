# Delta for Admin Auditoria

## ADDED Requirements

### Requirement: Auth Domain Event Handlers (REQ-16)

The system MUST provide 5 MediatR `INotificationHandler<T>` implementations that listen for auth domain events and write corresponding `RegistroAuditoria` entries. Each handler SHALL inject `IAuditoriaRepository` and record after successful handling.

| Domain Event | Accion | Entidad | EntidadId | Detalle |
|-------------|--------|---------|-----------|---------|
| `UsuarioAutenticado` | `AutenticacionExitosa` | `Usuario` | UsuarioId | `{ ip, metodo: "password" / "claveunica" / "totp" }` |
| `UsuarioBloqueado` | `CuentaBloqueada` | `Usuario` | UsuarioId | `{ duracionMinutos: 30, intentosFallidos }` |
| `MFAActivado` | `MFAActivado` | `Usuario` | UsuarioId | `{ accion: "activar" / "desactivar" }` |
| `SesionCerrada` | `SesionCerrada` | `Usuario` | UsuarioId | `{ ip }` |
| `RefreshTokenRotado` | `RefreshTokenRotado` | `Usuario` | UsuarioId | `{ tokenExpirado: false }` |

#### Scenario: UsuarioAutenticado handler writes audit
- GIVEN `UsuarioAutenticado` event with UsuarioId=123, ip="10.0.0.1", metodo="password"
- WHEN handler processes the event
- THEN `IAuditoriaRepository.Add` is called with Accion="AutenticacionExitosa", EntidadId="123", Detalle containing ip and metodo

#### Scenario: UsuarioBloqueado handler writes audit
- GIVEN `UsuarioBloqueado` event after 5 failed attempts
- WHEN handler processes
- THEN audit entry written with Accion="CuentaBloqueada", Detalle includes duracionMinutos=30 and intentosFallidos

#### Scenario: MFAActivado handler for enable
- GIVEN `MFAActivado` event with enable=true
- WHEN handler processes
- THEN audit entry with Accion="MFAActivado", Detalle `{ accion: "activar" }`

#### Scenario: MFAActivado handler for disable
- GIVEN `MFAActivado` event with enable=false
- WHEN handler processes
- THEN audit entry with Accion="MFAActivado", Detalle `{ accion: "desactivar" }`

#### Scenario: SesionCerrada handler
- GIVEN `SesionCerrada` event
- WHEN handler processes
- THEN audit entry written with Accion="SesionCerrada"

#### Scenario: RefreshTokenRotado handler
- GIVEN `RefreshTokenRotado` event
- WHEN handler processes
- THEN audit entry written with Accion="RefreshTokenRotado", Detalle `{ tokenExpirado: false }`
