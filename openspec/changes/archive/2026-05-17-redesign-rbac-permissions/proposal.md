# Propuesta: Rediseño RBAC con Permisos Granulares

## Intención

El modelo actual — enum `RolUsuario` con 8 valores fijos + `[Authorize(Roles)]` — no satisface las specs que exigen permisos granulares para Security + Administration. Necesitamos entidad `Permiso`, relación N:N con `Rol`, y sistema `[HasPermission]` que coexista sin romper lo existente.

## Por qué ahora

La exploración confirmó un gap arquitectónico, no cosmético. Migrar ahora (8 roles, ~28 permisos base) es más barato que después con 20+ roles. La UI admin de roles ya espera checkboxes de permisos y hoy muestra placeholders.

## Alcance

### In Scope
- Entidades `Permiso` y `RolPermiso` en Domain
- EF Config + Migration + Seed (~28 permisos base)
- `PermissionAuthorizationHandler` + `[HasPermission]` attribute
- Endpoints: GET /api/admin/permisos, PUT /api/admin/roles/{id}/permisos
- UI admin: panel de checkboxes en edición de roles
- Hook `useHasPermission` + `ProtectedRoute` extendido
- Coexistencia total con `[Authorize(Roles)]`

### Out of Scope
- Migrar controladores de Bandeja, Documentos, RRHH, etc.
- Multi-rol por usuario
- Permisos a nivel de instancia
- Roles anidados / herencia
- Caché distribuida de permisos

## Capacidades

### Nuevas Capacidades
- `permission-management`: catálogo y asignación de permisos granulares a roles

### Capacidades Modificadas
- `roles-management`: los roles ahora incluyen permisos asignables vía API y UI

## Enfoque

Dos sistemas de autorización conviven sin interferencia:
1. `[Authorize(Roles)]` se mantiene intacto — cero cambios
2. `[HasPermission("...")]` se agrega via `IAuthorizationHandler`

Seed replica la matriz actual de `PermisosDto`. Roles de sistema reciben permisos automáticamente. Usuarios con `RolId` nulo se migran desde su enum actual. Cache por request (scoped). JWT claims como optimización futura.

## Áreas Afectadas

| Área | Impacto |
|------|---------|
| Domain/Entities/ | Nuevo: Permiso, RolPermiso; Mod: Rol |
| Application/Common/Authorization/ | Nuevo: PermissionRequirement, Handler, HasPermission |
| Application/Admin/Permisos/ | Nuevo: Queries y Commands |
| Infrastructure/Data/ | Nuevo: EF Configs, migration, seed |
| Api/Controllers/ | Nuevo: PermisosController |
| Api/Program.cs | Mod: registro de policies |
| ui/src/hooks/ | Nuevo: usePermissions |
| ui/src/pages/admin/ | Mod: AdminRolesPage, AdminUsuariosPage |
| ui/src/components/templates/ | Mod: ProtectedRoute, AppLayout |

## Riesgos

| Riesgo | Prob. | Mitigación |
|--------|-------|------------|
| Romper auth existente | Baja | Cero cambios a `[Authorize(Roles)]` |
| Permisos seed inconsistentes | Media | Validar contra matriz actual y specs |
| Performance (cada request a BD) | Media | Cache scoped por request |
| Usuarios con RolId nulo | Alta | Script migración basado en enum actual |

## Rollback

1. Migration: `dotnet ef migrations remove` (sin deploy) o SQL DOWN script
2. Revertir commits de seed y frontend
3. `[Authorize(Roles)]` garantiza auth funcional durante todo el rollback

## Dependencias

- Ninguna externa. Depende del spec `roles-management` existente (se modifica)
- UI de roles actual debe estar desplegada para ver los cambios

## Criterios de Éxito

- Seed de permisos se ejecuta correctamente en BD nueva y existente
- `[HasPermission]` permite/rechaza según permisos sin romper `[Authorize(Roles)]`
- UI admin de roles persiste asignación de permisos vía checkboxes
- `useHasPermission` retorna correcto en frontend
- Tests existentes pasan sin modificación
- Todos los usuarios tienen RolId asignado post-migración
