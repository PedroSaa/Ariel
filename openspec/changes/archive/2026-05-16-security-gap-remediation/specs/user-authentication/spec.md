# Delta para user-authentication

## ADDED Requirements

### Requirement: Password Change Event (REQ-12-ext)

El sistema DEBE emitir un nuevo evento `PasswordCambiado` cuando se realiza un cambio de contraseña (por usuario o por admin). El evento SHALL incluir `UsuarioId`, `timestamp`, `iniciadoPor` (string: `"usuario"` | `"admin"`), `adminId` (Guid?).

#### Scenario: Usuario cambia su propia contraseña
- GIVEN usuario autenticado
- WHEN POST /api/auth/change-password con nueva contraseña válida
- THEN se emite `PasswordCambiado` con `iniciadoPor="usuario"`, `adminId=null`

#### Scenario: Admin cambia contraseña de otro usuario
- GIVEN admin autenticado con rol Administrador
- WHEN POST /api/admin/usuarios/{id}/reset-password
- THEN se emite `PasswordCambiado` con `iniciadoPor="admin"`, `adminId={adminId}`

## MODIFIED Requirements

### Requirement: Auth Domain Event Emission (REQ-12)

The system MUST raise domain events for auth operations. Each event SHALL include `UsuarioId`, `timestamp`, and context fields relevant to the operation:

| Domain Event | Context Fields |
|---|---|
| `UsuarioAutenticado` | `ip` (string), `metodo` (string: `"password"` \| `"claveunica"` \| `"totp"`) |
| `UsuarioBloqueado` | `duracionMinutos` (int), `intentosFallidos` (int), `origen` (string: `"auto"` \| `"manual"`) |
| `PasswordCambiado` | `iniciadoPor` (string: `"usuario"` \| `"admin"`), `adminId` (Guid?) |
| `MFAActivado` | `accion` (string: `"activar"` \| `"desactivar"`) |
| `SesionCerrada` | `ip` (string) |
| `RefreshTokenRotado` | `tokenExpirado` (bool) |

El campo `ip` en eventos `UsuarioAutenticado` y `SesionCerrada` DEBE resolverse desde `HttpContext.Connection.RemoteIpAddress`. El valor `"unknown"` SOLO se acepta cuando no hay conexión HTTP activa (background jobs). El `UsuarioBloqueado` ahora incluye `origen` para distinguir bloqueo automático (5 fallos) de bloqueo manual (admin).

(Previously: tabla sin `PasswordCambiado`; `UsuarioBloqueado` sin campo `origen`; IP sin especificar resolución desde HttpContext)

#### Scenario: Login emite UsuarioAutenticado con IP real
- GIVEN credenciales válidas
- WHEN login exitoso desde IP 10.0.0.1
- THEN `UsuarioAutenticado` se emite con `ip="10.0.0.1"` y `metodo`

#### Scenario: Bloqueo manual emite UsuarioBloqueado
- GIVEN admin ejecuta bloqueo sobre usuario activo
- WHEN PUT /api/admin/usuarios/{id}/bloquear
- THEN `UsuarioBloqueado` se emite con `origen="manual"`, `duracionMinutos=30`

#### Scenario: Bloqueo automático emite UsuarioBloqueado
- GIVEN 5to intento fallido consecutivo
- WHEN se aplica lockout
- THEN `UsuarioBloqueado` se emite con `origen="auto"`, `duracionMinutos=30`, `intentosFallidos=5`

#### Scenario: Cambio de contraseña emite PasswordCambiado
- GIVEN usuario cambia su contraseña exitosamente
- WHEN `ChangePasswordHandler` completa
- THEN `PasswordCambiado` se emite con `iniciadoPor="usuario"`

#### Scenario: Logout emite SesionCerrada con IP real
- GIVEN usuario autenticado
- WHEN POST /api/auth/logout
- THEN `SesionCerrada` se emite con `ip` desde `RemoteIpAddress`
