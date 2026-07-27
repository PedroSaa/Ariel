# Delta para admin-auditoria

## MODIFIED Requirements

### Requirement: Auth Domain Event Handlers (REQ-16)

The system MUST provide 6 MediatR `INotificationHandler<T>` implementations that listen for auth domain events and write corresponding `RegistroAuditoria` entries. Each handler SHALL inject `IAuditoriaRepository` and record after successful handling.

| Domain Event | Accion | Entidad | EntidadId | Detalle |
|-------------|--------|---------|-----------|---------|
| `UsuarioAutenticado` | `AutenticacionExitosa` | `Usuario` | UsuarioId | `{ ip, metodo: "password" / "claveunica" / "totp" }` |
| `UsuarioBloqueado` | `CuentaBloqueada` | `Usuario` | UsuarioId | `{ duracionMinutos, intentosFallidos, origen: "auto" / "manual" }` |
| `PasswordCambiado` | `PasswordCambiado` | `Usuario` | UsuarioId | `{ iniciadoPor: "usuario" / "admin", adminId }` |
| `MFAActivado` | `MFAActivado` | `Usuario` | UsuarioId | `{ accion: "activar" / "desactivar" }` |
| `SesionCerrada` | `SesionCerrada` | `Usuario` | UsuarioId | `{ ip }` |
| `RefreshTokenRotado` | `RefreshTokenRotado` | `Usuario` | UsuarioId | `{ tokenExpirado: false }` |

(Previously: tabla sin `PasswordCambiado`; `UsuarioBloqueado` Detalle sin campo `origen`)

#### Scenario: PasswordCambiado handler escribe auditoría
- GIVEN `PasswordCambiado` event con `UsuarioId=123`, `iniciadoPor="admin"`, `adminId=456`
- WHEN handler procesa el evento
- THEN `IAuditoriaRepository.Add` es llamado con `Accion="PasswordCambiado"`, `EntidadId="123"`, `Detalle` conteniendo `iniciadoPor` y `adminId`

#### Scenario: UsuarioBloqueado handler incluye origen
- GIVEN `UsuarioBloqueado` event con `origen="manual"`
- WHEN handler procesa
- THEN Detalle incluye `origen: "manual"`

#### Scenario: Autenticación registra IP real
- GIVEN `UsuarioAutenticado` con `ip="10.0.0.1"`
- WHEN handler procesa
- THEN Detalle.ip = `"10.0.0.1"` (nunca `"unknown"` cuando hay conexión HTTP activa)
