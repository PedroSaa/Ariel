# Propuesta: fix-security-admin-contracts

## Intención

Cerrar brechas de contrato entre el código actual y las 4 fuentes spec autoritativas (`specs.md`, `api/specs.md`, `ui/specs.md`, `api/ERD.md`) en Seguridad/Autenticación (módulo 14) y Administración del Sistema (módulo 20). Sin rediseños arquitectónicos.

## Alcance

### In Scope
- Route aliases `/api/usuarios`, `/api/roles` que deleguen a controllers admin existentes
- Login MFA: migrar `mfaCode` opcional al body de login (compatible con endpoint separado actual)
- DTO permisos: `reportes` pasa de `bool` a `string` (`"ver"` / `"none"`)
- ERD alignment: agregar `ClaveUnicaId` (string?) a entity Usuario + migration
- Reset-password: retornar `{ "newPassword" }` en response
- Roles: agregar `GET /api/admin/roles/{id}`
- Integraciones: ruta por nombre string (`{servicio}`) — mantener GUID como alias
- Auditoría: endpoint `GET /api/admin/auditoria/exportar` + filtro `accion`
- Respaldos: alias `POST /api/admin/respaldos` + alinear ruta config (`/configuracion`)

### Out of Scope
- RBAC granular basado en permisos (nuevas entidades Permiso/RolPermiso)
- Configuración estructurada (key-value a objeto tipado)
- Auth rewrite (policies, authorization handlers)
- UI: matriz permisos, formulario config completo, tabla auditoría extendida

## Capacidades

### Nuevas Capacidades
- `user-catalog-routes`: endpoints `/api/usuarios` y `/api/roles` como catálogo público de consulta

### Capacidades Modificadas
- `user-authentication`: unificación login MFA, formato permisos en response
- `admin-user-management`: campo ClaveUnicaId, response reset-password con newPassword
- `roles-management`: endpoint `GET /api/admin/roles/{id}`
- `admin-integraciones`: ruta por nombre de servicio (`{servicio}`)
- `admin-auditoria`: endpoint exportar + filtro por acción
- `admin-respaldos`: alias ruta trigger, ruta config (`/config` → `/configuracion`)

## Enfoque

12 fixes independientes y retrocompatibles. Rutas viejas se mantienen como alias. Ninguno requiere migración compleja ni cambia lógica de negocio. Secuencia: entity → DTOs → controllers → tests.

## Áreas Afectadas

| Área | Impacto | Descripción |
|------|---------|-------------|
| `Api/Controllers/` | Modificado | 6 controllers con nuevos endpoints/rutas alias |
| `Application/Common/DTOs/` | Modificado | PermisosDto, ResetPasswordResponse |
| `Domain/Entities/Usuario.cs` | Modificado | Nuevo campo ClaveUnicaId |
| `Infrastructure/Data/` | Modificado | Migration ClaveUnicaId |

## Riesgos

| Riesgo | Prob. | Mitigación |
|--------|-------|------------|
| Ruta nueva rompe frontend existente | Baja | Rutas viejas se mantienen como alias |
| Migration ClaveUnicaId conflictiva | Baja | Nullable, sin seed, additive |
| Cambio DTO permisos rompe consumo frontend | Baja | Backward-compatible parsing (acepta bool y string) |

## Rollback

Revert del commit. Migración additive (nullable), sin datos que migrar. Rutas viejas nunca se eliminaron. Zero-downtime.

## Dependencias

Ninguna. Es prerrequisito para cambios futuros (auditoría enriquecida, RBAC).

## Criterios de Éxito

- [ ] `GET /api/usuarios` y `GET /api/roles` responden delegando a admin existente
- [ ] `POST /api/auth/login` acepta `mfaCode` en body (único endpoint)
- [ ] Login response retorna `permisos.reportes` como `"ver"` | `"none"`
- [ ] Usuario entity tiene `ClaveUnicaId` (nullable, string)
- [ ] `POST /api/admin/usuarios/{id}/reset-password` retorna `{ "newPassword" }`
- [ ] `GET /api/admin/roles/{id}` retorna detalle del rol
- [ ] `GET /api/admin/auditoria/exportar` descarga archivo CSV
- [ ] `POST /api/admin/respaldos` inicia backup (alias de `/trigger`)
- [ ] Todas las rutas viejas siguen funcionando sin cambios
