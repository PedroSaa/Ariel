# Propuesta: admin-roles-completion

## Intención

Cerrar las brechas del submódulo roles en el panel admin:
DELETE endpoint, auditoría en mutaciones, y página frontend dedicada —
para lograr paridad CRUD con el resto del módulo admin.

## Scope

### In Scope
- DELETE `/api/admin/roles/{id}` con validación de dependencias
- Auditoría (RegistroAuditoria) en crear, actualizar y eliminar roles
- Página `/admin/roles` con listado, modal crear/editar y confirmación de eliminación
- API client `adminRolesApi.ts` + ruta lazy + nav link
- Tests unitarios y de integración

### Out of Scope
- Modelo RBAC global — se mantiene `[Authorize(Roles = "...")]`
- Motor de permisos dinámico o policies
- Migración del enum `RolUsuario`

## Capacidades

### Nuevas
- Ninguna

### Modificadas
- `roles-management`: DELETE, auditoría en mutaciones y frontend

## Enfoque

Mismo patrón que `admin/departamentos`:
- **Domain**: agregar `DeleteAsync` a `IRolRepository`
- **Application**: `EliminarRolCommand` + handler con validación de usuarios asignados + auditoría vía `IAuditoriaRepository` + `ICurrentUser`
- **Application**: inyectar `IAuditoriaRepository` + `ICurrentUser` en handlers Crear/Actualizar existentes
- **Api**: `DELETE /{id:guid}` en `RolesController`
- **Frontend**: `AdminRolesPage.tsx` con DataGrid + React Hook Form + TanStack Query

## Áreas Afectadas

| Área | Impacto |
|------|---------|
| `IRolRepository` + RolRepository | Modificado (+ DeleteAsync) |
| `Commands/EliminarRol/` | Nuevo |
| `Commands/CrearRol/` | Modificado (+ auditoría) |
| `Commands/ActualizarRol/` | Modificado (+ auditoría) |
| `RolesController.cs` | Modificado (+ DELETE) |
| `adminRolesApi.ts` | Nuevo |
| `AdminRolesPage.tsx` + tests | Nuevo |
| `AdminLayout.tsx` + routes | Modificado |
| `openspec/specs/roles-management/spec.md` | Modificado (delta spec) |

## Riesgos

| Riesgo | Prob. | Mitigación |
|--------|-------|------------|
| Eliminar rol con usuarios asignados | Baja | Validar dependencias antes del delete |
| Auditoría inconsistente con otros módulos | Baja | Usar mismo patrón (ICurrentUser + IAuditoriaRepository) |

## Rollback

- Controller: revertir acción DELETE y restablecer acciones previas
- Commands: revertir inyecciones de auditoría y eliminar EliminarRolCommand
- Frontend: revertir ruta, nav link y página

## Dependencias

Ninguna externa

## Criterios de Éxito

- [ ] DELETE retorna 204 (success), 404 (not found), 409 (conflict) según caso
- [ ] Auditoría visible en `/admin/auditoria` tras cada mutación de roles
- [ ] Página `/admin/roles` operativa con CRUD completo y consistente con AdminDepartamentosPage
- [ ] Tests existentes de CrearRol y ActualizarRol siguen verdes
