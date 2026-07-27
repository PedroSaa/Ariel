# Exploration: expand-haspermission-admin-surface

## Current State

El piloto `[HasPermission]` está activo únicamente en **AdminUsuariosController** (8 endpoints con `admin.usuarios.ver` y `admin.usuarios.editar`), como parte del cambio `connect-rbac-source-of-truth`. El resto de los 7 controllers del área Seguridad + Administración aún usan exclusivamente `[Authorize(Roles = "Administrador")]`.

La semilla (DataSeeder.cs) ya tiene **15 permisos del grupo "admin"** creados y asignados al rol Administrador — incluyendo `admin.departamentos`, `admin.configuracion`, `admin.integraciones`, `admin.auditoria.ver`, `admin.respaldos`, y los 5 permisos granulares de `admin.roles.*`. La infraestructura (`HasPermissionAttribute`, `PermissionAuthorizationHandler`, `PermissionService`) está completa y probada.

## Affected Areas

| Archivo | Por qué |
|---------|---------|
| `api/DocFlow.Api/Controllers/AdminDepartamentosController.cs` | 7 endpoints, 1 permiso (`admin.departamentos`) |
| `api/DocFlow.Api/Controllers/AdminAuditoriaController.cs` | 3 endpoints read-only, 1 permiso (`admin.auditoria.ver`) |
| `api/DocFlow.Api/Controllers/AdminConfiguracionController.cs` | 3 endpoints CRUD, 1 permiso (`admin.configuracion`) |
| `api/DocFlow.Api/Controllers/AdminIntegracionesController.cs` | 3 endpoints, 1 permiso (`admin.integraciones`) |
| `api/DocFlow.Api/Controllers/AdminRespaldosController.cs` | 10 endpoints, 1 permiso (`admin.respaldos`) |
| `api/DocFlow.Api/Controllers/RolesController.cs` | 7 endpoints, 5 permisos granulares (`admin.roles.*`) |
| `api/DocFlow.Api/Controllers/PermisosController.cs` | 1 endpoint read-only, sin permiso nuevo necesario |
| Tests correspondientes en `api/DocFlow.Api.Tests/` | Tests unitarios existentes; algunos necesitarán tests de integración HasPermission |

## Approaches

### Approach 1: 3 slices progresivos (recomendado)

**Slice 1 — 3 controllers de bajo riesgo:** AdminDepartamentos + AdminAuditoria + AdminConfiguracion
- Cada uno con 1 permiso único, sin endpoints de escritura sensibles
- Patrón idéntico al piloto de AdminUsuariosController
- PR estimado: < 200 líneas

**Slice 2 — 2 controllers de riesgo medio:** AdminIntegraciones + AdminRespaldos
- 1 permiso único cada uno, pero con operaciones más sensibles (API keys, descarga/restore de respaldos)
- PR estimado: < 250 líneas

**Slice 3 — 1 controller de riesgo alto:** RolesController
- 5 permisos granulares: `admin.roles.ver|crear|editar|eliminar|permisos`
- Operaciones críticas: crear/editar roles, asignar permisos granulares
- PR estimado: < 300 líneas

### Approach 2: Migración única de todos los controllers admin

Todos los controllers se migran en un solo cambio.

- Pros: Menos overhead de coordinación
- Cons: ~750 líneas estimadas, difícil de revisar, alto riesgo de regresión

### Approach 3: Solo controllers de 1 permiso, RolesController queda para después

Igual que Approach 1 pero omite RolesController completamente en esta iteración.

- Pros: Riesgo mínimo
- Cons: RolesController es el que más se beneficia de permisos granulares; postergarlo retrasa el valor

## Recommendation

**Approach 1: 3 slices progresivos.** Razones:

1. **Bajo riesgo comprobado**: Slice 1 sigue el mismo patrón exacto que el piloto `AdminUsuariosController`, que ya fue verificado con tests de integración.
2. **Separación natural**: Los slices se dividen por riesgo (bajo → medio → alto), permitiendo revertir individualmente si algo falla.
3. **Scope manejable**: Cada PR cabe dentro del límite de 400 líneas reviewable.
4. **Valor incremental**: Slice 1 ya da cobertura de permisos granulares a 3 controllers; Slice 2 suma respaldos e integraciones; Slice 3 remata con roles que es lo más complejo.

## Risks

| Riesgo | Probabilidad | Impacto | Mitigación |
|--------|-------------|---------|------------|
| Romper autorización en controllers admin | Baja | Alto (solo Administrador podía acceder) | `[HasPermission]` se añade SIN quitar `[Authorize(Roles)]`; si falla, el role fallback lo protege |
| Olvidar endpoint en controller con múltiples permisos | Media | Medio | RolesController necesita mapeo 1:1 entre endpoint y permiso granular; revisión por tabla |
| Tests de integración faltantes | Media | Medio | Cada slice debe incluir al menos 1 test de integración HasPermission (permitir + denegar) por controller |
| Conflicto con controllers no-admin que usan roles | Baja | Bajo | Fuera de scope; se mantienen `[Authorize(Roles)]` existentes |

## Ready for Proposal

**Sí.** El análisis está completo. El orden recomendado y los permisos están identificados. Se puede proceder al proposal con Approach 1 (3 slices progresivos).

Resumen para el proposal:
- **Slice 1**: AdminDepartamentosController (`admin.departamentos`) + AdminAuditoriaController (`admin.auditoria.ver`) + AdminConfiguracionController (`admin.configuracion`)
- **Slice 2**: AdminIntegracionesController (`admin.integraciones`) + AdminRespaldosController (`admin.respaldos`)
- **Slice 3**: RolesController (`admin.roles.ver|crear|editar|eliminar|permisos`) + PermisosController (sin permisos nuevos)
- Todos mantienen `[Authorize(Roles = "Administrador")]` como fallback
