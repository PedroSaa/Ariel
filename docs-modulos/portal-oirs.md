# Módulo Portal Ciudadano / OIRS

## Qué es

Cubre la interacción con la ciudadanía a través de dos partes conectadas:

- **Portal Ciudadano** — sitio público donde el vecino consulta trámites, accede
  con ClaveÚnica e **ingresa solicitudes OIRS**.
- **OIRS** (Oficina de Información, Reclamos y Sugerencias) — gestión interna de
  esas solicitudes por parte de los funcionarios municipales.

## Funcionalidades

### Portal público
- Home, listado y detalle de trámites.
- Acceso con **ClaveÚnica** (OpenID, configurable y desactivable).
- **Ingreso de solicitud OIRS** por parte del ciudadano.
- **Seguimiento público** de una solicitud mediante código de seguimiento.

### Gestión interna OIRS
- Bandeja de oficina con las solicitudes recibidas.
- **Derivación** externa e **interna** (a otra unidad/funcionario).
- **Trazabilidad** completa del historial de la solicitud.
- **Respuesta** al ciudadano y **cierre** de la solicitud.
- **Notificaciones por correo** (adaptador SMTP con MailKit, desactivado por
  defecto; si no hay SMTP configurado, se registra por log).

## Entidades y dominio

- `SolicitudOirs` — solicitud ciudadana (estado, historial, respuestas).
- Value objects: `CodigoSeguimientoOirs`, `SolicitudOirsHistorialEntry`,
  `SolicitudOirsRespuestaEntry`.
- Interfaces: `IOirsRepository`, `IOirsNotificationDispatcher`, `IEmailSender`.

Archivos:
- `api/DocFlow.Domain/Entities/SolicitudOirs.cs`
- `api/DocFlow.Domain/ValueObjects/`
- `api/DocFlow.Domain/Interfaces/`

## Casos de uso (Application)

- OIRS: `DerivarOirs`, `DerivarInternoOirs`, `ResponderOirs`, `CerrarOirs`,
  `GetOirsTrazabilidad`.
- Portal: `CrearOirsPortal` (Command), `GetOirsSeguimientoPublico` (Query).

Carpetas: `api/DocFlow.Application/Oirs/`, `api/DocFlow.Application/Portal/`

## Infraestructura

- `OirsRepository`, `OirsNotificationDispatcher`.
- Envío de correo: `IEmailSender` con `SmtpEmailSender` (MailKit) y
  `LoggingEmailSender` como fallback, seleccionado por `SmtpOptions`.
- Configuración: sección `Smtp` en `appsettings.json` (`Enabled: false` por defecto).

## API

**OIRS interno (`/api/oirs`)**

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/oirs/{id}` | Detalle de solicitud |
| GET | `/api/oirs/oficina/bandeja` | Bandeja de la oficina |
| POST | `/api/oirs/{id}/derivar` | Derivación externa |
| POST | `/api/oirs/{id}/derivar-interno` | Derivación interna |
| GET | `/api/oirs/{id}/trazabilidad` | Historial / trazabilidad |
| POST | `/api/oirs/{id}/responder` | Responder al ciudadano |
| POST | `/api/oirs/{id}/cerrar` | Cerrar solicitud |

**Portal público (`/api/portal`)**

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/portal/home` | Datos del home |
| GET | `/api/portal/tramites` | Listado de trámites |
| GET | `/api/portal/tramites/{id}` | Detalle de trámite |
| POST | `/api/portal/oirs` | Ingresar solicitud OIRS |
| GET | `/api/portal/oirs/{codigo}` | Seguimiento público por código |
| GET | `/api/portal/auth/claveunica/...` | Flujo ClaveÚnica |

Controladores: `OirsController`, `PortalController` (en `api/DocFlow.Api/Controllers/`).

## Frontend

- Hooks: `useOirs.ts`, `usePortal.ts`
- API: `ui/src/lib/api/oirs.ts`, `ui/src/lib/api/portal.ts`
- Tipos: `ui/src/types/oirs.ts`, `ui/src/types/portal.ts`
- Páginas internas: `OirsPage`, `OirsDetailPage`, `OirsOficinaPage`
- Páginas portal: `ui/src/pages/portal/` (`PortalHomePage`, `PortalOirsPage`,
  `PortalOirsSeguimientoPage`) + `PortalLayout`
- Ruta pública de seguimiento: `/portal/oirs/seguimiento`

## Notas

- ClaveÚnica y SMTP vienen **desactivados** por defecto y se activan por
  configuración; sus credenciales se inyectan por entorno (no versionadas).
